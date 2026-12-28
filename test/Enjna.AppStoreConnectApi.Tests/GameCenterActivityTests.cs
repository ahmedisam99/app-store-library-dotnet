using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using Enjna.AppStoreConnectApi.Models;
using Enjna.AppStoreConnectApi.Models.Enums;
using Xunit;
using static Enjna.AppStoreConnectApi.Tests.TestUtilities;

namespace Enjna.AppStoreConnectApi.Tests;

/// <summary>
/// The activity follows the one in Apple's article on configuring Game Center activities.
/// </summary>
public class GameCenterActivityTests
{
    [Fact]
    public async Task CreatesAnActivityWithItsFirstVersion()
    {
        const string attributes =
            """
            {"referenceName":"Daily Latte","vendorIdentifier":"com.example.coffee.dailylatte","playStyle":"SYNCHRONOUS",
            "minimumPlayersCount":1,"maximumPlayersCount":8,"supportsPartyCode":true,"properties":{"drink":"latte"}}
            """;
        var (client, handler) = GetClientWithBody(
            """{"data":{"type":"gameCenterActivities","id":"activity-1","attributes":""" + attributes + "}}",
            HttpStatusCode.Created);

        var response = await client.CreateGameCenterActivityAsync(
            new GameCenterActivityCreateRequest
            {
                Data = new GameCenterActivityCreateRequestData
                {
                    Attributes = new GameCenterActivityCreateRequestDataAttributes
                    {
                        ReferenceName = "Daily Latte",
                        VendorIdentifier = "com.example.coffee.dailylatte",
                        PlayStyle = GameCenterActivityPlayStyle.Synchronous,
                        MinimumPlayersCount = 1,
                        MaximumPlayersCount = 8,
                        SupportsPartyCode = true,
                        Properties = new Dictionary<string, string> { ["drink"] = "latte" }
                    },
                    Relationships = new GameCenterActivityCreateRequestDataRelationships
                    {
                        GameCenterDetail = RelationshipDeclaration.To("gameCenterDetails", "detail-1"),
                        Versions = RelationshipDeclarationList.To("gameCenterActivityVersions", "${version1}")
                    }
                },
                Included =
                [
                    new GameCenterActivityVersionInlineCreate
                    {
                        Id = "${version1}",
                        Attributes = new GameCenterActivityVersionInlineCreateAttributes { FallbackUrl = "https://example.com/latte" }
                    }
                ]
            },
            TestContext.Current.CancellationToken);

        AssertSentJson(
            handler,
            HttpMethod.Post,
            "/v1/gameCenterActivities",
            """{"data":{"type":"gameCenterActivities","attributes":""" + attributes
                + """
                ,"relationships":{
                "gameCenterDetail":{"data":{"type":"gameCenterDetails","id":"detail-1"}},
                "versions":{"data":[{"type":"gameCenterActivityVersions","id":"${version1}"}]}}},
                "included":[{"type":"gameCenterActivityVersions","id":"${version1}",
                "attributes":{"fallbackUrl":"https://example.com/latte"}}]}
            """);

        var activity = response.Data.Attributes!;
        Assert.Equal("Daily Latte", activity.ReferenceName);
        Assert.Equal("com.example.coffee.dailylatte", activity.VendorIdentifier);
        Assert.Equal(GameCenterActivityPlayStyle.Synchronous, activity.PlayStyle);
        Assert.Equal(1, activity.MinimumPlayersCount);
        Assert.Equal(8, activity.MaximumPlayersCount);
        Assert.True(activity.SupportsPartyCode);
        Assert.Equal("latte", activity.Properties!["drink"]);
        Assert.Null(activity.Archived);
    }

    [Fact]
    public async Task UpdatesOnlyTheAttributesThatAreAssigned()
    {
        var (client, handler) = GetClientWithBody(
            """{"data":{"type":"gameCenterActivities","id":"activity-1","attributes":{"archived":true,"playStyle":"SOMETHING_NEW"}}}""");

        var response = await client.UpdateGameCenterActivityAsync(
            "activity-1",
            new GameCenterActivityUpdateRequest
            {
                Data = new GameCenterActivityUpdateRequestData
                {
                    Id = "activity-1",
                    Attributes = new GameCenterActivityUpdateRequestDataAttributes { Archived = true, MaximumPlayersCount = null }
                }
            },
            TestContext.Current.CancellationToken);

        AssertSentJson(
            handler,
            HttpMethod.Patch,
            "/v1/gameCenterActivities/activity-1",
            """{"data":{"type":"gameCenterActivities","id":"activity-1","attributes":{"archived":true,"maximumPlayersCount":null}}}""");
        Assert.True(response.Data.Attributes!.Archived);
        Assert.Equal(GameCenterActivityPlayStyle._Unmapped, response.Data.Attributes.PlayStyle);
    }

