using LibraryGenerator.Writing;

namespace LibraryGenerator;

public class ClassBuilder : TypeBuilder
{
	public ClassBuilder(string name, IEnumerable<PropertyBuilder> properties)
		: base(name)
	{
		Properties = properties.ToArray();
	}

	public TypeReference BaseType { get; set; }
	public PropertyBuilder[] Properties { get; set; }

	public override void Write(TextWriter writer, IndentationProvider indent)
	{
		writer.Write(indent);
		writer.WriteLine($"namespace {JoinName(Constants.RootNamespace, Namespace)};");
		writer.WriteLine();

		if (!string.IsNullOrEmpty(Description))
		{
			writer.Write(indent);
			writer.WriteLine("/// <summary>");
			foreach (string line in Description.Split("\r\n", StringSplitOptions.None))
			{
				writer.Write(indent);
				writer.WriteLine($"/// {EscapeHtmlString(line)}");
			}
			writer.Write(indent);
			writer.WriteLine("/// </summary>");
		}

		writer.Write(indent);
		writer.Write($"public partial class {Name}");
		if (BaseType.IsValid)
			writer.Write($" : {BaseType.QualifiedName}");
		writer.WriteLine();

		using (new CodeBlock(writer, indent))
		{
			foreach (var (index, property) in Properties.Index())
			{
				if (index > 0)
					writer.WriteLine();

				property.Write(writer, indent);
			}
		}
	}
}
