using System;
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
/// The leaderboard follows Apple's examples for version 1, in the shape of version 2. The submission is Apple's own example.
/// </summary>
public class GameCenterLeaderboardTests
{
    [Fact]
    public async Task CreatesARecurringLeaderboardWithItsFirstVersion()
    {
        const string attributes =
            """
            {"defaultFormatter":"INTEGER","referenceName":"Latte Art","vendorIdentifier":"LA_LB","submissionType":"BEST_SCORE",
            "scoreSortType":"DESC","scoreRangeStart":"1","scoreRangeEnd":"100","recurrenceStartDate":"2023-09-02T07:00:00+00:00",
            "recurrenceDuration":"PT168H","recurrenceRule":"FREQ=DAILY;INTERVAL=7","activityProperties":{"drink":"latte"},
            "visibility":"SHOW_FOR_ALL"}
            """;
        var (client, handler) = GetClientWithBody(
            """{"data":{"type":"gameCenterLeaderboards","id":"leaderboard-1","attributes":""" + attributes + "}}",
            HttpStatusCode.Created);

        var response = await client.CreateGameCenterLeaderboardAsync(
            new GameCenterLeaderboardV2CreateRequest
            {
                Data = new GameCenterLeaderboardV2CreateRequestData
                {
                    Attributes = new GameCenterLeaderboardV2CreateRequestDataAttributes
                    {
                        DefaultFormatter = GameCenterLeaderboardFormatter.Integer,
                        ReferenceName = "Latte Art",
                        VendorIdentifier = "LA_LB",
                        SubmissionType = GameCenterLeaderboardSubmissionType.BestScore,
                        ScoreSortType = GameCenterLeaderboardScoreSortType.Desc,
                        ScoreRangeStart = "1",
                        ScoreRangeEnd = "100",
                        RecurrenceStartDate = new DateTimeOffset(2023, 9, 2, 7, 0, 0, TimeSpan.Zero),
                        RecurrenceDuration = "PT168H",
                        RecurrenceRule = "FREQ=DAILY;INTERVAL=7",
                        ActivityProperties = new Dictionary<string, string> { ["drink"] = "latte" },
                        Visibility = GameCenterLeaderboardVisibility.ShowForAll
                    },
                    Relationships = new GameCenterLeaderboardV2CreateRequestDataRelationships
                    {
                        GameCenterGroup = RelationshipDeclaration.To("gameCenterGroups", "group-1"),
                        GameCenterLeaderboardSets = RelationshipDeclarationList.To("gameCenterLeaderboardSets", "set-1"),
                        Versions = RelationshipDeclarationList.To("gameCenterLeaderboardVersions", "${version1}")
                    }
                },
                Included = [new GameCenterLeaderboardVersionV2InlineCreate { Id = "${version1}" }]
            },
            TestContext.Current.CancellationToken);

        AssertSentJson(
            handler,
            HttpMethod.Post,
            "/v2/gameCenterLeaderboards",
            """{"data":{"type":"gameCenterLeaderboards","attributes":""" + attributes
                + """
                ,"relationships":{
                "gameCenterGroup":{"data":{"type":"gameCenterGroups","id":"group-1"}},
                "gameCenterLeaderboardSets":{"data":[{"type":"gameCenterLeaderboardSets","id":"set-1"}]},
                "versions":{"data":[{"type":"gameCenterLeaderboardVersions","id":"${version1}"}]}}},
                "included":[{"type":"gameCenterLeaderboardVersions","id":"${version1}"}]}
            """);

        var leaderboard = response.Data.Attributes!;
        Assert.Equal(GameCenterLeaderboardFormatter.Integer, leaderboard.DefaultFormatter);
        Assert.Equal("Latte Art", leaderboard.ReferenceName);
        Assert.Equal("LA_LB", leaderboard.VendorIdentifier);
        Assert.Equal(GameCenterLeaderboardSubmissionType.BestScore, leaderboard.SubmissionType);
        Assert.Equal(GameCenterLeaderboardScoreSortType.Desc, leaderboard.ScoreSortType);
        Assert.Equal("1", leaderboard.ScoreRangeStart);
        Assert.Equal("100", leaderboard.ScoreRangeEnd);
        Assert.Equal(new DateTimeOffset(2023, 9, 2, 7, 0, 0, TimeSpan.Zero), leaderboard.RecurrenceStartDate);
        Assert.Equal("PT168H", leaderboard.RecurrenceDuration);
        Assert.Equal("FREQ=DAILY;INTERVAL=7", leaderboard.RecurrenceRule);
        Assert.Equal("latte", leaderboard.ActivityProperties!["drink"]);
        Assert.Equal(GameCenterLeaderboardVisibility.ShowForAll, leaderboard.Visibility);
        Assert.Null(leaderboard.Archived);
    }

