namespace LibraryGenerator;

public class EnumFieldBuilder : Builder
{
	public EnumFieldBuilder(string name)
		: base(name)
	{
	}


	public string NumericValue { get; set; }

	public object Value { get; set; }
}
