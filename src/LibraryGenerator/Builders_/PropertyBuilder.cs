namespace LibraryGenerator;

public class PropertyBuilder : Builder
{
	public PropertyBuilder(string name)
		: base(name)
	{
	}


	public TypeReference Type { get; set; }
}
