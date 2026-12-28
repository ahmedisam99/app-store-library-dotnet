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
/// The achievement and its localization follow Apple's examples for version 1, in the shape of version 2.
/// The submission is Apple's own example.
/// </summary>
public class GameCenterAchievementTests
{
    [Fact]
    public async Task CreatesAnAchievementWithItsFirstVersion()
    {
        var (client, handler) = GetClientWithBody(
            """
            {"data":{"type":"gameCenterAchievements","id":"achievement-1","attributes":{
            "referenceName":"Perfectly Steamed Milk Texture","vendorIdentifier":"PSMT_ACH","points":10,
            "showBeforeEarned":true,"repeatable":false,"archived":false,"activityProperties":{"drink":"cortado"}},
            "relationships":{"versions":{"data":[{"type":"gameCenterAchievementVersions","id":"version-1"}]}}}}
            """,
            HttpStatusCode.Created);

        var response = await client.CreateGameCenterAchievementAsync(
            new GameCenterAchievementV2CreateRequest
            {
                Data = new GameCenterAchievementV2CreateRequestData
                {
                    Attributes = new GameCenterAchievementV2CreateRequestDataAttributes
                    {
                        ReferenceName = "Perfectly Steamed Milk Texture",
                        VendorIdentifier = "PSMT_ACH",
                        Points = 10,
                        ShowBeforeEarned = true,
                        Repeatable = false,
                        ActivityProperties = new Dictionary<string, string> { ["drink"] = "cortado" }
                    },
                    Relationships = new GameCenterAchievementV2CreateRequestDataRelationships
                    {
                        GameCenterDetail = RelationshipDeclaration.To("gameCenterDetails", "detail-1"),
                        Versions = RelationshipDeclarationList.To("gameCenterAchievementVersions", "${version1}")
                    }
                },
                Included = [new GameCenterAchievementVersionV2InlineCreate { Id = "${version1}" }]
            },
            TestContext.Current.CancellationToken);

        AssertSentJson(
            handler,
            HttpMethod.Post,
            "/v2/gameCenterAchievements",
            """
            {"data":{"type":"gameCenterAchievements","attributes":{"referenceName":"Perfectly Steamed Milk Texture",
            "vendorIdentifier":"PSMT_ACH","points":10,"showBeforeEarned":true,"repeatable":false,
            "activityProperties":{"drink":"cortado"}},"relationships":{
            "gameCenterDetail":{"data":{"type":"gameCenterDetails","id":"detail-1"}},
            "versions":{"data":[{"type":"gameCenterAchievementVersions","id":"${version1}"}]}}},
            "included":[{"type":"gameCenterAchievementVersions","id":"${version1}"}]}
            """);

        var achievement = response.Data.Attributes!;
        Assert.Equal("Perfectly Steamed Milk Texture", achievement.ReferenceName);
        Assert.Equal("PSMT_ACH", achievement.VendorIdentifier);
        Assert.Equal(10, achievement.Points);
        Assert.True(achievement.ShowBeforeEarned);
        Assert.False(achievement.Repeatable);
        Assert.False(achievement.Archived);
        Assert.Equal("cortado", achievement.ActivityProperties!["drink"]);
        Assert.Equal("version-1", Assert.Single(response.Data.Relationships!["versions"].ToMany()).Id);
    }

    [Fact]
    public async Task UpdatesOnlyTheAttributesThatAreAssigned()
    {
        var (client, handler) = GetClientWithBody("""{"data":{"type":"gameCenterAchievements","id":"achievement-1"}}""");

        await client.UpdateGameCenterAchievementAsync(
            "achievement-1",
            new GameCenterAchievementV2UpdateRequest
            {
                Data = new GameCenterAchievementV2UpdateRequestData
                {
                    Id = "achievement-1",
                    Attributes = new GameCenterAchievementV2UpdateRequestDataAttributes
                    {
                        Archived = true,
                        ActivityProperties = null
                    }
                }
            },
            TestContext.Current.CancellationToken);

        AssertSentJson(
            handler,
            HttpMethod.Patch,
            "/v2/gameCenterAchievements/achievement-1",
            """
            {"data":{"type":"gameCenterAchievements","id":"achievement-1",
            "attributes":{"archived":true,"activityProperties":null}}}
            """);
    }

