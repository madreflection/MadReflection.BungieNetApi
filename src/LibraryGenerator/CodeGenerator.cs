using System.Net.Mime;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Microsoft.OpenApi;
using Microsoft.OpenApi.Reader;

namespace LibraryGenerator;

public class CodeGenerator
{
	private readonly Dictionary<string, TypeBuilder> _generatedTypes = [];
	private readonly List<MethodBuilder> _generatedMethods = [];
	private readonly OpenApiDocument _document;


	public CodeGenerator(OpenApiDocument openapi)
	{
		_document = openapi;
	}


	public void ProcessDocument()
	{
		if (_document is not
			{
				Paths: { } paths,
				Components:
				{
					Schemas: { } schemas,
					Responses: { } responses
				} components
			})
		{
			return;
		}

		foreach (var (schemaName, iSchema) in schemas)
		{
			string @namespace = SplitNamespace(schemaName);
			string typeName = SplitTypeName(schemaName);

			TypeReference typeReference = ProcessSchema(new NamingContext(schemaName, typeName, @namespace), iSchema);
		}

		foreach (var (path, pathItem) in paths)
		{
			if (pathItem.Operations is not { } operations)
				continue;

			PathPart[] pathParts = PathPart.Parse(path);
			string[] placeholderNames = pathParts.OfType<PlaceholderPathPart>().Select(x => x.Name).ToArray();

			foreach (var (method, operation) in operations)
			{
				if (method is null || operation is null)
					continue;

				if (operation.OperationId is not { } operationId)
					throw new InvalidOperationException("Operation is missing an ID.");

				var (area, methodName) = ParseOperationIdToMethodName(operationId);

				TypeReference requestBodyTypeReference = default;
				if (method == HttpMethod.Post && operation.RequestBody is { Content: { } requestContent } &&
					requestContent.TryGetValue(MediaTypeNames.Application.Json, out var requestBodyMediaType) &&
					requestBodyMediaType.Schema is { } requestBodySchema)
				{
					requestBodyTypeReference = ProcessSchema(new(), requestBodySchema);
					if (requestBodyTypeReference.IsTypeBuilder && requestBodyTypeReference.TypeBuilder is ClassBuilder)
						throw new Exception("Request body specified inline.  Enhancement required.");
				}

				TypeReference responseBodyTypeReference = default;
				if (operation.Responses?.TryGetValue("200", out var response200) is true &&
					response200 is { Content: { } responseBodyContent } &&
					responseBodyContent.TryGetValue(MediaTypeNames.Application.Json, out var responseBodyMediaType))
				{
					if (responseBodyMediaType.Schema is OpenApiSchema schema)
					{
						var tempTR = ProcessObject(new(), schema);
						if (tempTR.TypeBuilder is ClassBuilder { Properties.Length: > 0 } tempTB)
						{
							//if (tempTB.Properties[0].Type.TypeBuilder is TypeBuilder tempResponseTB)
							//	responseBodyTypeReference = tempResponseTB;
							responseBodyTypeReference = tempTB.Properties[0].Type;
						}
					}
				}

				List<ParameterBuilder> parameterBuilders = [];

				if (operation.Parameters is { Count: > 0 } parameters)
				{
					var namingContext = new NamingContext(path + "##", operationId, "Parameters");

					int lastParameterIndex = parameters.Count - 1;
					foreach (var parameter in parameters)
					{
						if (parameter.Name is not { } parameterName)
							throw new InvalidOperationException("Parameter doesn't have a name.");
						if (parameter.Schema is not { } parameterSchema)
							throw new InvalidOperationException("Parameter doesn't have a schema.");

						if (parameter.In is (ParameterLocation.Header or ParameterLocation.Cookie))
							throw new InvalidOperationException("Header and Cookie parameters are not supported yet.");

						var parameterTypeReference = ProcessSchema(namingContext.Push(parameterName), parameterSchema);
						if (parameterTypeReference.IsTypeBuilder && parameterTypeReference.TypeBuilder is ClassBuilder)
							throw new InvalidOperationException("Inline type definitions are not supported yet.");

						var parameterBuilder = new ParameterBuilder(parameterName)
						{
							Type = parameterTypeReference,
							Location = parameter.In ?? ParameterLocation.Query,
							Description = parameter.Description
						};

						parameterBuilders.Add(parameterBuilder);
					}
				}

				// Sort by location (Body, Path, Query) but do not change the order within each group.
				parameterBuilders.Sort((a, b) => (int)a.Location - (int)b.Location);

				// Detect array parameters eligible for 'params' and move to the end.
				var queryItems = parameterBuilders.Where(x => x.Location == ParameterLocation.Query).ToList();
				if (queryItems.Count > 0)
				{
					ParameterBuilder? param = null;

					for (int index = 0; index < queryItems.Count; ++index)
					{
						if (queryItems[index].Type.TypeBuilder is ArrayBuilder ab)
						{
							if (param is not null)
							{
								param = null;
								break;
							}

							param = queryItems[index];
						}
					}

					if (param is not null)
					{
						parameterBuilders.Remove(param);
						parameterBuilders.Add(param);
						queryItems.Remove(param);
						queryItems.Add(param);
						param.IsParams = true;
					}
				}

				if (requestBodyTypeReference.IsValid)
				{
					parameterBuilders.Insert(0, new ParameterBuilder("request")
					{
						Type = requestBodyTypeReference,
						Location = ParameterLocation.Body
					});
				}

				var methodBuilder = new MethodBuilder(methodName)
				{
					Area = area,
					HttpMethod = method,
					ReturnType = responseBodyTypeReference,
					Parameters = parameterBuilders.ToArray(),
					PathParts = pathParts,
					QueryItems = queryItems.ToArray(),
					JsonName = operationId,
					Description = operation.Description,
				};

				_generatedMethods.Add(methodBuilder);
			}
		}

		ResolveTypeReferences();
		ResolveDefinitionBaseClass();
	}

