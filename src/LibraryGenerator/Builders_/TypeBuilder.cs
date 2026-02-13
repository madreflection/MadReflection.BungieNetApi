namespace LibraryGenerator;

public abstract class TypeBuilder : Builder
{
	public TypeBuilder(string name)
		: base(name)
	{
	}


	public string Namespace { get; set; } = "";
}