    [Fact]
    public async Task CreatesAVersion()
    {
        var (client, handler) = GetClientWithBody(
            """{"data":{"type":"gameCenterAchievementVersions","id":"version-2","attributes":{"version":2,"state":"PREPARE_FOR_SUBMISSION"}}}""",
            HttpStatusCode.Created);

        var response = await client.CreateGameCenterAchievementVersionAsync(
            new GameCenterAchievementVersionV2CreateRequest
            {
                Data = new GameCenterAchievementVersionV2CreateRequestData
                {
                    Relationships = new GameCenterAchievementVersionV2CreateRequestDataRelationships
                    {
                        Achievement = RelationshipDeclaration.To("gameCenterAchievements", "achievement-1")
                    }
                }
            },
            TestContext.Current.CancellationToken);

        AssertSentJson(
            handler,
            HttpMethod.Post,
            "/v2/gameCenterAchievementVersions",
            """{"data":{"type":"gameCenterAchievementVersions","relationships":{"achievement":{"data":{"type":"gameCenterAchievements","id":"achievement-1"}}}}}""");
        Assert.Equal("version-2", response.Data.Id);
        Assert.Equal(2, response.Data.Attributes!.Version);
        Assert.Equal(GameCenterVersionState.PrepareForSubmission, response.Data.Attributes.State);
    }

    [Fact]
    public async Task CreatesALocalization()
    {
        const string attributes =
            """
            {"locale":"en-US","name":"Perfectly steamed milk","beforeEarnedDescription":"Steam milk to the perfect texture.","afterEarnedDescription":"You did it! The milk had the perfect texture."}
            """;
        var (client, handler) = GetClientWithBody(
            """{"data":{"type":"gameCenterAchievementLocalizations","id":"localization-1","attributes":""" + attributes + "}}",
            HttpStatusCode.Created);

        var response = await client.CreateGameCenterAchievementLocalizationAsync(
            new GameCenterAchievementLocalizationV2CreateRequest
            {
                Data = new GameCenterAchievementLocalizationV2CreateRequestData
                {
                    Attributes = new GameCenterAchievementLocalizationV2CreateRequestDataAttributes
                    {
                        Locale = "en-US",
                        Name = "Perfectly steamed milk",
                        BeforeEarnedDescription = "Steam milk to the perfect texture.",
                        AfterEarnedDescription = "You did it! The milk had the perfect texture."
                    },
                    Relationships = new GameCenterAchievementLocalizationV2CreateRequestDataRelationships
                    {
                        Version = RelationshipDeclaration.To("gameCenterAchievementVersions", "version-2")
                    }
                }
            },
            TestContext.Current.CancellationToken);

        AssertSentJson(
            handler,
            HttpMethod.Post,
            "/v2/gameCenterAchievementLocalizations",
            """{"data":{"type":"gameCenterAchievementLocalizations","attributes":""" + attributes
                + ""","relationships":{"version":{"data":{"type":"gameCenterAchievementVersions","id":"version-2"}}}}}""");

        var localization = response.Data.Attributes!;
        Assert.Equal("en-US", localization.Locale);
        Assert.Equal("Perfectly steamed milk", localization.Name);
        Assert.Equal("Steam milk to the perfect texture.", localization.BeforeEarnedDescription);
        Assert.Equal("You did it! The milk had the perfect texture.", localization.AfterEarnedDescription);
    }

    [Fact]
    public async Task RenamesALocalization()
    {
        var (client, handler) = GetClientWithBody("""{"data":{"type":"gameCenterAchievementLocalizations","id":"localization-1"}}""");

        await client.UpdateGameCenterAchievementLocalizationAsync(
            "localization-1",
            new GameCenterAchievementLocalizationV2UpdateRequest
            {
                Data = new GameCenterAchievementLocalizationV2UpdateRequestData
                {
                    Id = "localization-1",
                    Attributes = new GameCenterAchievementLocalizationV2UpdateRequestDataAttributes { Name = "New name" }
                }
            },
            TestContext.Current.CancellationToken);

        AssertSentJson(
            handler,
            HttpMethod.Patch,
            "/v2/gameCenterAchievementLocalizations/localization-1",
            """{"data":{"type":"gameCenterAchievementLocalizations","id":"localization-1","attributes":{"name":"New name"}}}""");
    }

