using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using Enjna.AppStoreConnectApi.Models;
using Enjna.AppStoreConnectApi.Models.Enums;
using Xunit;
using static Enjna.AppStoreConnectApi.Tests.TestUtilities;

namespace Enjna.AppStoreConnectApi.Tests;

/// <summary>
/// The challenge follows the one in Apple's article on configuring Game Center challenges, with the
/// leaderboard relationship that replaced the deprecated one.
/// </summary>
public class GameCenterChallengeTests
{
    [Fact]
    public async Task CreatesAChallengeWithItsFirstVersion()
    {
        const string attributes =
            """
            {"referenceName":"Latte Duel","vendorIdentifier":"grp.com.example.coffee.latteduel",
            "challengeType":"LEADERBOARD","repeatable":true}
            """;
        var (client, handler) = GetClientWithBody(
            """{"data":{"type":"gameCenterChallenges","id":"challenge-1","attributes":""" + attributes + "}}",
            HttpStatusCode.Created);

        var response = await client.CreateGameCenterChallengeAsync(
            new GameCenterChallengeCreateRequest
            {
                Data = new GameCenterChallengeCreateRequestData
                {
                    Attributes = new GameCenterChallengeCreateRequestDataAttributes
                    {
                        ReferenceName = "Latte Duel",
                        VendorIdentifier = "grp.com.example.coffee.latteduel",
                        ChallengeType = GameCenterChallengeType.Leaderboard,
                        Repeatable = true
                    },
                    Relationships = new GameCenterChallengeCreateRequestDataRelationships
                    {
                        GameCenterGroup = RelationshipDeclaration.To("gameCenterGroups", "group-1"),
                        LeaderboardV2 = RelationshipDeclaration.To("gameCenterLeaderboards", "leaderboard-1"),
                        Versions = RelationshipDeclarationList.To("gameCenterChallengeVersions", "${version1}")
                    }
                },
                Included = [new GameCenterChallengeVersionInlineCreate { Id = "${version1}" }]
            },
            TestContext.Current.CancellationToken);

        AssertSentJson(
            handler,
            HttpMethod.Post,
            "/v1/gameCenterChallenges",
            """{"data":{"type":"gameCenterChallenges","attributes":""" + attributes
                + """
                ,"relationships":{
                "gameCenterGroup":{"data":{"type":"gameCenterGroups","id":"group-1"}},
                "leaderboardV2":{"data":{"type":"gameCenterLeaderboards","id":"leaderboard-1"}},
                "versions":{"data":[{"type":"gameCenterChallengeVersions","id":"${version1}"}]}}},
                "included":[{"type":"gameCenterChallengeVersions","id":"${version1}"}]}
            """);

        var challenge = response.Data.Attributes!;
        Assert.Equal("Latte Duel", challenge.ReferenceName);
        Assert.Equal("grp.com.example.coffee.latteduel", challenge.VendorIdentifier);
        Assert.Equal(GameCenterChallengeType.Leaderboard, challenge.ChallengeType);
        Assert.True(challenge.Repeatable);
        Assert.Null(challenge.Archived);
    }

    [Fact]
    public async Task UpdatesAnAttributeAndTheLeaderboard()
    {
        var (client, handler) = GetClientWithBody(
            """{"data":{"type":"gameCenterChallenges","id":"challenge-1","attributes":{"archived":true,"challengeType":"SOMETHING_NEW"}}}""");

        var response = await client.UpdateGameCenterChallengeAsync(
            "challenge-1",
            new GameCenterChallengeUpdateRequest
            {
                Data = new GameCenterChallengeUpdateRequestData
                {
                    Id = "challenge-1",
                    Attributes = new GameCenterChallengeUpdateRequestDataAttributes { Archived = true },
                    Relationships = new GameCenterChallengeUpdateRequestDataRelationships
                    {
                        LeaderboardV2 = RelationshipDeclaration.To("gameCenterLeaderboards", "leaderboard-2")
                    }
                }
            },
            TestContext.Current.CancellationToken);

        AssertSentJson(
            handler,
            HttpMethod.Patch,
            "/v1/gameCenterChallenges/challenge-1",
            """
            {"data":{"type":"gameCenterChallenges","id":"challenge-1","attributes":{"archived":true},
            "relationships":{"leaderboardV2":{"data":{"type":"gameCenterLeaderboards","id":"leaderboard-2"}}}}}
            """);
        Assert.True(response.Data.Attributes!.Archived);
        Assert.Equal(GameCenterChallengeType._Unmapped, response.Data.Attributes.ChallengeType);
    }

