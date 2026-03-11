using BungieNet.Api;
using MadReflection.BungieNetApi.Tests.Fixtures;

namespace MadReflection.BungieNetApi.Tests;

public class Content_Tests
{
	private readonly IBungieClient _client;


	public Content_Tests(BungieClientFixture bungieClientFixture)
	{
		_client = bungieClientFixture.Client;
	}


	[Fact]
	public async Task Test01_SearchHelpArticles()
	{
		// Arrange
		CancellationToken cancellationToken = TestContext.Current.CancellationToken;

		// Act
		var result = await _client.Content.SearchHelpArticles("triumph", "10", cancellationToken);

		// Assert
	}
}