    [Fact]
    public async Task SendsNullForAClearedRecurrence()
    {
        var (client, handler) = GetClientWithBody(
            """{"data":{"type":"gameCenterLeaderboards","id":"leaderboard-1","attributes":{"archived":true,"defaultFormatter":null}}}""");

        var response = await client.UpdateGameCenterLeaderboardAsync(
            "leaderboard-1",
            new GameCenterLeaderboardV2UpdateRequest
            {
                Data = new GameCenterLeaderboardV2UpdateRequestData
                {
                    Id = "leaderboard-1",
                    Attributes = new GameCenterLeaderboardV2UpdateRequestDataAttributes
                    {
                        Archived = true,
                        RecurrenceStartDate = null,
                        RecurrenceDuration = null,
                        RecurrenceRule = null
                    }
                }
            },
            TestContext.Current.CancellationToken);

        AssertSentJson(
            handler,
            HttpMethod.Patch,
            "/v2/gameCenterLeaderboards/leaderboard-1",
            """
            {"data":{"type":"gameCenterLeaderboards","id":"leaderboard-1","attributes":{
            "archived":true,"recurrenceStartDate":null,"recurrenceDuration":null,"recurrenceRule":null}}}
            """);
        Assert.True(response.Data.Attributes!.Archived);
        Assert.Null(response.Data.Attributes.DefaultFormatter);
    }

    [Fact]
    public async Task CreatesAVersion()
    {
        var (client, handler) = GetClientWithBody(
            """{"data":{"type":"gameCenterLeaderboardVersions","id":"version-2","attributes":{"version":2,"state":"PREPARE_FOR_SUBMISSION"}}}""",
            HttpStatusCode.Created);

        var response = await client.CreateGameCenterLeaderboardVersionAsync(
            new GameCenterLeaderboardVersionV2CreateRequest
            {
                Data = new GameCenterLeaderboardVersionV2CreateRequestData
                {
                    Relationships = new GameCenterLeaderboardVersionV2CreateRequestDataRelationships
                    {
                        Leaderboard = RelationshipDeclaration.To("gameCenterLeaderboards", "leaderboard-1")
                    }
                }
            },
            TestContext.Current.CancellationToken);

        AssertSentJson(
            handler,
            HttpMethod.Post,
            "/v2/gameCenterLeaderboardVersions",
            """{"data":{"type":"gameCenterLeaderboardVersions","relationships":{"leaderboard":{"data":{"type":"gameCenterLeaderboards","id":"leaderboard-1"}}}}}""");
        Assert.Equal("version-2", response.Data.Id);
        Assert.Equal(2, response.Data.Attributes!.Version);
        Assert.Equal(GameCenterVersionState.PrepareForSubmission, response.Data.Attributes.State);
    }