    [Fact]
    public async Task CreatesAVersion()
    {
        var (client, handler) = GetClientWithBody(
            """{"data":{"type":"gameCenterActivityVersions","id":"version-2","attributes":{"version":2,"state":"PREPARE_FOR_SUBMISSION","fallbackUrl":"https://example.com/latte"}}}""",
            HttpStatusCode.Created);

        var response = await client.CreateGameCenterActivityVersionAsync(
            new GameCenterActivityVersionCreateRequest
            {
                Data = new GameCenterActivityVersionCreateRequestData
                {
                    Attributes = new GameCenterActivityVersionCreateRequestDataAttributes { FallbackUrl = "https://example.com/latte" },
                    Relationships = new GameCenterActivityVersionCreateRequestDataRelationships
                    {
                        Activity = RelationshipDeclaration.To("gameCenterActivities", "activity-1")
                    }
                }
            },
            TestContext.Current.CancellationToken);

        AssertSentJson(
            handler,
            HttpMethod.Post,
            "/v1/gameCenterActivityVersions",
            """{"data":{"type":"gameCenterActivityVersions","attributes":{"fallbackUrl":"https://example.com/latte"},"relationships":{"activity":{"data":{"type":"gameCenterActivities","id":"activity-1"}}}}}""");
        Assert.Equal("version-2", response.Data.Id);
        Assert.Equal(2, response.Data.Attributes!.Version);
        Assert.Equal(GameCenterVersionState.PrepareForSubmission, response.Data.Attributes.State);
        Assert.Equal("https://example.com/latte", response.Data.Attributes.FallbackUrl);
    }

    [Fact]
    public async Task CreatesALocalization()
    {
        const string attributes =
            """
            {"locale":"en-US","name":"Daily Latte","description":"Pour today's latte."}
            """;
        var (client, handler) = GetClientWithBody(
            """{"data":{"type":"gameCenterActivityLocalizations","id":"localization-1","attributes":""" + attributes + "}}",
            HttpStatusCode.Created);

        var response = await client.CreateGameCenterActivityLocalizationAsync(
            new GameCenterActivityLocalizationCreateRequest
            {
                Data = new GameCenterActivityLocalizationCreateRequestData
                {
                    Attributes = new GameCenterActivityLocalizationCreateRequestDataAttributes
                    {
                        Locale = "en-US",
                        Name = "Daily Latte",
                        Description = "Pour today's latte."
                    },
                    Relationships = new GameCenterActivityLocalizationCreateRequestDataRelationships
                    {
                        Version = RelationshipDeclaration.To("gameCenterActivityVersions", "version-2")
                    }
                }
            },
            TestContext.Current.CancellationToken);

        AssertSentJson(
            handler,
            HttpMethod.Post,
            "/v1/gameCenterActivityLocalizations",
            """{"data":{"type":"gameCenterActivityLocalizations","attributes":""" + attributes
                + ""","relationships":{"version":{"data":{"type":"gameCenterActivityVersions","id":"version-2"}}}}}""");

        var localization = response.Data.Attributes!;
        Assert.Equal("en-US", localization.Locale);
        Assert.Equal("Daily Latte", localization.Name);
        Assert.Equal("Pour today's latte.", localization.Description);
    }

    [Fact]
    public async Task ClearsTheDescriptionOfALocalization()
    {
        var (client, handler) = GetClientWithBody("""{"data":{"type":"gameCenterActivityLocalizations","id":"localization-1"}}""");

        await client.UpdateGameCenterActivityLocalizationAsync(
            "localization-1",
            new GameCenterActivityLocalizationUpdateRequest
            {
                Data = new GameCenterActivityLocalizationUpdateRequestData
                {
                    Id = "localization-1",
                    Attributes = new GameCenterActivityLocalizationUpdateRequestDataAttributes { Name = "New name", Description = null }
                }
            },
            TestContext.Current.CancellationToken);

        AssertSentJson(
            handler,
            HttpMethod.Patch,
            "/v1/gameCenterActivityLocalizations/localization-1",
            """{"data":{"type":"gameCenterActivityLocalizations","id":"localization-1","attributes":{"name":"New name","description":null}}}""");
    }

