using System;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using Enjna.AppStoreConnectApi.Models;
using Enjna.AppStoreConnectApi.Models.Enums;
using Xunit;
using static Enjna.AppStoreConnectApi.Tests.TestUtilities;

namespace Enjna.AppStoreConnectApi.Tests;

/// <summary>
/// The responses that read a Game Center detail and app versions are Apple's own examples.
/// </summary>
public class GameCenterTests
{
    [Fact]
    public async Task EnablesGameCenterForAnApp()
    {
        var (client, handler) = GetClientWithJson("models.gameCenterDetailResponse.json", HttpStatusCode.Created);

        var response = await client.CreateGameCenterDetailAsync(
            new GameCenterDetailCreateRequest
            {
                Data = new GameCenterDetailCreateRequestData
                {
                    Relationships = new GameCenterDetailCreateRequestDataRelationships
                    {
                        App = RelationshipDeclaration.To("apps", "6449448109")
                    }
                }
            },
            TestContext.Current.CancellationToken);

        AssertSentJson(
            handler,
            HttpMethod.Post,
            "/v1/gameCenterDetails",
            """{"data":{"type":"gameCenterDetails","relationships":{"app":{"data":{"type":"apps","id":"6449448109"}}}}}""");
        Assert.Equal("gameCenterDetails", response.Data.Type);
        Assert.Equal("6fd13854-b796-4cb5-87e1-9f2d15d3d7b9", response.Data.Id);
        Assert.False(response.Data.Attributes!.ArcadeEnabled);
        Assert.True(response.Data.Relationships!.ContainsKey("blockedPlayers"));
    }

    [Fact]
    public async Task MovesAGameOutOfItsGroup()
    {
        var (client, handler) = GetClientWithBody("""{"data":{"type":"gameCenterDetails","id":"detail-1"}}""");

        await client.UpdateGameCenterDetailAsync(
            "detail-1",
            new GameCenterDetailUpdateRequest
            {
                Data = new GameCenterDetailUpdateRequestData
                {
                    Id = "detail-1",
                    Relationships = new GameCenterDetailUpdateRequestDataRelationships
                    {
                        GameCenterGroup = new RelationshipDeclaration { Data = null },
                        DefaultLeaderboardV2 = RelationshipDeclaration.To("gameCenterLeaderboards", "leaderboard-1")
                    }
                }
            },
            TestContext.Current.CancellationToken);

        AssertSentJson(
            handler,
            HttpMethod.Patch,
            "/v1/gameCenterDetails/detail-1",
            """
            {"data":{"type":"gameCenterDetails","id":"detail-1","relationships":{"gameCenterGroup":{"data":null},
            "defaultLeaderboardV2":{"data":{"type":"gameCenterLeaderboards","id":"leaderboard-1"}}}}}
            """);
    }

    [Fact]
    public async Task ListsTheAppVersionsOfAGame()
    {
        var (client, handler) = GetClientWithJson("models.gameCenterAppVersionsResponse.json");

        var response = await client.ListAppVersionsForGameCenterDetailAsync(
            "83b895ff-7bfe-5056-1208-ffd0d6a74e46",
            new AppStoreConnectQuery().Limit(5),
            TestContext.Current.CancellationToken);

        Assert.Equal(response.Links.Self, handler.CapturedRequest!.RequestUri!.ToString());
        Assert.Equal(
            [("1d9b87fb-80c4-44eb-a114-a51aeebd82fc", false), ("6ee80093-de91-9073-a043-4e7dcd28ae7b", true)],
            response.Data.Select(version => (version.Id, version.Attributes!.Enabled!.Value)));
        Assert.Contains("cursor=", response.Links.Next);
    }