    [Fact]
    public async Task CreatesALocalization()
    {
        const string attributes =
            """
            {"locale":"en-US","name":"Best Latte Art","formatterOverride":"DECIMAL_POINT_1_PLACE","formatterSuffix":"points","formatterSuffixSingular":"point","description":"The best latte art in town."}
            """;
        var (client, handler) = GetClientWithBody(
            """{"data":{"type":"gameCenterLeaderboardLocalizations","id":"localization-1","attributes":""" + attributes + "}}",
            HttpStatusCode.Created);

        var response = await client.CreateGameCenterLeaderboardLocalizationAsync(
            new GameCenterLeaderboardLocalizationV2CreateRequest
            {
                Data = new GameCenterLeaderboardLocalizationV2CreateRequestData
                {
                    Attributes = new GameCenterLeaderboardLocalizationV2CreateRequestDataAttributes
                    {
                        Locale = "en-US",
                        Name = "Best Latte Art",
                        FormatterOverride = GameCenterLeaderboardFormatter.DecimalPoint1Place,
                        FormatterSuffix = "points",
                        FormatterSuffixSingular = "point",
                        Description = "The best latte art in town."
                    },
                    Relationships = new GameCenterLeaderboardLocalizationV2CreateRequestDataRelationships
                    {
                        Version = RelationshipDeclaration.To("gameCenterLeaderboardVersions", "version-2")
                    }
                }
            },
            TestContext.Current.CancellationToken);

        AssertSentJson(
            handler,
            HttpMethod.Post,
            "/v2/gameCenterLeaderboardLocalizations",
            """{"data":{"type":"gameCenterLeaderboardLocalizations","attributes":""" + attributes
                + ""","relationships":{"version":{"data":{"type":"gameCenterLeaderboardVersions","id":"version-2"}}}}}""");

        var localization = response.Data.Attributes!;
        Assert.Equal("en-US", localization.Locale);
        Assert.Equal("Best Latte Art", localization.Name);
        Assert.Equal(GameCenterLeaderboardFormatter.DecimalPoint1Place, localization.FormatterOverride);
        Assert.Equal("points", localization.FormatterSuffix);
        Assert.Equal("point", localization.FormatterSuffixSingular);
        Assert.Equal("The best latte art in town.", localization.Description);
    }

    [Fact]
    public async Task ClearsTheDescriptionOfALocalization()
    {
        var (client, handler) = GetClientWithBody("""{"data":{"type":"gameCenterLeaderboardLocalizations","id":"localization-1"}}""");

        await client.UpdateGameCenterLeaderboardLocalizationAsync(
            "localization-1",
            new GameCenterLeaderboardLocalizationV2UpdateRequest
            {
                Data = new GameCenterLeaderboardLocalizationV2UpdateRequestData
                {
                    Id = "localization-1",
                    Attributes = new GameCenterLeaderboardLocalizationV2UpdateRequestDataAttributes { Name = "New name", Description = null }
                }
            },
            TestContext.Current.CancellationToken);

        AssertSentJson(
            handler,
            HttpMethod.Patch,
            "/v2/gameCenterLeaderboardLocalizations/localization-1",
            """{"data":{"type":"gameCenterLeaderboardLocalizations","id":"localization-1","attributes":{"name":"New name","description":null}}}""");
    }

    [Fact]
    public async Task ReservesAndCommitsAnImage()
    {
        var handler = new TestHttpMessageHandler()
            .EnqueueJson(
                """
                {"data":{"type":"gameCenterLeaderboardImages","id":"image-1","attributes":{"fileSize":357407,"fileName":"leaderboard.png",
                "uploadOperations":[{"method":"PUT","url":"https://upload.example.com/part-1","length":357407,"offset":0,
                "requestHeaders":[{"name":"Content-Type","value":"image/png"}]}],
                "assetDeliveryState":{"state":"AWAITING_UPLOAD","errors":[],"warnings":null}}}}
                """,
                HttpStatusCode.Created)
            .EnqueueJson(
                """
                {"data":{"type":"gameCenterLeaderboardImages","id":"image-1","attributes":{
                "imageAsset":{"templateUrl":"https://example.com/{w}x{h}bb.{f}","width":512,"height":512},
                "assetDeliveryState":{"state":"COMPLETE"}}}}
                """);
        var client = CreateClient(handler);

        var reserved = await client.CreateGameCenterLeaderboardImageAsync(
            new GameCenterLeaderboardImageV2CreateRequest
            {
                Data = new GameCenterLeaderboardImageV2CreateRequestData
                {
                    Attributes = new GameCenterLeaderboardImageV2CreateRequestDataAttributes { FileSize = 357407, FileName = "leaderboard.png" },
                    Relationships = new GameCenterLeaderboardImageV2CreateRequestDataRelationships
                    {
                        Localization = RelationshipDeclaration.To("gameCenterLeaderboardLocalizations", "localization-1")
                    }
                }
            },
            TestContext.Current.CancellationToken);

        AssertSentJson(
            handler,
            HttpMethod.Post,
            "/v2/gameCenterLeaderboardImages",
            """
            {"data":{"type":"gameCenterLeaderboardImages","attributes":{"fileSize":357407,"fileName":"leaderboard.png"},
            "relationships":{"localization":{"data":{"type":"gameCenterLeaderboardLocalizations","id":"localization-1"}}}}}
            """);
        Assert.Equal(357407, reserved.Data.Attributes!.FileSize);
        Assert.Equal("leaderboard.png", reserved.Data.Attributes.FileName);
        Assert.Equal("https://upload.example.com/part-1", Assert.Single(reserved.Data.Attributes.UploadOperations!).Url);
        Assert.Equal(AppMediaAssetStateState.AwaitingUpload, reserved.Data.Attributes.AssetDeliveryState!.State);

        var committed = await client.UpdateGameCenterLeaderboardImageAsync(
            "image-1",
            new GameCenterLeaderboardImageV2UpdateRequest
            {
                Data = new GameCenterLeaderboardImageV2UpdateRequestData
                {
                    Id = "image-1",
                    Attributes = new GameCenterLeaderboardImageV2UpdateRequestDataAttributes { Uploaded = true }
                }
            },
            TestContext.Current.CancellationToken);

        AssertSentJson(
            handler,
            HttpMethod.Patch,
            "/v2/gameCenterLeaderboardImages/image-1",
            """{"data":{"type":"gameCenterLeaderboardImages","id":"image-1","attributes":{"uploaded":true}}}""");
        Assert.Equal(512, committed.Data.Attributes!.ImageAsset!.Width);
        Assert.Equal(AppMediaAssetStateState.Complete, committed.Data.Attributes.AssetDeliveryState!.State);
    }

