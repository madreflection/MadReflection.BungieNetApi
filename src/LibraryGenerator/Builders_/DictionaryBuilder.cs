using LibraryGenerator.Writing;

namespace LibraryGenerator;

public class DictionaryBuilder : TypeBuilder, IDictionaryBuilder
{
	public DictionaryBuilder()
		: base("{,}")
	{
	}


	public required TypeReference KeyType { get; set; }

	public required TypeReference ItemType { get; set; }
}