	private (string, string) ParseOperationIdToMethodName(string summary)
	{
		int dotIndex = summary.IndexOf('.');
		if (dotIndex < 0)
			throw new ArgumentException("", nameof(summary));

		string area = summary[..dotIndex];
		string name = summary[(dotIndex + 1)..];

		if (area == "")
			area = "App";

		return (area, name);
	}

	private void ResolveTypeReferences()
	{
		foreach (var typeBuilder in _generatedTypes.Values)
			_ = ResolveTypeReference(typeBuilder);

		foreach (var methodBuilder in _generatedMethods)
		{
			if (ResolveTypeReference(methodBuilder.ReturnType) is { } returnTypeBuilder)
				methodBuilder.ReturnType = returnTypeBuilder;

			foreach (var parameterBuilder in methodBuilder.Parameters)
			{
				if (ResolveTypeReference(parameterBuilder.Type) is { } parameterTypeBuilder)
					parameterBuilder.Type = parameterTypeBuilder;
			}
		}

		//foreach (var typeBuilder in _generatedTypes.Values)
		//{
		//	if (typeBuilder is ClassBuilder classBuilder)
		//	{
		//		foreach (var propertyBuilder in classBuilder.Properties)
		//		{
		//			if (propertyBuilder.Type.IsJsonPath)
		//			{
		//				if (!_generatedTypes.TryGetValue(propertyBuilder.Type.JsonPath, out var propertyTypeBuilder))
		//					throw new Exception($"Type '{typeBuilder.Name}' has property '{propertyBuilder.Name}' with reference to unknown type '{propertyBuilder.Type.JsonPath}'.");

		//				propertyBuilder.Type = propertyTypeBuilder;
		//			}

		//			if (propertyBuilder.Type.TypeBuilder is ArrayBuilder propertyArrayBuilder && propertyArrayBuilder.ElementType.IsJsonPath)
		//			{
		//				if (!_generatedTypes.TryGetValue(propertyArrayBuilder.ElementType.JsonPath, out var elementTypeBuilder))
		//					throw new Exception($"Type '{typeBuilder.Name}' has elements with unreferenced type '{propertyArrayBuilder.ElementType.Name}'.");

		//				propertyArrayBuilder.ElementType = elementTypeBuilder;
		//			}

		//			if (propertyBuilder.Type.TypeBuilder is IDictionaryBuilder propertyDictionaryBuilder)
		//			{
		//				if (propertyDictionaryBuilder.KeyType.IsJsonPath)
		//				{
		//					if (!_generatedTypes.TryGetValue(propertyDictionaryBuilder.KeyType.JsonPath, out var keyTypeBuilder))
		//						throw new Exception($"Type '{typeBuilder.Name}' has property '{propertyDictionaryBuilder.KeyType.Name}' with reference to unknown type '{propertyDictionaryBuilder.KeyType.JsonPath}'.");

		//					propertyDictionaryBuilder.KeyType = keyTypeBuilder;
		//				}

		//				if (propertyDictionaryBuilder.ItemType.TypeBuilder is ArrayBuilder propertyDictionaryItemTypeArrayBuilder && propertyDictionaryItemTypeArrayBuilder.ElementType.IsJsonPath)
		//				{
		//					if (!_generatedTypes.TryGetValue(propertyDictionaryItemTypeArrayBuilder.ElementType.JsonPath, out var elementTypeBuilder))
		//						throw new Exception("{!!}");

		//					propertyDictionaryItemTypeArrayBuilder.ElementType = elementTypeBuilder;
		//				}

		//				if (propertyDictionaryBuilder.ItemType.IsJsonPath)
		//				{
		//					if (!_generatedTypes.TryGetValue(propertyDictionaryBuilder.ItemType.JsonPath, out TypeBuilder? itemTypeBuilder))
		//						throw new Exception($"Type '{typeBuilder.Name}' has property '{propertyDictionaryBuilder.ItemType.Name}' with reference to unknown type '{propertyDictionaryBuilder.ItemType.JsonPath}'.");

		//					propertyDictionaryBuilder.ItemType = itemTypeBuilder;
		//				}
		//			}

		//		}
		//	}

		//	if (typeBuilder is IDictionaryBuilder dictionaryBuilder)
		//	{
		//		if (dictionaryBuilder.KeyType.IsJsonPath)
		//		{
		//			if (!_generatedTypes.TryGetValue(dictionaryBuilder.KeyType.JsonPath, out TypeBuilder? keyTypeBuilder))
		//				throw new Exception($"Type '{typeBuilder.Name}' has property '{dictionaryBuilder.KeyType.Name}' with reference to unknown type '{dictionaryBuilder.KeyType.JsonPath}'.");

		//			dictionaryBuilder.KeyType = keyTypeBuilder;
		//		}

		//		if (dictionaryBuilder.ItemType.IsJsonPath)
		//		{
		//			if (!_generatedTypes.TryGetValue(dictionaryBuilder.ItemType.JsonPath, out TypeBuilder? itemTypeBuilder))
		//				throw new Exception($"Type '{typeBuilder.Name}' has property '{dictionaryBuilder.ItemType.Name}' with reference to unknown type '{dictionaryBuilder.ItemType.JsonPath}'.");

		//			dictionaryBuilder.ItemType = itemTypeBuilder;
		//		}
		//	}
		//}

		//foreach (var methodBuilder in _generatedMethods)
		//{
		//	foreach (var parameterBuilder in methodBuilder.Parameters)
		//	{
		//		if (parameterBuilder.Type.IsJsonPath)
		//		{
		//			if (!_generatedTypes.TryGetValue(parameterBuilder.Type.JsonPath, out var parameterTypeBuilder))
		//				throw new Exception("{!!}");

		//			parameterBuilder.Type = parameterTypeBuilder;
		//		}

		//		if (parameterBuilder.Type.TypeBuilder is ArrayBuilder parameterArrayBuilder && parameterArrayBuilder.ElementType.IsJsonPath)
		//		{
		//			if (!_generatedTypes.TryGetValue(parameterArrayBuilder.ElementType.JsonPath, out var parameterTypeBuilder))
		//				throw new Exception("{!!}");

		//			parameterArrayBuilder.ElementType = parameterTypeBuilder;
		//		}

		//		// no dictionary parameters
		//	}

		//	if (methodBuilder.ReturnType.IsJsonPath)
		//	{
		//		if (!_generatedTypes.TryGetValue(methodBuilder.ReturnType.JsonPath, out var returnTypeBuilder))
		//			throw new Exception("{!!}");

		//		methodBuilder.ReturnType = returnTypeBuilder;
		//	}
		//	if (methodBuilder.ReturnType.TypeBuilder is ArrayBuilder returnTypeArrayBuilder &&
		//		returnTypeArrayBuilder.ElementType.IsJsonPath)
		//	{
		//		if (!_generatedTypes.TryGetValue(returnTypeArrayBuilder.ElementType.JsonPath, out var returnTypeElementTypeBuilder))
		//			throw new Exception("{!!}");

		//		returnTypeArrayBuilder.ElementType = returnTypeElementTypeBuilder;
		//	}
		//	if (methodBuilder.ReturnType.TypeBuilder is IDictionaryBuilder returnTypeDictionaryBuilder)
		//	{
		//		if (returnTypeDictionaryBuilder.KeyType.IsJsonPath)
		//		{
		//			if (!_generatedTypes.TryGetValue(returnTypeDictionaryBuilder.KeyType.JsonPath, out TypeBuilder? keyTypeBuilder))
		//				throw new Exception($"Type '{methodBuilder.ReturnType.Name}' has property '{returnTypeDictionaryBuilder.KeyType.Name}' with reference to unknown type '{returnTypeDictionaryBuilder.KeyType.JsonPath}'.");

		//			returnTypeDictionaryBuilder.KeyType = keyTypeBuilder;
		//		}

		//		if (returnTypeDictionaryBuilder.ItemType.IsJsonPath)
		//		{
		//			if (!_generatedTypes.TryGetValue(returnTypeDictionaryBuilder.ItemType.JsonPath, out TypeBuilder? itemTypeBuilder))
		//				throw new Exception($"Type '{methodBuilder.ReturnType.Name}' has property '{returnTypeDictionaryBuilder.ItemType.Name}' with reference to unknown type '{returnTypeDictionaryBuilder.ItemType.JsonPath}'.");

		//			returnTypeDictionaryBuilder.ItemType = itemTypeBuilder;
		//		}
		//	}
		//}
	}