    [Fact]
    public async Task ReservesAndCommitsAnImage()
    {
        var handler = new TestHttpMessageHandler()
            .EnqueueJson(
                """
                {"data":{"type":"gameCenterActivityImages","id":"image-1","attributes":{"fileSize":357407,"fileName":"activity.png",
                "uploadOperations":[{"method":"PUT","url":"https://upload.example.com/part-1","length":357407,"offset":0,
                "requestHeaders":[{"name":"Content-Type","value":"image/png"}]}],
                "assetDeliveryState":{"state":"AWAITING_UPLOAD","errors":[],"warnings":null}}}}
                """,
                HttpStatusCode.Created)
            .EnqueueJson(
                """
                {"data":{"type":"gameCenterActivityImages","id":"image-1","attributes":{
                "imageAsset":{"templateUrl":"https://example.com/{w}x{h}bb.{f}","width":512,"height":512},
                "assetDeliveryState":{"state":"COMPLETE"}}}}
                """);
        var client = CreateClient(handler);

        var reserved = await client.CreateGameCenterActivityImageAsync(
            new GameCenterActivityImageCreateRequest
            {
                Data = new GameCenterActivityImageCreateRequestData
                {
                    Attributes = new GameCenterActivityImageCreateRequestDataAttributes { FileSize = 357407, FileName = "activity.png" },
                    Relationships = new GameCenterActivityImageCreateRequestDataRelationships
                    {
                        Version = RelationshipDeclaration.To("gameCenterActivityVersions", "version-2")
                    }
                }
            },
            TestContext.Current.CancellationToken);

        AssertSentJson(
            handler,
            HttpMethod.Post,
            "/v1/gameCenterActivityImages",
            """
            {"data":{"type":"gameCenterActivityImages","attributes":{"fileSize":357407,"fileName":"activity.png"},
            "relationships":{"version":{"data":{"type":"gameCenterActivityVersions","id":"version-2"}}}}}
            """);
        Assert.Equal(357407, reserved.Data.Attributes!.FileSize);
        Assert.Equal("activity.png", reserved.Data.Attributes.FileName);
        Assert.Equal("https://upload.example.com/part-1", Assert.Single(reserved.Data.Attributes.UploadOperations!).Url);
        Assert.Equal(AppMediaAssetStateState.AwaitingUpload, reserved.Data.Attributes.AssetDeliveryState!.State);

        var committed = await client.UpdateGameCenterActivityImageAsync(
            "image-1",
            new GameCenterActivityImageUpdateRequest
            {
                Data = new GameCenterActivityImageUpdateRequestData
                {
                    Id = "image-1",
                    Attributes = new GameCenterActivityImageUpdateRequestDataAttributes { Uploaded = true }
                }
            },
            TestContext.Current.CancellationToken);

        AssertSentJson(
            handler,
            HttpMethod.Patch,
            "/v1/gameCenterActivityImages/image-1",
            """{"data":{"type":"gameCenterActivityImages","id":"image-1","attributes":{"uploaded":true}}}""");
        Assert.Equal(512, committed.Data.Attributes!.ImageAsset!.Width);
        Assert.Equal(AppMediaAssetStateState.Complete, committed.Data.Attributes.AssetDeliveryState!.State);
    }

    [Fact]
    public async Task ClearsTheFallbackUrlOfAVersion()
    {
        var (client, handler) = GetClientWithBody("""{"data":{"type":"gameCenterActivityVersions","id":"version-2"}}""");

        await client.UpdateGameCenterActivityVersionAsync(
            "version-2",
            new GameCenterActivityVersionUpdateRequest
            {
                Data = new GameCenterActivityVersionUpdateRequestData
                {
                    Id = "version-2",
                    Attributes = new GameCenterActivityVersionUpdateRequestDataAttributes { FallbackUrl = null }
                }
            },
            TestContext.Current.CancellationToken);

        AssertSentJson(
            handler,
            HttpMethod.Patch,
            "/v1/gameCenterActivityVersions/version-2",
            """{"data":{"type":"gameCenterActivityVersions","id":"version-2","attributes":{"fallbackUrl":null}}}""");
    }

    [Fact]
    public async Task LinksAchievementsAndLeaderboards()
    {
        await AssertLinkage(
            HttpMethod.Post,
            "/v1/gameCenterActivities/1/relationships/achievementsV2",
            """{"data":[{"type":"gameCenterAchievements","id":"a"},{"type":"gameCenterAchievements","id":"b"}]}""",
            (client, token) => client.AddAchievementsToGameCenterActivityAsync("1", ["a", "b"], token));
        await AssertLinkage(
            HttpMethod.Delete,
            "/v1/gameCenterActivities/1/relationships/achievementsV2",
            """{"data":[{"type":"gameCenterAchievements","id":"a"}]}""",
            (client, token) => client.RemoveAchievementsFromGameCenterActivityAsync("1", ["a"], token));
        await AssertLinkage(
            HttpMethod.Post,
            "/v1/gameCenterActivities/1/relationships/leaderboardsV2",
            """{"data":[{"type":"gameCenterLeaderboards","id":"a"},{"type":"gameCenterLeaderboards","id":"b"}]}""",
            (client, token) => client.AddLeaderboardsToGameCenterActivityAsync("1", ["a", "b"], token));
        await AssertLinkage(
            HttpMethod.Delete,
            "/v1/gameCenterActivities/1/relationships/leaderboardsV2",
            """{"data":[{"type":"gameCenterLeaderboards","id":"a"}]}""",
            (client, token) => client.RemoveLeaderboardsFromGameCenterActivityAsync("1", ["a"], token));
    }

