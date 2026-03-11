using BungieNet;
using BungieNet.Api;
using BungieNet.Trending;
using MadReflection.BungieNetApi.Tests.Fixtures;

namespace MadReflection.BungieNetApi.Tests;

public class Trending_Tests
{
	private readonly IBungieClient _client;


	public Trending_Tests(BungieClientFixture bungieClientFixture)
	{
		_client = bungieClientFixture.Client;
	}


	[Fact]
	public async Task Test01_GetTrendingCategories()
	{
		// Arrange
		CancellationToken cancellationToken = TestContext.Current.CancellationToken;

		// Act
		TrendingCategories categories = await _client.Trending.GetTrendingCategories(cancellationToken);

		// Assert
	}

	[Fact]
	public async Task Test02_GetTrendingCategory()
	{
		// Arrange
		CancellationToken cancellationToken = TestContext.Current.CancellationToken;

		// Act
		SearchResultOfTrendingEntry news = await _client.Trending.GetTrendingCategory("News", 0, cancellationToken);

		// Assert
	}

	[Fact]
	public async Task Test03_GetTrendingEntryDetail()
	{
		// Arrange
		CancellationToken cancellationToken = TestContext.Current.CancellationToken;

		// Act
		TrendingDetail entryDetail = await _client.Trending.GetTrendingEntryDetail("46359", TrendingEntryType.News, cancellationToken);

		// Assert
	}
}