    [Fact]
    public async Task AddsAnAppVersionAndEnablesGameCenterForIt()
    {
        var handler = new TestHttpMessageHandler()
            .EnqueueJson(ReadResourceAsString("models.gameCenterAppVersionResponse.json"), HttpStatusCode.Created)
            .EnqueueJson("""{"data":{"type":"gameCenterAppVersions","id":"app-version-1","attributes":{"enabled":true}}}""");
        var client = CreateClient(handler);

        var created = await client.CreateGameCenterAppVersionAsync(
            new GameCenterAppVersionCreateRequest
            {
                Data = new GameCenterAppVersionCreateRequestData
                {
                    Relationships = new GameCenterAppVersionCreateRequestDataRelationships
                    {
                        AppStoreVersion = RelationshipDeclaration.To("appStoreVersions", "app-store-version-1")
                    }
                }
            },
            TestContext.Current.CancellationToken);

        AssertSentJson(
            handler,
            HttpMethod.Post,
            "/v1/gameCenterAppVersions",
            """
            {"data":{"type":"gameCenterAppVersions","relationships":{
            "appStoreVersion":{"data":{"type":"appStoreVersions","id":"app-store-version-1"}}}}}
            """);
        Assert.False(created.Data.Attributes!.Enabled);

        var enabled = await client.UpdateGameCenterAppVersionAsync(
            "app-version-1",
            new GameCenterAppVersionUpdateRequest
            {
                Data = new GameCenterAppVersionUpdateRequestData
                {
                    Id = "app-version-1",
                    Attributes = new GameCenterAppVersionUpdateRequestDataAttributes { Enabled = true }
                }
            },
            TestContext.Current.CancellationToken);

        AssertSentJson(
            handler,
            HttpMethod.Patch,
            "/v1/gameCenterAppVersions/app-version-1",
            """{"data":{"type":"gameCenterAppVersions","id":"app-version-1","attributes":{"enabled":true}}}""");
        Assert.True(enabled.Data.Attributes!.Enabled);
    }

    [Fact]
    public async Task ChangesWhichAppVersionsAreCompatible()
    {
        await AssertLinkage(
            HttpMethod.Post,
            "/v1/gameCenterAppVersions/1/relationships/compatibilityVersions",
            """{"data":[{"type":"gameCenterAppVersions","id":"a"},{"type":"gameCenterAppVersions","id":"b"}]}""",
            (client, token) => client.AddCompatibilityVersionsToGameCenterAppVersionAsync("1", ["a", "b"], token));
        await AssertLinkage(
            HttpMethod.Delete,
            "/v1/gameCenterAppVersions/1/relationships/compatibilityVersions",
            """{"data":[{"type":"gameCenterAppVersions","id":"a"}]}""",
            (client, token) => client.RemoveCompatibilityVersionsFromGameCenterAppVersionAsync("1", ["a"], token));
    }

    [Fact]
    public async Task ReadsTheAppStoreVersionOfAnAppVersion()
    {
        var (client, handler) = GetClientWithBody(
            """
            {"data":{"type":"appStoreVersions","id":"app-store-version-1","attributes":{"platform":"IOS","versionString":"1.0.2",
            "appStoreState":"READY_FOR_SALE","appVersionState":"READY_FOR_DISTRIBUTION","copyright":"2026 Example","reviewType":"APP_STORE",
            "releaseType":"SCHEDULED","earliestReleaseDate":"2026-12-01T09:00:00Z","usesIdfa":null,"downloadable":true,
            "createdDate":"2026-11-20T10:15:00-08:00"}}}
            """);

        var response = await client.GetAppStoreVersionForGameCenterAppVersionAsync(
            "app-version-1",
            cancellationToken: TestContext.Current.CancellationToken);

        Assert.Equal(BaseUrl + "/v1/gameCenterAppVersions/app-version-1/appStoreVersion", handler.CapturedRequest!.RequestUri!.ToString());

        var version = response.Data.Attributes!;
        Assert.Equal(Platform.Ios, version.Platform);
        Assert.Equal("1.0.2", version.VersionString);
        Assert.Equal(AppVersionState.ReadyForDistribution, version.AppVersionState);
        Assert.Equal("2026 Example", version.Copyright);
        Assert.Equal(AppStoreVersionReviewType.AppStore, version.ReviewType);
        Assert.Equal(AppStoreVersionReleaseType.Scheduled, version.ReleaseType);
        Assert.Equal(new DateTimeOffset(2026, 12, 1, 9, 0, 0, TimeSpan.Zero), version.EarliestReleaseDate);
        Assert.True(version.Downloadable);
        Assert.Equal(new DateTimeOffset(2026, 11, 20, 10, 15, 0, TimeSpan.FromHours(-8)), version.CreatedDate);
    }

