using LibraryGenerator.Writing;

namespace LibraryGenerator;

public class PropertyBuilder : Builder
{
	public PropertyBuilder(string name)
		: base(name)
	{
	}


	public TypeReference Type { get; set; }

	public bool IsNullable { get; set; }


	public override void Write(TextWriter writer, IndentationProvider indent)
	{
		if (!string.IsNullOrEmpty(Description))
		{
			writer.Write(indent);
			writer.WriteLine($"/// <summary>");
			foreach (string line in Description.Split("\r\n", StringSplitOptions.None))
			{
				writer.Write(indent);
				writer.WriteLine($"/// {EscapeHtmlString(line)}");
			}
			writer.Write(indent);
			writer.WriteLine($"/// </summary>");
		}

		string nullable = Type.Type?.IsValueType is true ? "?" : "";

		writer.Write(indent);
		writer.WriteLine($"[global::System.Text.Json.Serialization.JsonPropertyName(\"{JsonName}\")]");

		writer.Write(indent);
		writer.WriteLine($"public {Type.QualifiedName}{nullable} {Name} {{ get; set; }}");
	}
}
