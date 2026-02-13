
using static LibraryGenerator.Util;

namespace LibraryGenerator;

public readonly struct TypeReference
{
	public static readonly string ComponentsSchemasRootPath = "#/components/schemas/";
	public static readonly string ComponentsResponsesRootPath = "#/components/responses/";


	public TypeReference(Type type)
	{
		ArgumentNullException.ThrowIfNull(type);

		Type = type;
		TypeBuilder = null;
		JsonPath = null;
	}

	public TypeReference(TypeBuilder typeBuilder)
	{
		ArgumentNullException.ThrowIfNull(typeBuilder);

		Type = null;
		TypeBuilder = typeBuilder;
		JsonPath = null;
	}

	public TypeReference(string jsonPath)
	{
		ArgumentNullException.ThrowIfNull(jsonPath);
		if (!jsonPath.StartsWith(ComponentsSchemasRootPath))
			throw new ArgumentException("A JSON path to a file must start with the expected prefix.", nameof(jsonPath));

		Type = null;
		TypeBuilder = null;
		JsonPath = jsonPath;
	}

	public readonly Type? Type { get; }

	public readonly TypeBuilder? TypeBuilder { get; }

	public readonly string? JsonPath { get; }

	[MemberNotNullWhen(true, nameof(Type))]
	public bool IsType => Type is not null;

	[MemberNotNullWhen(true, nameof(TypeBuilder))]
	public bool IsTypeBuilder => TypeBuilder is not null;

	[MemberNotNullWhen(true, nameof(JsonPath))]
	public bool IsJsonPath => JsonPath is not null;

	public bool IsValid => Type is not null || TypeBuilder is not null || JsonPath is not null;

	public bool IsArray
	{
		get
		{
			if (Type is not null && Type.IsArray)
				return true;

			if (TypeBuilder is not null && TypeBuilder is ArrayBuilder)
				return true;

			return false;
		}
	}

	public string Name
	{
		get
		{
			if (Type is not null)
				return GetTypeExpression(Type);

			if (TypeBuilder is not null)
			{
				if (TypeBuilder is DictionaryBuilder dictionaryBuilder)
					return $"System.Collections.Generic.Dictionary<{dictionaryBuilder.KeyType.Name}, {dictionaryBuilder.ItemType.Name}>";

				if (TypeBuilder is ArrayBuilder arrayBuilder)
					return $"{arrayBuilder.ElementType.Name}[]";

				return TypeBuilder.Name;
			}

			if (JsonPath is not null)
				return JsonPath[ComponentsSchemasRootPath.Length..];

			return "object";
		}
	}

	public string QualifiedName
	{
		get
		{
			if (Type is not null)
				return GetTypeExpression(Type);

			if (TypeBuilder is not null)
			{
				if (TypeBuilder is DictionaryBuilder dictionaryBuilder)
					return $"System.Collections.Generic.Dictionary<{dictionaryBuilder.KeyType.QualifiedName}, {dictionaryBuilder.ItemType.QualifiedName}>";

				if (TypeBuilder is ArrayBuilder arrayBuilder)
					return $"{arrayBuilder.ElementType.QualifiedName}[]";

				if (TypeBuilder is NullableEnumBuilder nullableEnumBuilder)
					return new TypeReference(nullableEnumBuilder.EnumBuilder).QualifiedName + "?";

				if (string.IsNullOrEmpty(TypeBuilder.Namespace))
					return TypeBuilder.Name;

				return TypeBuilder.Namespace + "." + TypeBuilder.Name;
			}

			if (JsonPath is not null)
				return JsonPath[ComponentsSchemasRootPath.Length..];

			return "object";
		}
	}


	public static implicit operator TypeReference(Type type) => new TypeReference(type);
	public static implicit operator TypeReference(TypeBuilder typeBuilder) => new TypeReference(typeBuilder);
	public static implicit operator TypeReference(string jsonPath) => new TypeReference(jsonPath);

	public static explicit operator Type(TypeReference typeReference) => typeReference.Type ?? throw new InvalidCastException();
	public static explicit operator TypeBuilder(TypeReference typeReference) => typeReference.TypeBuilder ?? throw new InvalidCastException();
	public static explicit operator string(TypeReference typeReference) => typeReference.JsonPath ?? throw new InvalidCastException();
}