    [Fact]
    public async Task CreatesAndRenamesAGroup()
    {
        var handler = new TestHttpMessageHandler()
            .EnqueueJson(
                """{"data":{"type":"gameCenterGroups","id":"group-1","attributes":{"referenceName":"Coffee games"}}}""",
                HttpStatusCode.Created)
            .EnqueueJson("""{"data":{"type":"gameCenterGroups","id":"group-1","attributes":{"referenceName":"Tea games"}}}""");
        var client = CreateClient(handler);

        var created = await client.CreateGameCenterGroupAsync(
            new GameCenterGroupCreateRequest
            {
                Data = new GameCenterGroupCreateRequestData
                {
                    Attributes = new GameCenterGroupCreateRequestDataAttributes { ReferenceName = "Coffee games" }
                }
            },
            TestContext.Current.CancellationToken);

        AssertSentJson(
            handler,
            HttpMethod.Post,
            "/v1/gameCenterGroups",
            """{"data":{"type":"gameCenterGroups","attributes":{"referenceName":"Coffee games"}}}""");
        Assert.Equal("Coffee games", created.Data.Attributes!.ReferenceName);

        var renamed = await client.UpdateGameCenterGroupAsync(
            "group-1",
            new GameCenterGroupUpdateRequest
            {
                Data = new GameCenterGroupUpdateRequestData
                {
                    Id = "group-1",
                    Attributes = new GameCenterGroupUpdateRequestDataAttributes { ReferenceName = "Tea games" }
                }
            },
            TestContext.Current.CancellationToken);

        AssertSentJson(
            handler,
            HttpMethod.Patch,
            "/v1/gameCenterGroups/group-1",
            """{"data":{"type":"gameCenterGroups","id":"group-1","attributes":{"referenceName":"Tea games"}}}""");
        Assert.Equal("Tea games", renamed.Data.Attributes!.ReferenceName);
    }

    [Fact]
    public async Task BlocksAPlayerByTheirGameScopedId()
    {
        const string player = "A:_5f21e308073d18f9b3afdc37f646e851";
        var (client, handler) = GetClientWithBody(
            """
            {"data":{"type":"gameCenterDetailPlayers","id":"A:_5f21e308073d18f9b3afdc37f646e851",
            "attributes":{"nickname":"barista","blocked":true,"bundleId":"com.example.coffee"}}}
            """);

        var response = await client.UpdateGameCenterDetailPlayerAsync(
            player,
            new GameCenterDetailPlayerUpdateRequest
            {
                Data = new GameCenterDetailPlayerUpdateRequestData
                {
                    Id = player,
                    Attributes = new GameCenterDetailPlayerUpdateRequestDataAttributes
                    {
                        Blocked = true,
                        BundleId = "com.example.coffee"
                    }
                }
            },
            TestContext.Current.CancellationToken);

        AssertSentJson(
            handler,
            HttpMethod.Patch,
            "/v1/gameCenterDetailPlayers/A:_5f21e308073d18f9b3afdc37f646e851",
            """
            {"data":{"type":"gameCenterDetailPlayers","id":"A:_5f21e308073d18f9b3afdc37f646e851",
            "attributes":{"blocked":true,"bundleId":"com.example.coffee"}}}
            """);
        Assert.Equal(player, response.Data.Id);
        Assert.Equal("barista", response.Data.Attributes!.Nickname);
        Assert.True(response.Data.Attributes.Blocked);
        Assert.Equal("com.example.coffee", response.Data.Attributes.BundleId);
    }

