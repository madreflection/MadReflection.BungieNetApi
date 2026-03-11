using BungieNet;
using BungieNet.Api;
using BungieNet.Destiny;
using BungieNet.Destiny.Config;
using BungieNet.Destiny.Responses;
using BungieNet.User;
using MadReflection.BungieNetApi.Tests.Fixtures;

namespace MadReflection.BungieNetApi.Tests;

public class Destiny2_Tests
{
	private readonly IBungieClient _client;


	public Destiny2_Tests(BungieClientFixture bungieClientFixture)
	{
		_client = bungieClientFixture.Client;
	}


	[Fact]
	public async Task Test01_GetDestinyManifest()
	{
		// Arrange
		CancellationToken cancellationToken = TestContext.Current.CancellationToken;

		// Act
		DestinyManifest manifest = await _client.Destiny2.GetDestinyManifest(cancellationToken);

		// Assert
	}

	[Fact]
	public async Task Test02_SearchDestinyPlayer()
	{
		// Arrange
		ExactSearchRequest exactSearchRequest = new ExactSearchRequest()
		{
			DisplayName = Constants.APublicFigure_PsnId,
			DisplayNameCode = 0
		};
		CancellationToken cancellationToken = TestContext.Current.CancellationToken;

		// Act
		UserInfoCard[] result = await _client.Destiny2.SearchDestinyPlayerByBungieName(exactSearchRequest, BungieMembershipType.TigerPsn, cancellationToken);

		// Assert
	}

	[Theory]
	[InlineData(Constants.APublicFigure_MembershipId)]
	public async Task Test03_GetProfile(long destinyMembershipId)
	{
		// Arrange
		CancellationToken cancellationToken = TestContext.Current.CancellationToken;

		// Act
		DestinyProfileResponse profile = await _client.Destiny2.GetProfile(destinyMembershipId, BungieMembershipType.TigerPsn, DestinyComponentTypes.Profile, cancellationToken);

		// Assert
	}

	[Theory]
	[InlineData(Constants.APublicFigure_MembershipId, Constants.APublicFigure_Character1)]
	[InlineData(Constants.APublicFigure_MembershipId, Constants.APublicFigure_Character2)]
	[InlineData(Constants.APublicFigure_MembershipId, Constants.APublicFigure_Character3)]
	public async Task Test04_GetCharacter(long destinyMembershipId, long characterId)
	{
		// Arrange
		CancellationToken cancellationToken = TestContext.Current.CancellationToken;

		// Act
		DestinyCharacterResponse character = await _client.Destiny2.GetCharacter(characterId, destinyMembershipId, BungieMembershipType.TigerPsn, DestinyComponentTypes.Profile, cancellationToken);

		// Assert
	}
}