	private TypeBuilder? ResolveTypeReference(TypeReference typeReference)
	{
		if (typeReference.IsJsonPath)
		{
			if (!_generatedTypes.TryGetValue(typeReference.JsonPath, out var typeBuilder))
				throw new Exception("{!!}");

			return typeBuilder;
		}

		if (typeReference.TypeBuilder is ClassBuilder classBuilder)
		{
			foreach (var propertyBuilder in classBuilder.Properties)
			{
				if (ResolveTypeReference(propertyBuilder.Type) is { } propertyTypeBuilder)
					propertyBuilder.Type = propertyTypeBuilder;
			}
		}

		if (typeReference.TypeBuilder is ArrayBuilder arrayBuilder)
		{
			if (ResolveTypeReference(arrayBuilder.ElementType) is { } elementTypeBuilder)
				arrayBuilder.ElementType = elementTypeBuilder;
		}

		if (typeReference.TypeBuilder is IDictionaryBuilder dictionaryBuilder)
		{
			if (ResolveTypeReference(dictionaryBuilder.KeyType) is { } keyTypeBuilder)
				dictionaryBuilder.KeyType = keyTypeBuilder;

			if (ResolveTypeReference(dictionaryBuilder.ItemType) is { } itemTypeBuilder)
				dictionaryBuilder.ItemType = itemTypeBuilder;
		}

		return null;
	}

