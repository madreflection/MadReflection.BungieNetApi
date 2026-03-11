using BungieNet.Destiny.Definitions.Common;

namespace BungieNet.Destiny.Definitions;

public class DestinyBondDefinition : DestinyDefinition
{
	[global::System.Text.Json.Serialization.JsonPropertyName("displayProperties")]
	public required DestinyDisplayPropertiesDefinition DisplayProperties { get; set; }

	[global::System.Text.Json.Serialization.JsonPropertyName("providedUnlockHash")]
	public uint ProvidedUnlockHash { get; set; }

	[global::System.Text.Json.Serialization.JsonPropertyName("providedUnlockValueHash")]
	public uint ProvidedUnlockValueHash { get; set; }
}
