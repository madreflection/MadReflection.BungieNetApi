using BungieNet.Api;
using BungieNet.Applications;
using MadReflection.BungieNetApi.Tests.Fixtures;

namespace MadReflection.BungieNetApi.Tests;

public class App_Tests
{
	private readonly IBungieClient _client;


	public App_Tests(BungieClientFixture bungieClientFixture)
	{
		_client = bungieClientFixture.Client;
	}


	[Fact]
	public async Task Test01_GetBungieApplications()
	{
		// Arrange
		CancellationToken cancellationToken = TestContext.Current.CancellationToken;

		// Act
		Application[] result = await _client.App.GetBungieApplications(cancellationToken);

		// Assert
	}

	[Fact]
	public async Task Test02_GetAvailableLocales()
	{
		// Arrange
		CancellationToken cancellationToken = TestContext.Current.CancellationToken;

		// Act
		Dictionary<string, string> locales = await _client.App.GetAvailableLocales(cancellationToken);

		// Assert
	}
}
