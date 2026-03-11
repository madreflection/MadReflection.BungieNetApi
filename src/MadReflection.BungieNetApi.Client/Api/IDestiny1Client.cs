using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using BungieNet.Destiny.Config;

namespace BungieNet.Api;

public interface IDestiny1Client
{
	[Undocumented]
	Task<DestinyManifest> GetDestinyManifest(CancellationToken cancellationToken = default);
}

partial interface IBungieClient
{
	[Undocumented]
	IDestiny1Client Destiny1 { get; }
}

partial class BungieClient : IDestiny1Client
{
	[Undocumented]
	public IDestiny1Client Destiny1 => this;


	async Task<DestinyManifest> IDestiny1Client.GetDestinyManifest(CancellationToken cancellationToken)
	{
		PathPart[] pathParts =
		[
			PathPart.Literal("Destiny/Manifest")
		];
		Uri uri = GetEndpointUri(BungieEndpointBase.Destiny1, pathParts, null);
		return await SendAsync<DestinyManifest>(HttpMethod.Get, uri, null, cancellationToken).ConfigureAwait(false);
	}
}
