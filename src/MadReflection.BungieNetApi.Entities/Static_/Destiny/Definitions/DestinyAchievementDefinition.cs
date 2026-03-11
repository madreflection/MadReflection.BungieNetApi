using BungieNet.Destiny.Definitions.Common;

namespace BungieNet.Destiny.Definitions;

public class DestinyAchievementDefinition : DestinyDefinition
{
	[global::System.Text.Json.Serialization.JsonPropertyName("displayProperties")]
	public required DestinyDisplayPropertiesDefinition DisplayProperties { get; set; }

	[global::System.Text.Json.Serialization.JsonPropertyName("acccumulatorThreshold")]
	public int AccumulatorThreshold { get; set; }  // The JSON property is misspelled.

	[global::System.Text.Json.Serialization.JsonPropertyName("platformIndex")]
	public int PlatformIndex { get; set; }
}
