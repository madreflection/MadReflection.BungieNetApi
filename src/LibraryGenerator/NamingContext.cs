using System.Collections.Immutable;

namespace LibraryGenerator;

[DebuggerNonUserCode]
internal class NamingContext
{
	public NamingContext()
		: this("", [], "", int.MinValue)
	{
	}

	public NamingContext(string schemaName, string typeName, string @namespace)
		: this(schemaName, [typeName], @namespace, 1)
	{
	}

	private NamingContext(string schemaName, IEnumerable<string> nameParts, string @namespace, int depth)
	{
		SchemaName = schemaName;
		NameParts = [.. nameParts];
		Namespace = @namespace;
		Depth = depth;
	}


	public string SchemaName { get; }

	public ImmutableArray<string> NameParts { get; }

	public string TypeName => string.Join("_", NameParts);

	public string Namespace { get; }

	public int Depth { get; }


	public NamingContext Push(string propertyName)
	{
		return new NamingContext($"{SchemaName}/{propertyName}", [..NameParts, propertyName], Namespace, Depth + 1);
	}
}