    [Fact]
    public async Task ReplacesLeaderboardsAndWhatTheyLinkTo()
    {
        await AssertLinkage(
            HttpMethod.Patch,
            "/v1/gameCenterDetails/1/relationships/gameCenterLeaderboardsV2",
            """{"data":[{"type":"gameCenterLeaderboards","id":"a"},{"type":"gameCenterLeaderboards","id":"b"}]}""",
            (client, token) => client.ReplaceLeaderboardsForGameCenterDetailAsync("1", ["a", "b"], token));
        await AssertLinkage(
            HttpMethod.Patch,
            "/v1/gameCenterGroups/1/relationships/gameCenterLeaderboardsV2",
            """{"data":[{"type":"gameCenterLeaderboards","id":"a"}]}""",
            (client, token) => client.ReplaceLeaderboardsForGameCenterGroupAsync("1", ["a"], token));
        await AssertLinkage(
            HttpMethod.Patch,
            "/v2/gameCenterLeaderboards/1/relationships/activity",
            """{"data":{"type":"gameCenterActivities","id":"activity-1"}}""",
            (client, token) => client.ReplaceActivityForGameCenterLeaderboardAsync("1", "activity-1", token));
        await AssertLinkage(
            HttpMethod.Patch,
            "/v2/gameCenterLeaderboards/1/relationships/challenge",
            """{"data":{"type":"gameCenterChallenges","id":"challenge-1"}}""",
            (client, token) => client.ReplaceChallengeForGameCenterLeaderboardAsync("1", "challenge-1", token));
    }

    [Fact]
    public async Task SubmitsAPlayersScore()
    {
        var (client, handler) = GetClientWithJson("models.gameCenterLeaderboardEntrySubmissionResponse.json", HttpStatusCode.Created);

        var response = await client.CreateGameCenterLeaderboardEntrySubmissionAsync(
            new GameCenterLeaderboardEntrySubmissionCreateRequest
            {
                Data = new GameCenterLeaderboardEntrySubmissionCreateRequestData
                {
                    Attributes = new GameCenterLeaderboardEntrySubmissionCreateRequestDataAttributes
                    {
                        Score = "123",
                        ScopedPlayerId = "A:_5f21e308073d18f9b3afdc37f646e851",
                        BundleId = "com.apple.sample.actionship",
                        VendorIdentifier = "com.apple.sample.actionship.shipssank",
                        PreReleased = false
                    }
                }
            },
            TestContext.Current.CancellationToken);

        AssertSent(
            handler,
            HttpMethod.Post,
            "/v1/gameCenterLeaderboardEntrySubmissions",
            "models.gameCenterLeaderboardEntrySubmissionCreateRequest.json");
        Assert.Equal("3ef21559-006c-4308-831f-cd6cdd714863", response.Data.Id);

        var submission = response.Data.Attributes!;
        Assert.Equal("com.apple.sample.actionship", submission.BundleId);
        Assert.Equal("com.apple.sample.actionship.shipssank", submission.VendorIdentifier);
        Assert.Equal("A:_5f21e308073d18f9b3afdc37f646e851", submission.ScopedPlayerId);
        Assert.Equal("123", submission.Score);
        Assert.False(submission.PreReleased);
        Assert.Null(submission.Context);
        Assert.Null(submission.ChallengeIds);
        Assert.Null(submission.SubmittedDate);
    }

