using Microsoft.Extensions.Options;

namespace BungieNet.Api;

public partial class BungieClient : BungieClientBase, IBungieClient
{
	public BungieClient(IBungieApiKey apiKey, IOptions<BungieClientOptions>? options = null)
		: base(apiKey, options)
	{
	}
}
