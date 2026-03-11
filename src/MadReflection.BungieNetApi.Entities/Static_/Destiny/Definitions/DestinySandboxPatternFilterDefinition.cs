using System.Collections.Generic;

namespace BungieNet.Destiny.Definitions;

public class DestinySandboxPatternFilterDefinition
{
	[global::System.Text.Json.Serialization.JsonPropertyName("artArrangementRegionHash")]
	public uint ArtArrangementRegionHash { get; set; }

	[global::System.Text.Json.Serialization.JsonPropertyName("artArrangementRegionIndex")]
	public int ArtArrangementRegionIndex { get; set; }

	[global::System.Text.Json.Serialization.JsonPropertyName("statHash")]
	public uint StatHash { get; set; }

	[global::System.Text.Json.Serialization.JsonPropertyName("arrangementIndexByStatValue")]
	public required Dictionary<int, int> ArrangementIndexByStatValue { get; set; }
}
