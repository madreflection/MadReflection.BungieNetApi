namespace LibraryGenerator;

public class AnonymousEnumBuilder : EnumBuilder
{
	public AnonymousEnumBuilder(Type underlyingType, bool isFlags, IEnumerable<EnumFieldBuilder> fields)
		: base("<anonymous>", underlyingType, isFlags, fields)
	{
	}
}
