using System;

namespace BungieNet.Api;

[Serializable]
public class BungieClientException : Exception
{
	public BungieClientException(string message)
		: base(message)
	{
	}

	public BungieClientException(string message, Exception innerException)
		: base(message, innerException)
	{
	}
}