	private void ResolveDefinitionBaseClass()
	{
		string destinyDefinitionSchemaPath = TypeReference.ComponentsSchemasRootPath + "Destiny.Definitions.DestinyDefinition";

		foreach (var (schemaPath, typeBuilder) in _generatedTypes)
		{
			if (schemaPath == destinyDefinitionSchemaPath)
				continue;

			if (typeBuilder is ClassBuilder classBuilder)
			{
				var properties = classBuilder.Properties;

				var hashProperty = properties.FirstOrDefault(p => p.Type.Type == typeof(uint) && p.Name == "Hash");
				var indexProperty = properties.FirstOrDefault(p => p.Type.Type == typeof(int) && p.Name == "Index");
				var redactedProperty = properties.FirstOrDefault(p => p.Type.Type == typeof(bool) && p.Name == "Redacted");

				if (hashProperty is not null && indexProperty is not null && redactedProperty is not null)
				{
					classBuilder.Properties = properties.Except([hashProperty, indexProperty, redactedProperty]).ToArray();
					classBuilder.BaseType = TypeReference.ComponentsSchemasRootPath + "Destiny.Definitions.DestinyDefinition";
				}
			}
		}
	}

	private TypeReference ProcessSchema(NamingContext namingContext, IOpenApiSchema iSchema)
	{
		TypeReference typeReference = default;

		if (iSchema is OpenApiSchema schema)
		{
			var type = schema.Type & ~JsonSchemaType.Null;

			typeReference = type switch
			{
				JsonSchemaType.Boolean => ProcessBoolean(namingContext, schema),
				JsonSchemaType.Integer => ProcessInteger(namingContext, schema),
				JsonSchemaType.Number => ProcessNumber(namingContext, schema),
				JsonSchemaType.String => ProcessString(namingContext, schema),
				JsonSchemaType.Object => ProcessObject(namingContext, schema),
				JsonSchemaType.Array => ProcessArray(namingContext, schema),
				_ => default(TypeReference)
			};
		}
		else if (iSchema is OpenApiSchemaReference schemaReference)
		{
			if (schemaReference.Reference.ReferenceV3 is { } schemaRef)
				typeReference = schemaRef;
		}

		if (typeReference.TypeBuilder is { } typeBuilder && typeBuilder is not (ArrayBuilder or DictionaryBuilder))
			_generatedTypes.Add(TypeReference.ComponentsSchemasRootPath + namingContext.SchemaName, typeBuilder);

		return typeReference;
	}

