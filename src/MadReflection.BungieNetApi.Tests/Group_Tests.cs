using BungieNet.Api;
using BungieNet.GroupsV2;
using MadReflection.BungieNetApi.Tests.Fixtures;

namespace MadReflection.BungieNetApi.Tests;

public class Group_Tests
{
	private readonly IBungieClient _client;


	public Group_Tests(BungieClientFixture bungieClientFixture)
	{
		_client = bungieClientFixture.Client;
	}


	[Fact]
	public async Task Test01_FindGroup()
	{
		// Arrange
		var query = new GroupQuery()
		{
			Name = "Burden"
		};
		CancellationToken cancellationToken = TestContext.Current.CancellationToken;

		// Act
		GroupSearchResponse result = await _client.GroupV2.GroupSearch(query, cancellationToken);

		// Assert
	}
}