    [Fact]
    public async Task ReviewsAndBlocksAScore()
    {
        const string score =
            """
            {"type":"gameCenterScoreModerations","id":"score-1","attributes":{"rank":"1","score":"9223372036854775807",
            "submittedDate":"2026-11-02T08:30:00Z","blocked":false,"preReleased":false,"context":"42",
            "challengeIds":["com.example.coffee.challenge"]},
            "relationships":{"player":{"data":{"type":"gameCenterDetailPlayers","id":"A:_5f21e308073d18f9b3afdc37f646e851"}}}}
            """;
        var handler = new TestHttpMessageHandler()
            .EnqueueJson("""{"data":[""" + score + """],"links":{"self":"https://api.appstoreconnect.apple.com/v1/self"}}""")
            .EnqueueJson("""{"data":{"type":"gameCenterScoreModerations","id":"score-1","attributes":{"blocked":true}}}""");
        var client = CreateClient(handler);

        var scores = await client.ListScoreModerationsForGameCenterLeaderboardAsync(
            "leaderboard-1",
            new AppStoreConnectQuery().Exists("blocked", "false").Include("player"),
            TestContext.Current.CancellationToken);

        Assert.Equal(
            BaseUrl + "/v2/gameCenterLeaderboards/leaderboard-1/gameCenterScoreModerations?exists[blocked]=false&include=player",
            handler.CapturedRequest!.RequestUri!.ToString());

        var submitted = Assert.Single(scores.Data);
        Assert.Equal("1", submitted.Attributes!.Rank);
        Assert.Equal("9223372036854775807", submitted.Attributes.Score);
        Assert.Equal(new DateTimeOffset(2026, 11, 2, 8, 30, 0, TimeSpan.Zero), submitted.Attributes.SubmittedDate);
        Assert.False(submitted.Attributes.Blocked);
        Assert.False(submitted.Attributes.PreReleased);
        Assert.Equal("42", submitted.Attributes.Context);
        Assert.Equal(["com.example.coffee.challenge"], submitted.Attributes.ChallengeIds!);
        Assert.Equal("A:_5f21e308073d18f9b3afdc37f646e851", submitted.Relationships!["player"].ToOne()!.Id);

        var blocked = await client.UpdateGameCenterScoreModerationAsync(
            submitted.Id,
            new GameCenterScoreModerationUpdateRequest
            {
                Data = new GameCenterScoreModerationUpdateRequestData
                {
                    Id = submitted.Id,
                    Attributes = new GameCenterScoreModerationUpdateRequestDataAttributes { Blocked = true }
                }
            },
            TestContext.Current.CancellationToken);

        AssertSentJson(
            handler,
            HttpMethod.Patch,
            "/v1/gameCenterScoreModerations/score-1",
            """{"data":{"type":"gameCenterScoreModerations","id":"score-1","attributes":{"blocked":true}}}""");
        Assert.True(blocked.Data.Attributes!.Blocked);
    }

