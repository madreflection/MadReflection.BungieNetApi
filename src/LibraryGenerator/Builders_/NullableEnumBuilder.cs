namespace LibraryGenerator;

//[Obsolete("Nullability should belong to the property, not the type.")]
public class NullableEnumBuilder : TypeBuilder
{
	public NullableEnumBuilder(EnumBuilder enumBuilder)
		: base($"{enumBuilder.Name}?")
	{
		EnumBuilder = enumBuilder;
	}


	public EnumBuilder EnumBuilder { get; }
}
