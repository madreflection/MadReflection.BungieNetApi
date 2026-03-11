using BungieNet.Destiny.Definitions.Common;

namespace BungieNet.Destiny.Definitions;

public class DestinyEnemyRaceDefinition : DestinyDefinition
{
	[global::System.Text.Json.Serialization.JsonPropertyName("displayProperties")]
	public required DestinyDisplayPropertiesDefinition DisplayProperties { get; set; }
}