    [Fact]
    public async Task CreatesAVersion()
    {
        var (client, handler) = GetClientWithBody(
            """{"data":{"type":"gameCenterChallengeVersions","id":"version-2","attributes":{"version":2,"state":"PREPARE_FOR_SUBMISSION"}}}""",
            HttpStatusCode.Created);

        var response = await client.CreateGameCenterChallengeVersionAsync(
            new GameCenterChallengeVersionCreateRequest
            {
                Data = new GameCenterChallengeVersionCreateRequestData
                {
                    Relationships = new GameCenterChallengeVersionCreateRequestDataRelationships
                    {
                        Challenge = RelationshipDeclaration.To("gameCenterChallenges", "challenge-1")
                    }
                }
            },
            TestContext.Current.CancellationToken);

        AssertSentJson(
            handler,
            HttpMethod.Post,
            "/v1/gameCenterChallengeVersions",
            """{"data":{"type":"gameCenterChallengeVersions","relationships":{"challenge":{"data":{"type":"gameCenterChallenges","id":"challenge-1"}}}}}""");
        Assert.Equal("version-2", response.Data.Id);
        Assert.Equal(2, response.Data.Attributes!.Version);
        Assert.Equal(GameCenterVersionState.PrepareForSubmission, response.Data.Attributes.State);
    }

    [Fact]
    public async Task CreatesALocalization()
    {
        const string attributes =
            """
            {"locale":"en-US","name":"Latte Duel","description":"Pour the best latte."}
            """;
        var (client, handler) = GetClientWithBody(
            """{"data":{"type":"gameCenterChallengeLocalizations","id":"localization-1","attributes":""" + attributes + "}}",
            HttpStatusCode.Created);

        var response = await client.CreateGameCenterChallengeLocalizationAsync(
            new GameCenterChallengeLocalizationCreateRequest
            {
                Data = new GameCenterChallengeLocalizationCreateRequestData
                {
                    Attributes = new GameCenterChallengeLocalizationCreateRequestDataAttributes
                    {
                        Locale = "en-US",
                        Name = "Latte Duel",
                        Description = "Pour the best latte."
                    },
                    Relationships = new GameCenterChallengeLocalizationCreateRequestDataRelationships
                    {
                        Version = RelationshipDeclaration.To("gameCenterChallengeVersions", "version-2")
                    }
                }
            },
            TestContext.Current.CancellationToken);

        AssertSentJson(
            handler,
            HttpMethod.Post,
            "/v1/gameCenterChallengeLocalizations",
            """{"data":{"type":"gameCenterChallengeLocalizations","attributes":""" + attributes
                + ""","relationships":{"version":{"data":{"type":"gameCenterChallengeVersions","id":"version-2"}}}}}""");

        var localization = response.Data.Attributes!;
        Assert.Equal("en-US", localization.Locale);
        Assert.Equal("Latte Duel", localization.Name);
        Assert.Equal("Pour the best latte.", localization.Description);
    }

    [Fact]
    public async Task ClearsTheDescriptionOfALocalization()
    {
        var (client, handler) = GetClientWithBody("""{"data":{"type":"gameCenterChallengeLocalizations","id":"localization-1"}}""");

        await client.UpdateGameCenterChallengeLocalizationAsync(
            "localization-1",
            new GameCenterChallengeLocalizationUpdateRequest
            {
                Data = new GameCenterChallengeLocalizationUpdateRequestData
                {
                    Id = "localization-1",
                    Attributes = new GameCenterChallengeLocalizationUpdateRequestDataAttributes { Name = "New name", Description = null }
                }
            },
            TestContext.Current.CancellationToken);

        AssertSentJson(
            handler,
            HttpMethod.Patch,
            "/v1/gameCenterChallengeLocalizations/localization-1",
            """{"data":{"type":"gameCenterChallengeLocalizations","id":"localization-1","attributes":{"name":"New name","description":null}}}""");
    }

