namespace LibraryGenerator;

public class ArrayBuilder : TypeBuilder
{
	public ArrayBuilder(string name)
		: base(name)
	{
	}


	public TypeReference ElementType { get; set; }
}
