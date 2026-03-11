namespace LibraryGenerator;

internal interface IDictionaryBuilder
{
	public TypeReference KeyType { get; set; }
	public TypeReference ItemType { get; set; }
}