    [Fact]
    public async Task ReservesAndCommitsAnImage()
    {
        var handler = new TestHttpMessageHandler()
            .EnqueueJson(
                """
                {"data":{"type":"gameCenterChallengeImages","id":"image-1","attributes":{"fileSize":357407,"fileName":"challenge.png",
                "uploadOperations":[{"method":"PUT","url":"https://upload.example.com/part-1","length":357407,"offset":0,
                "requestHeaders":[{"name":"Content-Type","value":"image/png"}]}],
                "assetDeliveryState":{"state":"AWAITING_UPLOAD","errors":[],"warnings":null}}}}
                """,
                HttpStatusCode.Created)
            .EnqueueJson(
                """
                {"data":{"type":"gameCenterChallengeImages","id":"image-1","attributes":{
                "imageAsset":{"templateUrl":"https://example.com/{w}x{h}bb.{f}","width":512,"height":512},
                "assetDeliveryState":{"state":"COMPLETE"}}}}
                """);
        var client = CreateClient(handler);

        var reserved = await client.CreateGameCenterChallengeImageAsync(
            new GameCenterChallengeImageCreateRequest
            {
                Data = new GameCenterChallengeImageCreateRequestData
                {
                    Attributes = new GameCenterChallengeImageCreateRequestDataAttributes { FileSize = 357407, FileName = "challenge.png" },
                    Relationships = new GameCenterChallengeImageCreateRequestDataRelationships
                    {
                        Version = RelationshipDeclaration.To("gameCenterChallengeVersions", "version-2")
                    }
                }
            },
            TestContext.Current.CancellationToken);

        AssertSentJson(
            handler,
            HttpMethod.Post,
            "/v1/gameCenterChallengeImages",
            """
            {"data":{"type":"gameCenterChallengeImages","attributes":{"fileSize":357407,"fileName":"challenge.png"},
            "relationships":{"version":{"data":{"type":"gameCenterChallengeVersions","id":"version-2"}}}}}
            """);
        Assert.Equal(357407, reserved.Data.Attributes!.FileSize);
        Assert.Equal("challenge.png", reserved.Data.Attributes.FileName);
        Assert.Equal("https://upload.example.com/part-1", Assert.Single(reserved.Data.Attributes.UploadOperations!).Url);
        Assert.Equal(AppMediaAssetStateState.AwaitingUpload, reserved.Data.Attributes.AssetDeliveryState!.State);

        var committed = await client.UpdateGameCenterChallengeImageAsync(
            "image-1",
            new GameCenterChallengeImageUpdateRequest
            {
                Data = new GameCenterChallengeImageUpdateRequestData
                {
                    Id = "image-1",
                    Attributes = new GameCenterChallengeImageUpdateRequestDataAttributes { Uploaded = true }
                }
            },
            TestContext.Current.CancellationToken);

        AssertSentJson(
            handler,
            HttpMethod.Patch,
            "/v1/gameCenterChallengeImages/image-1",
            """{"data":{"type":"gameCenterChallengeImages","id":"image-1","attributes":{"uploaded":true}}}""");
        Assert.Equal(512, committed.Data.Attributes!.ImageAsset!.Width);
        Assert.Equal(AppMediaAssetStateState.Complete, committed.Data.Attributes.AssetDeliveryState!.State);
    }

    [Fact]
    public async Task ReplacesTheLeaderboardAndTheEarliestVersions()
    {
        await AssertLinkage(
            HttpMethod.Patch,
            "/v1/gameCenterChallenges/1/relationships/leaderboardV2",
            """{"data":{"type":"gameCenterLeaderboards","id":"leaderboard-1"}}""",
            (client, token) => client.ReplaceLeaderboardForGameCenterChallengeAsync("1", "leaderboard-1", token));
        await AssertLinkage(
            HttpMethod.Patch,
            "/v1/gameCenterDetails/1/relationships/challengesMinimumPlatformVersions",
            """{"data":[{"type":"appStoreVersions","id":"ios"},{"type":"appStoreVersions","id":"tvos"}]}""",
            (client, token) => client.ReplaceChallengesMinimumPlatformVersionsForGameCenterDetailAsync("1", ["ios", "tvos"], token));
    }