    [Fact]
    public async Task ReadsEveryRouteWithItsQuery()
    {
        var query = new AppStoreConnectQuery().Limit(5);

        await AssertList("/v1/gameCenterDetails/1/gameCenterAppVersions", (client, token) => client.ListAppVersionsForGameCenterDetailAsync("1", query, token));
        await AssertList("/v1/gameCenterDetails/1/relationships/gameCenterAppVersions", (client, token) => client.ListAppVersionIdsForGameCenterDetailAsync("1", query, token));
        await AssertList("/v1/gameCenterDetails/1/blockedPlayers", (client, token) => client.ListBlockedPlayersForGameCenterDetailAsync("1", query, token));
        await AssertList("/v1/gameCenterDetails/1/relationships/blockedPlayers", (client, token) => client.ListBlockedPlayerIdsForGameCenterDetailAsync("1", query, token));
        await AssertList("/v1/gameCenterAppVersions/1/compatibilityVersions", (client, token) => client.ListCompatibilityVersionsForGameCenterAppVersionAsync("1", query, token));
        await AssertList("/v1/gameCenterAppVersions/1/relationships/compatibilityVersions", (client, token) => client.ListCompatibilityVersionIdsForGameCenterAppVersionAsync("1", query, token));
        await AssertList("/v1/gameCenterGroups", (client, token) => client.ListGameCenterGroupsAsync(query, token));
        await AssertList("/v1/gameCenterGroups/1/gameCenterDetails", (client, token) => client.ListDetailsForGameCenterGroupAsync("1", query, token));
        await AssertList("/v1/gameCenterGroups/1/relationships/gameCenterDetails", (client, token) => client.ListDetailIdsForGameCenterGroupAsync("1", query, token));

        await AssertRead("/v1/apps/1/gameCenterDetail?fields[gameCenterDetails]=arcadeEnabled", (client, token) => client.GetGameCenterDetailForAppAsync("1", new AppStoreConnectQuery().Fields("gameCenterDetails", "arcadeEnabled"), token));
        await AssertRead("/v1/apps/1/relationships/gameCenterDetail", (client, token) => client.GetGameCenterDetailIdForAppAsync("1", token));
        await AssertRead("/v1/gameCenterDetails/1?fields[gameCenterDetails]=arcadeEnabled", (client, token) => client.GetGameCenterDetailAsync("1", new AppStoreConnectQuery().Fields("gameCenterDetails", "arcadeEnabled"), token));
        await AssertRead("/v1/gameCenterDetails/1/gameCenterGroup?fields[gameCenterGroups]=referenceName", (client, token) => client.GetGroupForGameCenterDetailAsync("1", new AppStoreConnectQuery().Fields("gameCenterGroups", "referenceName"), token));
        await AssertRead("/v1/gameCenterDetails/1/relationships/gameCenterGroup", (client, token) => client.GetGroupIdForGameCenterDetailAsync("1", token));
        await AssertRead("/v1/gameCenterAppVersions/1?fields[gameCenterAppVersions]=enabled", (client, token) => client.GetGameCenterAppVersionAsync("1", new AppStoreConnectQuery().Fields("gameCenterAppVersions", "enabled"), token));
        await AssertRead("/v1/gameCenterAppVersions/1/appStoreVersion?fields[appStoreVersions]=platform", (client, token) => client.GetAppStoreVersionForGameCenterAppVersionAsync("1", new AppStoreConnectQuery().Fields("appStoreVersions", "platform"), token));
        await AssertRead("/v1/gameCenterAppVersions/1/relationships/appStoreVersion", (client, token) => client.GetAppStoreVersionIdForGameCenterAppVersionAsync("1", token));
        await AssertRead("/v1/appStoreVersions/1/gameCenterAppVersion?fields[gameCenterAppVersions]=enabled", (client, token) => client.GetGameCenterAppVersionForAppStoreVersionAsync("1", new AppStoreConnectQuery().Fields("gameCenterAppVersions", "enabled"), token));
        await AssertRead("/v1/appStoreVersions/1/relationships/gameCenterAppVersion", (client, token) => client.GetGameCenterAppVersionIdForAppStoreVersionAsync("1", token));
        await AssertRead("/v1/gameCenterGroups/1?fields[gameCenterGroups]=referenceName", (client, token) => client.GetGameCenterGroupAsync("1", new AppStoreConnectQuery().Fields("gameCenterGroups", "referenceName"), token));
    }

    [Fact]
    public async Task DeletesWithoutABody()
    {
        await AssertDelete("/v1/gameCenterGroups/1", (client, token) => client.DeleteGameCenterGroupAsync("1", token));
    }

    [Fact]
    public async Task ReadsUnknownEnumValues()
    {
        var (client, _) = GetClientWithBody(
            """
            {"data":{"type":"appStoreVersions","id":"1","attributes":{"platform":"SOMETHING_NEW",
            "appVersionState":"SOMETHING_NEW","reviewType":"SOMETHING_NEW","releaseType":"SOMETHING_NEW"}}}
            """);

        var response = await client.GetAppStoreVersionForGameCenterAppVersionAsync("1", cancellationToken: TestContext.Current.CancellationToken);

        var version = response.Data.Attributes!;
        Assert.Equal(Platform._Unmapped, version.Platform);
        Assert.Equal(AppVersionState._Unmapped, version.AppVersionState);
        Assert.Equal(AppStoreVersionReviewType._Unmapped, version.ReviewType);
        Assert.Equal(AppStoreVersionReleaseType._Unmapped, version.ReleaseType);
    }
}