    [Fact]
    public async Task ReservesAndCommitsAnImage()
    {
        var handler = new TestHttpMessageHandler()
            .EnqueueJson(
                """
                {"data":{"type":"gameCenterAchievementImages","id":"image-1","attributes":{"fileSize":357407,"fileName":"achievement.png",
                "uploadOperations":[{"method":"PUT","url":"https://upload.example.com/part-1","length":357407,"offset":0,
                "requestHeaders":[{"name":"Content-Type","value":"image/png"}]}],
                "assetDeliveryState":{"state":"AWAITING_UPLOAD","errors":[],"warnings":null}}}}
                """,
                HttpStatusCode.Created)
            .EnqueueJson(
                """
                {"data":{"type":"gameCenterAchievementImages","id":"image-1","attributes":{
                "imageAsset":{"templateUrl":"https://example.com/{w}x{h}bb.{f}","width":512,"height":512},
                "assetDeliveryState":{"state":"COMPLETE"}}}}
                """);
        var client = CreateClient(handler);

        var reserved = await client.CreateGameCenterAchievementImageAsync(
            new GameCenterAchievementImageV2CreateRequest
            {
                Data = new GameCenterAchievementImageV2CreateRequestData
                {
                    Attributes = new GameCenterAchievementImageV2CreateRequestDataAttributes { FileSize = 357407, FileName = "achievement.png" },
                    Relationships = new GameCenterAchievementImageV2CreateRequestDataRelationships
                    {
                        Localization = RelationshipDeclaration.To("gameCenterAchievementLocalizations", "localization-1")
                    }
                }
            },
            TestContext.Current.CancellationToken);

        AssertSentJson(
            handler,
            HttpMethod.Post,
            "/v2/gameCenterAchievementImages",
            """
            {"data":{"type":"gameCenterAchievementImages","attributes":{"fileSize":357407,"fileName":"achievement.png"},
            "relationships":{"localization":{"data":{"type":"gameCenterAchievementLocalizations","id":"localization-1"}}}}}
            """);
        Assert.Equal(357407, reserved.Data.Attributes!.FileSize);
        Assert.Equal("achievement.png", reserved.Data.Attributes.FileName);
        Assert.Equal("https://upload.example.com/part-1", Assert.Single(reserved.Data.Attributes.UploadOperations!).Url);
        Assert.Equal(AppMediaAssetStateState.AwaitingUpload, reserved.Data.Attributes.AssetDeliveryState!.State);

        var committed = await client.UpdateGameCenterAchievementImageAsync(
            "image-1",
            new GameCenterAchievementImageV2UpdateRequest
            {
                Data = new GameCenterAchievementImageV2UpdateRequestData
                {
                    Id = "image-1",
                    Attributes = new GameCenterAchievementImageV2UpdateRequestDataAttributes { Uploaded = true }
                }
            },
            TestContext.Current.CancellationToken);

        AssertSentJson(
            handler,
            HttpMethod.Patch,
            "/v2/gameCenterAchievementImages/image-1",
            """{"data":{"type":"gameCenterAchievementImages","id":"image-1","attributes":{"uploaded":true}}}""");
        Assert.Equal(512, committed.Data.Attributes!.ImageAsset!.Width);
        Assert.Equal(AppMediaAssetStateState.Complete, committed.Data.Attributes.AssetDeliveryState!.State);
    }

    [Fact]
    public async Task ReplacesAchievementsAndTheirActivity()
    {
        await AssertLinkage(
            HttpMethod.Patch,
            "/v1/gameCenterDetails/1/relationships/gameCenterAchievementsV2",
            """{"data":[{"type":"gameCenterAchievements","id":"a"},{"type":"gameCenterAchievements","id":"b"}]}""",
            (client, token) => client.ReplaceAchievementsForGameCenterDetailAsync("1", ["a", "b"], token));
        await AssertLinkage(
            HttpMethod.Patch,
            "/v1/gameCenterGroups/1/relationships/gameCenterAchievementsV2",
            """{"data":[{"type":"gameCenterAchievements","id":"a"}]}""",
            (client, token) => client.ReplaceAchievementsForGameCenterGroupAsync("1", ["a"], token));
        await AssertLinkage(
            HttpMethod.Patch,
            "/v2/gameCenterAchievements/1/relationships/activity",
            """{"data":{"type":"gameCenterActivities","id":"activity-1"}}""",
            (client, token) => client.ReplaceActivityForGameCenterAchievementAsync("1", "activity-1", token));
    }

    [Fact]
    public async Task SubmitsAPlayersProgress()
    {
        var (client, handler) = GetClientWithJson("models.gameCenterPlayerAchievementSubmissionResponse.json", HttpStatusCode.Created);

        var response = await client.CreateGameCenterPlayerAchievementSubmissionAsync(
            new GameCenterPlayerAchievementSubmissionCreateRequest
            {
                Data = new GameCenterPlayerAchievementSubmissionCreateRequestData
                {
                    Attributes = new GameCenterPlayerAchievementSubmissionCreateRequestDataAttributes
                    {
                        PercentageAchieved = 30,
                        ScopedPlayerId = "A:_5f21e308073d18f9b3afdc37f646e851",
                        BundleId = "com.apple.sample.actionship",
                        VendorIdentifier = "com.apple.sample.actionship.perfectaim",
                        PreReleased = true
                    }
                }
            },
            TestContext.Current.CancellationToken);

        AssertSent(
            handler,
            HttpMethod.Post,
            "/v1/gameCenterPlayerAchievementSubmissions",
            "models.gameCenterPlayerAchievementSubmissionCreateRequest.json");
        Assert.Equal("d9f8b8dd-6050-45c6-a8e3-c6b97c186583", response.Data.Id);

        var submission = response.Data.Attributes!;
        Assert.Equal("com.apple.sample.actionship", submission.BundleId);
        Assert.Equal("com.apple.sample.actionship.perfectaim", submission.VendorIdentifier);
        Assert.Equal("A:_5f21e308073d18f9b3afdc37f646e851", submission.ScopedPlayerId);
        Assert.Equal(30, submission.PercentageAchieved);
        Assert.True(submission.PreReleased);
        Assert.Null(submission.ChallengeIds);
        Assert.Null(submission.SubmittedDate);
    }

