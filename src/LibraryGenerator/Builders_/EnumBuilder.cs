using LibraryGenerator.Writing;

namespace LibraryGenerator;

public class EnumBuilder : TypeBuilder
{
	public EnumBuilder(string name, Type underlyingType, bool isFlags, IEnumerable<EnumFieldBuilder> fields)
		: base(name)
	{
		UnderlyingType = underlyingType;
		IsFlags = isFlags;
		Fields = fields.ToArray();
	}

	public Type UnderlyingType { get; }

	public bool IsFlags { get; }

	public EnumFieldBuilder[] Fields { get; }


	public override void Write(TextWriter writer, IndentationProvider indent)
	{
		writer.Write(indent);
		writer.WriteLine($"namespace {JoinName(Constants.RootNamespace, Namespace)};");
		writer.WriteLine();

		if (!string.IsNullOrEmpty(Description))
		{
			writer.WriteLine("/// <summary>");
			foreach (string line in Description.Split(["\r\n"], StringSplitOptions.None))
				writer.WriteLine($"/// {EscapeHtmlString(line)}");
			writer.WriteLine("/// </summary>");
		}

		if (IsFlags)
			writer.WriteLine("[global::System.Flags]");

		writer.Write($"public enum {Name}");
		if (UnderlyingType != typeof(int))
			writer.Write($" : {GetEnumUnderlyingTypeKeyword(UnderlyingType)}");
		writer.WriteLine();

		using (new CodeBlock(writer, indent))
		{
			int lastFieldIndex = Fields.Length - 1;
			for (int index = 0; index <= lastFieldIndex; index++)
			{
				EnumFieldBuilder field = Fields[index];

				if (field.Description is not null)
				{
					if (field.Description.StartsWith("Deprecated"))
					{
						writer.WriteLine($"\t[global::System.Obsolete(\"{EscapeCSharpString(field.Description)}\", true)]");
					}
					else
					{
						writer.WriteLine("\t/// <summary>");
						foreach (string line in field.Description.Split(["\r\n"], StringSplitOptions.None))
							writer.WriteLine($"\t/// {EscapeHtmlString(line)}");
						writer.WriteLine("\t/// </summary>");
					}
				}

				writer.Write($"\t{field.Name} = ");

				object value = GetEnumValue(UnderlyingType, field.NumericValue);
				if (IsFlags)
					writer.Write(FormatHex(value));
				else
					writer.Write(value.ToString());

				if (index < lastFieldIndex)
					writer.WriteLine(",");
				writer.WriteLine();
			}
		}
	}
}
