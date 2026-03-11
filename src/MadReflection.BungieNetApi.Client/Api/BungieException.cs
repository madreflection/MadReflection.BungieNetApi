using System;
using System.Collections.Generic;

namespace BungieNet;

[Serializable]
public sealed class BungieException : Exception
{
	public BungieException(Exceptions.PlatformErrorCodes errorCode, string errorStatus, string message, Dictionary<string, string>? messageData)
		: base(message)
	{
		ErrorCode = errorCode;
		ErrorStatus = errorStatus;
		MessageData = messageData;
	}


	public Exceptions.PlatformErrorCodes ErrorCode { get; }

	public string ErrorStatus { get; }

	public Dictionary<string, string>? MessageData { get; }
}