    [Fact]
    public async Task ReadsEveryRouteWithItsQuery()
    {
        var query = new AppStoreConnectQuery().Limit(5);

        await AssertList("/v1/gameCenterDetails/1/gameCenterChallenges", (client, token) => client.ListChallengesForGameCenterDetailAsync("1", query, token));
        await AssertList("/v1/gameCenterDetails/1/relationships/gameCenterChallenges", (client, token) => client.ListChallengeIdsForGameCenterDetailAsync("1", query, token));
        await AssertList("/v1/gameCenterGroups/1/gameCenterChallenges", (client, token) => client.ListChallengesForGameCenterGroupAsync("1", query, token));
        await AssertList("/v1/gameCenterGroups/1/relationships/gameCenterChallenges", (client, token) => client.ListChallengeIdsForGameCenterGroupAsync("1", query, token));
        await AssertList("/v1/gameCenterChallenges/1/versions", (client, token) => client.ListVersionsForGameCenterChallengeAsync("1", query, token));
        await AssertList("/v1/gameCenterChallenges/1/relationships/versions", (client, token) => client.ListVersionIdsForGameCenterChallengeAsync("1", query, token));
        await AssertList("/v1/gameCenterChallengeVersions/1/localizations", (client, token) => client.ListLocalizationsForGameCenterChallengeVersionAsync("1", query, token));
        await AssertList("/v1/gameCenterChallengeVersions/1/relationships/localizations", (client, token) => client.ListLocalizationIdsForGameCenterChallengeVersionAsync("1", query, token));

        await AssertRead("/v1/gameCenterChallenges/1?fields[gameCenterChallenges]=referenceName", (client, token) => client.GetGameCenterChallengeAsync("1", new AppStoreConnectQuery().Fields("gameCenterChallenges", "referenceName"), token));
        await AssertRead("/v1/gameCenterChallengeVersions/1?fields[gameCenterChallengeVersions]=version", (client, token) => client.GetGameCenterChallengeVersionAsync("1", new AppStoreConnectQuery().Fields("gameCenterChallengeVersions", "version"), token));
        await AssertRead("/v1/gameCenterChallengeVersions/1/defaultImage?fields[gameCenterChallengeImages]=fileSize", (client, token) => client.GetDefaultImageForGameCenterChallengeVersionAsync("1", new AppStoreConnectQuery().Fields("gameCenterChallengeImages", "fileSize"), token));
        await AssertRead("/v1/gameCenterChallengeVersions/1/relationships/defaultImage", (client, token) => client.GetDefaultImageIdForGameCenterChallengeVersionAsync("1", token));
        await AssertRead("/v1/gameCenterChallengeLocalizations/1?fields[gameCenterChallengeLocalizations]=locale", (client, token) => client.GetGameCenterChallengeLocalizationAsync("1", new AppStoreConnectQuery().Fields("gameCenterChallengeLocalizations", "locale"), token));
        await AssertRead("/v1/gameCenterChallengeLocalizations/1/image?fields[gameCenterChallengeImages]=fileSize", (client, token) => client.GetImageForGameCenterChallengeLocalizationAsync("1", new AppStoreConnectQuery().Fields("gameCenterChallengeImages", "fileSize"), token));
        await AssertRead("/v1/gameCenterChallengeLocalizations/1/relationships/image", (client, token) => client.GetImageIdForGameCenterChallengeLocalizationAsync("1", token));
        await AssertRead("/v1/gameCenterChallengeImages/1?fields[gameCenterChallengeImages]=fileSize", (client, token) => client.GetGameCenterChallengeImageAsync("1", new AppStoreConnectQuery().Fields("gameCenterChallengeImages", "fileSize"), token));
    }

    [Fact]
    public async Task DeletesWithoutABody()
    {
        await AssertDelete("/v1/gameCenterChallenges/1", (client, token) => client.DeleteGameCenterChallengeAsync("1", token));
        await AssertDelete("/v1/gameCenterChallengeLocalizations/1", (client, token) => client.DeleteGameCenterChallengeLocalizationAsync("1", token));
        await AssertDelete("/v1/gameCenterChallengeImages/1", (client, token) => client.DeleteGameCenterChallengeImageAsync("1", token));
    }
}