    [Fact]
    public async Task ReadsEveryRouteWithItsQuery()
    {
        var query = new AppStoreConnectQuery().Limit(5);

        await AssertList("/v1/gameCenterDetails/1/gameCenterActivities", (client, token) => client.ListActivitiesForGameCenterDetailAsync("1", query, token));
        await AssertList("/v1/gameCenterDetails/1/relationships/gameCenterActivities", (client, token) => client.ListActivityIdsForGameCenterDetailAsync("1", query, token));
        await AssertList("/v1/gameCenterGroups/1/gameCenterActivities", (client, token) => client.ListActivitiesForGameCenterGroupAsync("1", query, token));
        await AssertList("/v1/gameCenterGroups/1/relationships/gameCenterActivities", (client, token) => client.ListActivityIdsForGameCenterGroupAsync("1", query, token));
        await AssertList("/v1/gameCenterActivities/1/versions", (client, token) => client.ListVersionsForGameCenterActivityAsync("1", query, token));
        await AssertList("/v1/gameCenterActivities/1/relationships/versions", (client, token) => client.ListVersionIdsForGameCenterActivityAsync("1", query, token));
        await AssertList("/v1/gameCenterActivityVersions/1/localizations", (client, token) => client.ListLocalizationsForGameCenterActivityVersionAsync("1", query, token));
        await AssertList("/v1/gameCenterActivityVersions/1/relationships/localizations", (client, token) => client.ListLocalizationIdsForGameCenterActivityVersionAsync("1", query, token));

        await AssertRead("/v1/gameCenterActivities/1?fields[gameCenterActivities]=referenceName", (client, token) => client.GetGameCenterActivityAsync("1", new AppStoreConnectQuery().Fields("gameCenterActivities", "referenceName"), token));
        await AssertRead("/v1/gameCenterActivityVersions/1?fields[gameCenterActivityVersions]=version", (client, token) => client.GetGameCenterActivityVersionAsync("1", new AppStoreConnectQuery().Fields("gameCenterActivityVersions", "version"), token));
        await AssertRead("/v1/gameCenterActivityVersions/1/defaultImage?fields[gameCenterActivityImages]=fileSize", (client, token) => client.GetDefaultImageForGameCenterActivityVersionAsync("1", new AppStoreConnectQuery().Fields("gameCenterActivityImages", "fileSize"), token));
        await AssertRead("/v1/gameCenterActivityVersions/1/relationships/defaultImage", (client, token) => client.GetDefaultImageIdForGameCenterActivityVersionAsync("1", token));
        await AssertRead("/v1/gameCenterActivityLocalizations/1?fields[gameCenterActivityLocalizations]=locale", (client, token) => client.GetGameCenterActivityLocalizationAsync("1", new AppStoreConnectQuery().Fields("gameCenterActivityLocalizations", "locale"), token));
        await AssertRead("/v1/gameCenterActivityLocalizations/1/image?fields[gameCenterActivityImages]=fileSize", (client, token) => client.GetImageForGameCenterActivityLocalizationAsync("1", new AppStoreConnectQuery().Fields("gameCenterActivityImages", "fileSize"), token));
        await AssertRead("/v1/gameCenterActivityLocalizations/1/relationships/image", (client, token) => client.GetImageIdForGameCenterActivityLocalizationAsync("1", token));
        await AssertRead("/v1/gameCenterActivityImages/1?fields[gameCenterActivityImages]=fileSize", (client, token) => client.GetGameCenterActivityImageAsync("1", new AppStoreConnectQuery().Fields("gameCenterActivityImages", "fileSize"), token));
    }

    [Fact]
    public async Task DeletesWithoutABody()
    {
        await AssertDelete("/v1/gameCenterActivities/1", (client, token) => client.DeleteGameCenterActivityAsync("1", token));
        await AssertDelete("/v1/gameCenterActivityLocalizations/1", (client, token) => client.DeleteGameCenterActivityLocalizationAsync("1", token));
        await AssertDelete("/v1/gameCenterActivityImages/1", (client, token) => client.DeleteGameCenterActivityImageAsync("1", token));
    }
}