    [Fact]
    public async Task ReadsEveryRouteWithItsQuery()
    {
        var query = new AppStoreConnectQuery().Limit(5);

        await AssertList("/v1/gameCenterDetails/1/gameCenterAchievementsV2", (client, token) => client.ListAchievementsForGameCenterDetailAsync("1", query, token));
        await AssertList("/v1/gameCenterDetails/1/relationships/gameCenterAchievementsV2", (client, token) => client.ListAchievementIdsForGameCenterDetailAsync("1", query, token));
        await AssertList("/v1/gameCenterGroups/1/gameCenterAchievementsV2", (client, token) => client.ListAchievementsForGameCenterGroupAsync("1", query, token));
        await AssertList("/v1/gameCenterGroups/1/relationships/gameCenterAchievementsV2", (client, token) => client.ListAchievementIdsForGameCenterGroupAsync("1", query, token));
        await AssertList("/v2/gameCenterAchievements/1/versions", (client, token) => client.ListVersionsForGameCenterAchievementAsync("1", query, token));
        await AssertList("/v2/gameCenterAchievements/1/relationships/versions", (client, token) => client.ListVersionIdsForGameCenterAchievementAsync("1", query, token));
        await AssertList("/v2/gameCenterAchievementVersions/1/localizations", (client, token) => client.ListLocalizationsForGameCenterAchievementVersionAsync("1", query, token));
        await AssertList("/v2/gameCenterAchievementVersions/1/relationships/localizations", (client, token) => client.ListLocalizationIdsForGameCenterAchievementVersionAsync("1", query, token));

        await AssertRead("/v2/gameCenterAchievements/1?fields[gameCenterAchievements]=referenceName", (client, token) => client.GetGameCenterAchievementAsync("1", new AppStoreConnectQuery().Fields("gameCenterAchievements", "referenceName"), token));
        await AssertRead("/v2/gameCenterAchievementVersions/1?fields[gameCenterAchievementVersions]=version", (client, token) => client.GetGameCenterAchievementVersionAsync("1", new AppStoreConnectQuery().Fields("gameCenterAchievementVersions", "version"), token));
        await AssertRead("/v2/gameCenterAchievementLocalizations/1?fields[gameCenterAchievementLocalizations]=locale", (client, token) => client.GetGameCenterAchievementLocalizationAsync("1", new AppStoreConnectQuery().Fields("gameCenterAchievementLocalizations", "locale"), token));
        await AssertRead("/v2/gameCenterAchievementLocalizations/1/image?fields[gameCenterAchievementImages]=fileSize", (client, token) => client.GetImageForGameCenterAchievementLocalizationAsync("1", new AppStoreConnectQuery().Fields("gameCenterAchievementImages", "fileSize"), token));
        await AssertRead("/v2/gameCenterAchievementLocalizations/1/relationships/image", (client, token) => client.GetImageIdForGameCenterAchievementLocalizationAsync("1", token));
        await AssertRead("/v2/gameCenterAchievementImages/1?fields[gameCenterAchievementImages]=fileSize", (client, token) => client.GetGameCenterAchievementImageAsync("1", new AppStoreConnectQuery().Fields("gameCenterAchievementImages", "fileSize"), token));
    }

    [Fact]
    public async Task DeletesWithoutABody()
    {
        await AssertDelete("/v2/gameCenterAchievements/1", (client, token) => client.DeleteGameCenterAchievementAsync("1", token));
        await AssertDelete("/v2/gameCenterAchievementLocalizations/1", (client, token) => client.DeleteGameCenterAchievementLocalizationAsync("1", token));
        await AssertDelete("/v2/gameCenterAchievementImages/1", (client, token) => client.DeleteGameCenterAchievementImageAsync("1", token));
    }

    [Fact]
    public async Task ReadsAnUnknownVersionState()
    {
        var (client, _) = GetClientWithBody(
            """{"data":{"type":"gameCenterAchievementVersions","id":"1","attributes":{"state":"SOMETHING_NEW"}}}""");

        var response = await client.GetGameCenterAchievementVersionAsync("1", cancellationToken: TestContext.Current.CancellationToken);

        Assert.Equal(GameCenterVersionState._Unmapped, response.Data.Attributes!.State);
    }
}
