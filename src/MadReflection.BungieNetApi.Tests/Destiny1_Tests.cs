using BungieNet.Api;
using MadReflection.BungieNetApi.Tests.Fixtures;

namespace MadReflection.BungieNetApi.Tests;

public class Destiny1_Tests
{
	private readonly IBungieClient _client;


	public Destiny1_Tests(BungieClientFixture bungieClientFixture)
	{
		_client = bungieClientFixture.Client;
	}


	[Fact]
	public async Task Test01_GetDestinyManifest()
	{
		// Arrange
		CancellationToken cancellationToken = TestContext.Current.CancellationToken;

		// Act
		await _client.Destiny1.GetDestinyManifest(cancellationToken);

		// Assert
	}
}