	private TypeReference ProcessBoolean(NamingContext namingContext, OpenApiSchema schema)
	{
		return typeof(bool);
	}

	private TypeReference ProcessInteger(NamingContext namingContext, OpenApiSchema schema)
	{
		TypeReference typeReference = default;
		if (schema.Enum is not null)
			typeReference = ProcessEnumInteger(namingContext, schema);

		if (typeReference.IsValid)
			return typeReference;

		if (schema.Extensions?.TryGetValue("x-enum-reference", out var extEnumReference) is true &&
			extEnumReference is JsonNodeExtension extJsonNodeEnumReference)
		{
			var refNode = extJsonNodeEnumReference.Node["$ref"];
			if (refNode?.GetValueKind() == JsonValueKind.String)
				return refNode.ToString();
		}

		return ProcessPlainInteger(namingContext, schema);
	}

	private TypeReference ProcessEnumInteger(NamingContext namingContext, OpenApiSchema schema)
	{
		if (schema.Extensions?.TryGetValue("x-enum-values", out var extEnumValues) is not true ||
			extEnumValues is not JsonNodeExtension { Node: JsonArray extEnumValuesNode })
		{
			return default;
		}

		var underlyingTypeReference = ProcessPlainInteger(new(), schema);
		if (!underlyingTypeReference.IsType)
			throw new InvalidOperationException("Enum's base type is not specified as a supported integer type.");
		Type underlyingType = underlyingTypeReference.Type;

		bool isFlags = schema.Extensions?.TryGetValue("x-enum-is-bitmask", out var extEnumIsBitmask) is true &&
			extEnumIsBitmask is JsonNodeExtension { Node: { } extEnumIsBitmaskNode } &&
			extEnumIsBitmaskNode.GetValueKind() == JsonValueKind.True;

		List<EnumFieldBuilder> fieldBuilders = [];
		foreach (JsonNode memberNode in extEnumValuesNode.WhereNotNull())
		{
			var numericValue = memberNode["numericValue"];

			// Changed from String to Number at some point.  Accounting for both.
			string value = numericValue?.GetValueKind() switch
			{
				JsonValueKind.Number => numericValue.GetValue<int>().ToString(),
				JsonValueKind.String => numericValue.GetValue<string>(),
				_ => throw new InvalidOperationException("Cannot use enum numericValue that is not a Number or String.")
			};
			string identifier = (string?)memberNode["identifier"] ?? $"_{value}";
			string? description = (string?)memberNode["description"];

			EnumFieldBuilder fieldBuilder = new EnumFieldBuilder(identifier)
			{
				NumericValue = value,
				Description = description
			};

			fieldBuilders.Add(fieldBuilder);
		}

		return new EnumBuilder(namingContext.TypeName, underlyingType, isFlags, fieldBuilders)
		{
			Namespace = namingContext.Namespace
		};
	}

