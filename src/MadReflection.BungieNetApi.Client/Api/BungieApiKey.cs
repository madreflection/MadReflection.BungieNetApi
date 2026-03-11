using System;

namespace BungieNet.Api;

public sealed class BungieApiKey : IBungieApiKey
{
	public BungieApiKey(string key)
	{
		ArgumentNullException.ThrowIfNull(key);

		Value = key;
	}


	public string Value { get; }
}
