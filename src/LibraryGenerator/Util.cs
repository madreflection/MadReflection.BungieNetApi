using System.Text;

namespace LibraryGenerator;

public static class Util
{
	#region private static readonly Dictionary<Type, EnumFieldTypeMetadata> _enumUnderlyingTypes = new Dictionary<Type, EnumFieldTypeMetadata>();
	private static readonly Dictionary<Type, EnumFieldTypeMetadata> _enumUnderlyingTypes = new Dictionary<Type, EnumFieldTypeMetadata>()
	{
		{ typeof(long),   new EnumFieldTypeMetadata("long",   "0x{0:X}", "0x{0:x}") },
		{ typeof(ulong),  new EnumFieldTypeMetadata("ulong",  "0x{0:X}", "0x{0:x}") },
		{ typeof(int),    new EnumFieldTypeMetadata("int",    "0x{0:X}", "0x{0:x}") },
		{ typeof(uint),   new EnumFieldTypeMetadata("uint",   "0x{0:X}", "0x{0:x}") },
		{ typeof(short),  new EnumFieldTypeMetadata("short",  "0x{0:X}", "0x{0:x}") },
		{ typeof(ushort), new EnumFieldTypeMetadata("ushort", "0x{0:X}", "0x{0:x}") },
		{ typeof(byte),   new EnumFieldTypeMetadata("byte",   "0x{0:X}", "0x{0:x}") },
		{ typeof(sbyte),  new EnumFieldTypeMetadata("sbyte",  "0x{0:X}", "0x{0:x}") }
	};
	#endregion

	#region private static readonly Dictionary<Type, string> _keywordedTypes = new Dictionary<Type, string>();
	private static readonly Dictionary<Type, string> _keywordedTypes = new Dictionary<Type, string>()
	{
		{ typeof(bool), "bool" },
		{ typeof(char), "char" },
		{ typeof(sbyte), "sbyte" },
		{ typeof(byte), "byte" },
		{ typeof(short), "short" },
		{ typeof(ushort), "ushort" },
		{ typeof(int), "int" },
		{ typeof(uint), "uint" },
		{ typeof(long), "long" },
		{ typeof(ulong), "ulong" },
		{ typeof(float), "float" },
		{ typeof(double), "double" },
		{ typeof(decimal), "decimal" },
		{ typeof(string), "string" },
		{ typeof(object), "object" },
		{ typeof(void), "void" }
	};
	#endregion


	public static string GetEnumUnderlyingTypeKeyword(Type underlyingType)
	{
		ArgumentNullException.ThrowIfNull(underlyingType);

		if (_enumUnderlyingTypes.TryGetValue(underlyingType, out EnumFieldTypeMetadata meta))
			return meta.Keyword;

		throw new ArgumentException("Invalid field type for an enum.", nameof(underlyingType));
	}

	public static Type GetEnumUnderlyingType(string format)
	{
		return format switch
		{
			"byte" => typeof(byte),
			"sbyte" => typeof(sbyte),
			"int16" => typeof(short),
			"uint16" => typeof(ushort),
			"int32" => typeof(int),
			"uint32" => typeof(uint),
			"int64" => typeof(long),
			"uint64" => typeof(ulong),
			_ => typeof(int),
		};
	}

	public static string? GetTypeKeyword(Type type)
	{
		ArgumentNullException.ThrowIfNull(type);

		return _keywordedTypes.TryGetValue(type, out string? keyword) ? keyword : null;
	}

	public static string GetSimpleTypeName(Type type)
	{
		ArgumentNullException.ThrowIfNull(type);

		if (type.Namespace == "System")
			return type.Name;

		// BANG: Runtime types have full names.
		return type.FullName!;
	}

	public static string GetTypeExpression(Type type)
	{
		ArgumentNullException.ThrowIfNull(type);

		if (Nullable.GetUnderlyingType(type) is Type underlyingType)
			return GetTypeExpression(underlyingType) + "?";

		return GetTypeKeyword(type) ?? GetSimpleTypeName(type);
	}

	//public static string GetTypeExpression(TypeReference typeReference)
	//{
	//	if (typeReference.Type is not null)
	//		return GetTypeExpression(typeReference.Type);

	//	var typeBuilder = typeReference.TypeBuilder;
	//	if (typeBuilder is not null)
	//	{
	//		if (typeBuilder is NullableEnumBuilder nullableEnumBuilder)
	//			return nullableEnumBuilder.Name + "?";

	//		return typeBuilder.Name;
	//	}

	//	return "object";
	//}

	public static string FormatHex(object value, bool lowercase = false)
	{
		ArgumentNullException.ThrowIfNull(value);

		if (!_enumUnderlyingTypes.TryGetValue(value.GetType(), out EnumFieldTypeMetadata formats))
			throw new ArgumentException("Invalid type.", nameof(value));

		if (lowercase)
			return string.Format(formats.LowerFormat, value);

		return string.Format(formats.UpperFormat, value);
	}

	public static object GetEnumValue(Type type, string numericValue)
	{
		if (!_enumUnderlyingTypes.ContainsKey(type))
			throw new ArgumentException("Not a valid type for enum fields.", nameof(type));

		return Convert.ChangeType(numericValue, type);
	}

	public static string ConvertIdentifierToPascalCase(string identifier)
	{
		if (string.IsNullOrEmpty(identifier))
			throw new ArgumentNullException(nameof(identifier));

		if (identifier.StartsWith("ui"))
			return identifier[..2].ToUpperInvariant() + identifier[2..];

		return char.ToUpperInvariant(identifier[0]) + identifier[1..];
	}

	public static string ConvertIdentifierToCamelCase(string identifier)
	{
		if (string.IsNullOrEmpty(identifier))
			throw new ArgumentNullException(nameof(identifier));

		if (identifier.StartsWith("UI"))
			return identifier[..2].ToLowerInvariant() + identifier[2..];

		return char.ToLowerInvariant(identifier[0]) + identifier[1..];
	}

	public static string SplitTypeName(string schemaName)
	{
		ArgumentNullException.ThrowIfNull(schemaName);

		int dot = schemaName.LastIndexOf('.');
		if (dot < 0)
			return schemaName;

		return schemaName[(dot + 1)..];
	}

	public static string SplitNamespace(string schemaName)
	{
		ArgumentNullException.ThrowIfNull(schemaName);

		int dot = schemaName.LastIndexOf('.');
		if (dot < 0)
			return "";

		return schemaName[..dot];
	}

	public static string JoinName(string @namespace, string typeName)
	{
		if (string.IsNullOrEmpty(@namespace))
			return typeName;

		if (string.IsNullOrEmpty(typeName))
			return @namespace;

		return @namespace + "." + typeName;
	}

	public static string EscapeCSharpString(string value)
	{
		if (value.IndexOf('"') < 0)
			return value;

		StringBuilder sb = new StringBuilder(value);

		sb.Replace("\"", "\\\"");

		return sb.ToString();
	}

	public static string EscapeHtmlString(string value)
	{
		StringBuilder sb = new StringBuilder(value);

		sb.Replace("&", "&amp;");
		sb.Replace("<", "&lt;");
		sb.Replace(">", "&gt;");

		return sb.ToString();
	}
}