	private TypeReference ProcessPlainInteger(NamingContext namingContext, OpenApiSchema schema)
	{
		// These are all the formats used by this API, not an exhaustive list.
		return schema.Format switch
		{
			"int64" => typeof(long),
			"int32" => typeof(int),
			"int16" => typeof(short),
			"uint32" => typeof(uint),
			"byte" => typeof(byte),
			_ => typeof(int)
		};
	}

	private TypeReference ProcessNumber(NamingContext namingContext, OpenApiSchema schema)
	{
		return schema.Format switch
		{
			"double" => typeof(double),
			"float" => typeof(float),
			_ => typeof(decimal)
		};
	}

	private TypeReference ProcessString(NamingContext namingContext, OpenApiSchema schema)
	{
		return schema.Format switch
		{
			// The DestinyColor type incorrectly uses the "string" type with the "byte" format.  That
			// combination indicates a string containing Base64-encoded bytes.  DestinyColor's
			// properties are numbers which are expected to be only 8-bit in size.  They should have
			// been defined as "integer" with the non-standard "byte" (or "uint8") format in keeping
			// with the pattern (non-standard "int16" and "uint32" are also used with the "integer"
			// type in this spec).
			// JSON.NET supports deserializig number valeus to string properties so the discrepancy
			// didn't need to be handled specially.
			"byte" when namingContext.NameParts[0] == "DestinyColor" => typeof(byte),

			"date-time" => typeof(DateTime),
			_ => typeof(string)
		};
	}

	private TypeReference ProcessObject(NamingContext namingContext, OpenApiSchema schema)
	{
		if (schema.AllOf is { Count: > 0 })
		{
			if (schema.AllOf.Count > 1)
				throw new Exception("'AllOf' with more than one schema is not supported.");

			return ProcessSchema(namingContext, schema.AllOf[0]);
		}

		List<PropertyBuilder> propertyBuilders = [];
		if (schema.Properties is { Count: > 0 } properties)
		{
			foreach (var (originalPropertyName, propertyISchema) in properties)
			{
				string propertyName = ConvertIdentifierToPascalCase(originalPropertyName);
				var propertyTypeReference = ProcessSchema(namingContext.Push(propertyName), propertyISchema);

				var propertyBuilder = new PropertyBuilder(propertyName)
				{
					Type = propertyTypeReference,
					IsNullable = (propertyISchema.Type & JsonSchemaType.Null) != 0,
					Description = propertyISchema.Description,
					JsonName = originalPropertyName
				};

				propertyBuilders.Add(propertyBuilder);
			}
		}

		TypeReference keyTypeReference = default;
		if (schema.Extensions?.TryGetValue("x-dictionary-key", out var extDictionaryKey) is true &&
			extDictionaryKey is JsonNodeExtension extJsonNodeDictionaryKey)
		{
			IOpenApiSchema? keyISchema = ReadExtensionAsSchema(extJsonNodeDictionaryKey);
			if (keyISchema is not null)
				keyTypeReference = ProcessSchema(namingContext.Push("$key"), keyISchema);
		}

		TypeReference itemTypeReference = default;
		if (schema.AdditionalProperties is { } additionalProperties)
		{
			var additionalPropertiesNamingContext = namingContext.Push("$value");
			itemTypeReference = ProcessSchema(additionalPropertiesNamingContext, additionalProperties);
		}

		if (itemTypeReference.IsValid)
		{
			if (!keyTypeReference.IsValid)
				keyTypeReference = typeof(string);

			if (propertyBuilders.Count > 0)
			{
				return new HybridDictionaryBuilder(namingContext.TypeName, propertyBuilders)
				{
					Namespace = namingContext.Namespace,
					JsonName = namingContext.SchemaName,
					Description = schema.Description,
					KeyType = keyTypeReference,
					ItemType = itemTypeReference
				};
			}

			return new DictionaryBuilder()
			{
				KeyType = keyTypeReference,
				ItemType = itemTypeReference
			};
		}

		if (propertyBuilders.Count == 0)
		{
			if (namingContext.Depth == 1)
			{
				return new HybridDictionaryBuilder(namingContext.TypeName, [])
				{
					KeyType = typeof(string),
					ItemType = typeof(JsonNode)
				};
			}

			return typeof(JsonNode);
		}

		return new ClassBuilder(namingContext.TypeName, propertyBuilders)
		{
			Namespace = namingContext.Namespace,
			JsonName = namingContext.SchemaName,
			Description = schema.Description
		};
	}

