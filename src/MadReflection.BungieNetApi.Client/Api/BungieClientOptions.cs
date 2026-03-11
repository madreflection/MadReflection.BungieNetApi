using Microsoft.Extensions.Options;

namespace BungieNet.Api;

public class BungieClientOptions : IOptions<BungieClientOptions>
{
	public long TimeoutMilliseconds { get; set; } = 10000;

	BungieClientOptions IOptions<BungieClientOptions>.Value => this;
}