    [Fact]
    public async Task ReadsEveryRouteWithItsQuery()
    {
        var query = new AppStoreConnectQuery().Limit(5);

        await AssertList("/v1/gameCenterDetails/1/gameCenterLeaderboardsV2", (client, token) => client.ListLeaderboardsForGameCenterDetailAsync("1", query, token));
        await AssertList("/v1/gameCenterDetails/1/relationships/gameCenterLeaderboardsV2", (client, token) => client.ListLeaderboardIdsForGameCenterDetailAsync("1", query, token));
        await AssertList("/v1/gameCenterGroups/1/gameCenterLeaderboardsV2", (client, token) => client.ListLeaderboardsForGameCenterGroupAsync("1", query, token));
        await AssertList("/v1/gameCenterGroups/1/relationships/gameCenterLeaderboardsV2", (client, token) => client.ListLeaderboardIdsForGameCenterGroupAsync("1", query, token));
        await AssertList("/v2/gameCenterLeaderboards/1/versions", (client, token) => client.ListVersionsForGameCenterLeaderboardAsync("1", query, token));
        await AssertList("/v2/gameCenterLeaderboards/1/relationships/versions", (client, token) => client.ListVersionIdsForGameCenterLeaderboardAsync("1", query, token));
        await AssertList("/v2/gameCenterLeaderboardVersions/1/localizations", (client, token) => client.ListLocalizationsForGameCenterLeaderboardVersionAsync("1", query, token));
        await AssertList("/v2/gameCenterLeaderboardVersions/1/relationships/localizations", (client, token) => client.ListLocalizationIdsForGameCenterLeaderboardVersionAsync("1", query, token));
        await AssertList("/v2/gameCenterLeaderboards/1/relationships/gameCenterScoreModerations", (client, token) => client.ListScoreModerationIdsForGameCenterLeaderboardAsync("1", query, token));

        await AssertRead("/v2/gameCenterLeaderboards/1?fields[gameCenterLeaderboards]=defaultFormatter", (client, token) => client.GetGameCenterLeaderboardAsync("1", new AppStoreConnectQuery().Fields("gameCenterLeaderboards", "defaultFormatter"), token));
        await AssertRead("/v2/gameCenterLeaderboardVersions/1?fields[gameCenterLeaderboardVersions]=version", (client, token) => client.GetGameCenterLeaderboardVersionAsync("1", new AppStoreConnectQuery().Fields("gameCenterLeaderboardVersions", "version"), token));
        await AssertRead("/v2/gameCenterLeaderboardLocalizations/1?fields[gameCenterLeaderboardLocalizations]=locale", (client, token) => client.GetGameCenterLeaderboardLocalizationAsync("1", new AppStoreConnectQuery().Fields("gameCenterLeaderboardLocalizations", "locale"), token));
        await AssertRead("/v2/gameCenterLeaderboardLocalizations/1/image?fields[gameCenterLeaderboardImages]=fileSize", (client, token) => client.GetImageForGameCenterLeaderboardLocalizationAsync("1", new AppStoreConnectQuery().Fields("gameCenterLeaderboardImages", "fileSize"), token));
        await AssertRead("/v2/gameCenterLeaderboardLocalizations/1/relationships/image", (client, token) => client.GetImageIdForGameCenterLeaderboardLocalizationAsync("1", token));
        await AssertRead("/v2/gameCenterLeaderboardImages/1?fields[gameCenterLeaderboardImages]=fileSize", (client, token) => client.GetGameCenterLeaderboardImageAsync("1", new AppStoreConnectQuery().Fields("gameCenterLeaderboardImages", "fileSize"), token));
    }

    [Fact]
    public async Task DeletesWithoutABody()
    {
        await AssertDelete("/v2/gameCenterLeaderboards/1", (client, token) => client.DeleteGameCenterLeaderboardAsync("1", token));
        await AssertDelete("/v2/gameCenterLeaderboardLocalizations/1", (client, token) => client.DeleteGameCenterLeaderboardLocalizationAsync("1", token));
        await AssertDelete("/v2/gameCenterLeaderboardImages/1", (client, token) => client.DeleteGameCenterLeaderboardImageAsync("1", token));
    }

    [Fact]
    public async Task ReadsUnknownEnumValues()
    {
        var (client, _) = GetClientWithBody(
            """
            {"data":{"type":"gameCenterLeaderboards","id":"1","attributes":{"defaultFormatter":"SOMETHING_NEW",
            "submissionType":"SOMETHING_NEW","scoreSortType":"SOMETHING_NEW","visibility":"SOMETHING_NEW"}}}
            """);

        var response = await client.GetGameCenterLeaderboardAsync("1", cancellationToken: TestContext.Current.CancellationToken);

        var leaderboard = response.Data.Attributes!;
        Assert.Equal(GameCenterLeaderboardFormatter._Unmapped, leaderboard.DefaultFormatter);
        Assert.Equal(GameCenterLeaderboardSubmissionType._Unmapped, leaderboard.SubmissionType);
        Assert.Equal(GameCenterLeaderboardScoreSortType._Unmapped, leaderboard.ScoreSortType);
        Assert.Equal(GameCenterLeaderboardVisibility._Unmapped, leaderboard.Visibility);
    }
}