	private TypeReference ProcessArray(NamingContext namingContext, OpenApiSchema schema)
	{
		TypeReference elementTypeReference = default;

		if (schema.Items is { } items)
			elementTypeReference = ProcessSchema(namingContext.Push("[...]"), items);

		if (!elementTypeReference.IsValid)
			elementTypeReference = typeof(JsonNode);

		return new ArrayBuilder($"{elementTypeReference}[]")
		{
			Namespace = namingContext.Namespace,
			Description = schema.Description,
			ElementType = elementTypeReference
		};
	}

	private IOpenApiSchema? ReadExtensionAsSchema(JsonNodeExtension extension)
	{
		OpenApiJsonReader jsonReader = new OpenApiJsonReader();

		if (extension.Node["$ref"] is not null)
			return jsonReader.ReadFragment<OpenApiSchemaReference>(extension.Node, OpenApiSpecVersion.OpenApi3_1, _document, out _);

		return jsonReader.ReadFragment<OpenApiSchema>(extension.Node, OpenApiSpecVersion.OpenApi3_1, _document, out _);
	}

	public void GenerateEntities(bool writeFiles)
	{
		var fileBuilders = (
			from typeBuilder in _generatedTypes.Select(x => x.Value)
			select new FileBuilder()
			{
				FolderPaths = typeBuilder.Namespace.Split('.'),
				FileName = typeBuilder.Name + ".cs",
				Builder = typeBuilder
			}).ToList();

		if (writeFiles)
			WriteEntityFiles(fileBuilders);
	}

	public void GenerateClient(bool writeFiles)
	{
		string @namespace = Constants.RootNamespace + ".Api";

		var interfaceBuilders = (
			from mb in _generatedMethods
			group mb by mb.Area into areas
			select new InterfaceBuilder($"I{areas.Key}Client")
			{
				Namespace = @namespace,
				Area = areas.Key,
				Methods = areas.ToList()
			}).ToList();

		var fileBuilders = (
			from interfaceBuilder in interfaceBuilders
			select new FileBuilder()
			{
				FolderPaths = [],
				FileName = $"I{interfaceBuilder.Area}Client.cs",
				Builder = interfaceBuilder
			}).ToList();

		if (writeFiles)
			WriteClientFiles(fileBuilders);
	}

	private void WriteEntityFiles(IEnumerable<FileBuilder> fileBuilders)
	{
		foreach (var fileBuilder in fileBuilders/*.Where(fb => fb.Builder is ClassBuilder)*/)
		{
			string directory = Path.Combine(Path.Combine(Constants.EntitiesProjectRoot, "Generated_"), Path.Combine(fileBuilder.FolderPaths));
			if (!Directory.Exists(directory))
				Directory.CreateDirectory(directory);

			string fullFilePath = Path.Combine(directory, fileBuilder.FileName);

			using (FileStream stream = File.Open(fullFilePath, FileMode.Create, FileAccess.Write, FileShare.None))
			using (TextWriter writer = new StreamWriter(stream, Encoding.UTF8))
			{
				fileBuilder.Write(writer);
			}
		}
	}

	private void WriteClientFiles(IEnumerable<FileBuilder> fileBuilders)
	{
		foreach (var fileBuilder in fileBuilders)
		{
			string directory = Path.Combine(Path.Combine(Constants.ClientProjectRoot, "Api", "Generated_"), Path.Combine(fileBuilder.FolderPaths));
			if (!Directory.Exists(directory))
				Directory.CreateDirectory(directory);

			string fullFilePath = Path.Combine(directory, fileBuilder.FileName);

			using (FileStream stream = File.Open(fullFilePath, FileMode.Create, FileAccess.Write, FileShare.None))
			using (TextWriter writer = new StreamWriter(stream, Encoding.UTF8))
			{
				fileBuilder.Write(writer);
			}
		}
	}
}
