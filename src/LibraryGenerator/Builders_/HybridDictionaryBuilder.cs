using LibraryGenerator.Writing;

namespace LibraryGenerator;

public class HybridDictionaryBuilder : ClassBuilder, IDictionaryBuilder
{
	public HybridDictionaryBuilder(string name, IEnumerable<PropertyBuilder> properties)
		: base(name, properties)
	{
	}

	public required TypeReference KeyType { get; set; }

	public required TypeReference ItemType { get; set; }


	public override void Write(TextWriter writer, IndentationProvider indent)
	{
		writer.Write(indent);
		writer.WriteLine($"namespace {JoinName(Constants.RootNamespace, Namespace)};");
		writer.WriteLine();

		writer.Write(indent);
		writer.WriteLine($"public class {Name} : global::System.Collections.Generic.Dictionary<{KeyType.QualifiedName}, {ItemType.QualifiedName}>");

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
