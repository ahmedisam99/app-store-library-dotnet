using System;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using Enjna.AppStoreConnectApi.Models;
using Enjna.AppStoreConnectApi.Models.Enums;
using Xunit;
using static Enjna.AppStoreConnectApi.Tests.TestUtilities;

namespace Enjna.AppStoreConnectApi.Tests;

public class GameCenterLeaderboardSetTests
{
    [Fact]
    public async Task CreatesALeaderboardSetWithItsFirstVersion()
    {
        var (client, handler) = GetClientWithBody(
            """
            {"data":{"type":"gameCenterLeaderboardSets","id":"set-1","attributes":{
            "referenceName":"Latte Art by Level","vendorIdentifier":"LA_LEVELS"}}}
            """,
            HttpStatusCode.Created);

        var response = await client.CreateGameCenterLeaderboardSetAsync(
            new GameCenterLeaderboardSetV2CreateRequest
            {
                Data = new GameCenterLeaderboardSetV2CreateRequestData
                {
                    Attributes = new GameCenterLeaderboardSetV2CreateRequestDataAttributes
                    {
                        ReferenceName = "Latte Art by Level",
                        VendorIdentifier = "LA_LEVELS"
                    },
                    Relationships = new GameCenterLeaderboardSetV2CreateRequestDataRelationships
                    {
                        GameCenterLeaderboards = RelationshipDeclarationList.To("gameCenterLeaderboards", "leaderboard-1"),
                        Versions = RelationshipDeclarationList.To("gameCenterLeaderboardSetVersions", "${version1}")
                    }
                },
                Included = [new GameCenterLeaderboardSetVersionV2InlineCreate { Id = "${version1}" }]
            },
            TestContext.Current.CancellationToken);

        AssertSentJson(
            handler,
            HttpMethod.Post,
            "/v2/gameCenterLeaderboardSets",
            """
            {"data":{"type":"gameCenterLeaderboardSets","attributes":{"referenceName":"Latte Art by Level",
            "vendorIdentifier":"LA_LEVELS"},"relationships":{
            "gameCenterLeaderboards":{"data":[{"type":"gameCenterLeaderboards","id":"leaderboard-1"}]},
            "versions":{"data":[{"type":"gameCenterLeaderboardSetVersions","id":"${version1}"}]}}},
            "included":[{"type":"gameCenterLeaderboardSetVersions","id":"${version1}"}]}
            """);
        Assert.Equal("Latte Art by Level", response.Data.Attributes!.ReferenceName);
        Assert.Equal("LA_LEVELS", response.Data.Attributes.VendorIdentifier);
    }

    [Fact]
    public async Task RenamesALeaderboardSet()
    {
        var (client, handler) = GetClientWithBody("""{"data":{"type":"gameCenterLeaderboardSets","id":"set-1"}}""");

        await client.UpdateGameCenterLeaderboardSetAsync(
            "set-1",
            new GameCenterLeaderboardSetV2UpdateRequest
            {
                Data = new GameCenterLeaderboardSetV2UpdateRequestData
                {
                    Id = "set-1",
                    Attributes = new GameCenterLeaderboardSetV2UpdateRequestDataAttributes { ReferenceName = "Latte Art" }
                }
            },
            TestContext.Current.CancellationToken);

        AssertSentJson(
            handler,
            HttpMethod.Patch,
            "/v2/gameCenterLeaderboardSets/set-1",
            """{"data":{"type":"gameCenterLeaderboardSets","id":"set-1","attributes":{"referenceName":"Latte Art"}}}""");
    }

    [Fact]
    public async Task CreatesAVersion()
    {
        var (client, handler) = GetClientWithBody(
            """{"data":{"type":"gameCenterLeaderboardSetVersions","id":"version-2","attributes":{"version":2,"state":"PREPARE_FOR_SUBMISSION"}}}""",
            HttpStatusCode.Created);

        var response = await client.CreateGameCenterLeaderboardSetVersionAsync(
            new GameCenterLeaderboardSetVersionV2CreateRequest
            {
                Data = new GameCenterLeaderboardSetVersionV2CreateRequestData
                {
                    Relationships = new GameCenterLeaderboardSetVersionV2CreateRequestDataRelationships
                    {
                        LeaderboardSet = RelationshipDeclaration.To("gameCenterLeaderboardSets", "set-1")
                    }
                }
            },
            TestContext.Current.CancellationToken);

        AssertSentJson(
            handler,
            HttpMethod.Post,
            "/v2/gameCenterLeaderboardSetVersions",
            """{"data":{"type":"gameCenterLeaderboardSetVersions","relationships":{"leaderboardSet":{"data":{"type":"gameCenterLeaderboardSets","id":"set-1"}}}}}""");
        Assert.Equal("version-2", response.Data.Id);
        Assert.Equal(2, response.Data.Attributes!.Version);
        Assert.Equal(GameCenterVersionState.PrepareForSubmission, response.Data.Attributes.State);
    }

    [Fact]
    public async Task CreatesALocalization()
    {
        const string attributes =
            """
            {"locale":"en-US","name":"Best Latte Art by Level"}
            """;
        var (client, handler) = GetClientWithBody(
            """{"data":{"type":"gameCenterLeaderboardSetLocalizations","id":"localization-1","attributes":""" + attributes + "}}",
            HttpStatusCode.Created);

        var response = await client.CreateGameCenterLeaderboardSetLocalizationAsync(
            new GameCenterLeaderboardSetLocalizationV2CreateRequest
            {
                Data = new GameCenterLeaderboardSetLocalizationV2CreateRequestData
                {
                    Attributes = new GameCenterLeaderboardSetLocalizationV2CreateRequestDataAttributes
                    {
                        Locale = "en-US",
                        Name = "Best Latte Art by Level"
                    },
                    Relationships = new GameCenterLeaderboardSetLocalizationV2CreateRequestDataRelationships
                    {
                        Version = RelationshipDeclaration.To("gameCenterLeaderboardSetVersions", "version-2")
                    }
                }
            },
            TestContext.Current.CancellationToken);

        AssertSentJson(
            handler,
            HttpMethod.Post,
            "/v2/gameCenterLeaderboardSetLocalizations",
            """{"data":{"type":"gameCenterLeaderboardSetLocalizations","attributes":""" + attributes
                + ""","relationships":{"version":{"data":{"type":"gameCenterLeaderboardSetVersions","id":"version-2"}}}}}""");

        var localization = response.Data.Attributes!;
        Assert.Equal("en-US", localization.Locale);
        Assert.Equal("Best Latte Art by Level", localization.Name);
    }

    [Fact]
    public async Task RenamesALocalization()
    {
        var (client, handler) = GetClientWithBody("""{"data":{"type":"gameCenterLeaderboardSetLocalizations","id":"localization-1"}}""");

        await client.UpdateGameCenterLeaderboardSetLocalizationAsync(
            "localization-1",
            new GameCenterLeaderboardSetLocalizationV2UpdateRequest
            {
                Data = new GameCenterLeaderboardSetLocalizationV2UpdateRequestData
                {
                    Id = "localization-1",
                    Attributes = new GameCenterLeaderboardSetLocalizationV2UpdateRequestDataAttributes { Name = "New name" }
                }
            },
            TestContext.Current.CancellationToken);

        AssertSentJson(
            handler,
            HttpMethod.Patch,
            "/v2/gameCenterLeaderboardSetLocalizations/localization-1",
            """{"data":{"type":"gameCenterLeaderboardSetLocalizations","id":"localization-1","attributes":{"name":"New name"}}}""");
    }

    [Fact]
    public async Task ReservesAndCommitsAnImage()
    {
        var handler = new TestHttpMessageHandler()
            .EnqueueJson(
                """
                {"data":{"type":"gameCenterLeaderboardSetImages","id":"image-1","attributes":{"fileSize":357407,"fileName":"set.png",
                "uploadOperations":[{"method":"PUT","url":"https://upload.example.com/part-1","length":357407,"offset":0,
                "requestHeaders":[{"name":"Content-Type","value":"image/png"}]}],
                "assetDeliveryState":{"state":"AWAITING_UPLOAD","errors":[],"warnings":null}}}}
                """,
                HttpStatusCode.Created)
            .EnqueueJson(
                """
                {"data":{"type":"gameCenterLeaderboardSetImages","id":"image-1","attributes":{
                "imageAsset":{"templateUrl":"https://example.com/{w}x{h}bb.{f}","width":512,"height":512},
                "assetDeliveryState":{"state":"COMPLETE"}}}}
                """);
        var client = CreateClient(handler);

        var reserved = await client.CreateGameCenterLeaderboardSetImageAsync(
            new GameCenterLeaderboardSetImageV2CreateRequest
            {
                Data = new GameCenterLeaderboardSetImageV2CreateRequestData
                {
                    Attributes = new GameCenterLeaderboardSetImageV2CreateRequestDataAttributes { FileSize = 357407, FileName = "set.png" },
                    Relationships = new GameCenterLeaderboardSetImageV2CreateRequestDataRelationships
                    {
                        Localization = RelationshipDeclaration.To("gameCenterLeaderboardSetLocalizations", "localization-1")
                    }
                }
            },
            TestContext.Current.CancellationToken);

        AssertSentJson(
            handler,
            HttpMethod.Post,
            "/v2/gameCenterLeaderboardSetImages",
            """
            {"data":{"type":"gameCenterLeaderboardSetImages","attributes":{"fileSize":357407,"fileName":"set.png"},
            "relationships":{"localization":{"data":{"type":"gameCenterLeaderboardSetLocalizations","id":"localization-1"}}}}}
            """);
        Assert.Equal(357407, reserved.Data.Attributes!.FileSize);
        Assert.Equal("set.png", reserved.Data.Attributes.FileName);
        Assert.Equal("https://upload.example.com/part-1", Assert.Single(reserved.Data.Attributes.UploadOperations!).Url);
        Assert.Equal(AppMediaAssetStateState.AwaitingUpload, reserved.Data.Attributes.AssetDeliveryState!.State);

        var committed = await client.UpdateGameCenterLeaderboardSetImageAsync(
            "image-1",
            new GameCenterLeaderboardSetImageV2UpdateRequest
            {
                Data = new GameCenterLeaderboardSetImageV2UpdateRequestData
                {
                    Id = "image-1",
                    Attributes = new GameCenterLeaderboardSetImageV2UpdateRequestDataAttributes { Uploaded = true }
                }
            },
            TestContext.Current.CancellationToken);

        AssertSentJson(
            handler,
            HttpMethod.Patch,
            "/v2/gameCenterLeaderboardSetImages/image-1",
            """{"data":{"type":"gameCenterLeaderboardSetImages","id":"image-1","attributes":{"uploaded":true}}}""");
        Assert.Equal(512, committed.Data.Attributes!.ImageAsset!.Width);
        Assert.Equal(AppMediaAssetStateState.Complete, committed.Data.Attributes.AssetDeliveryState!.State);
    }

    [Fact]
    public async Task ChangesTheLeaderboardsInASet()
    {
        await AssertLinkage(
            HttpMethod.Post,
            "/v2/gameCenterLeaderboardSets/1/relationships/gameCenterLeaderboards",
            """{"data":[{"type":"gameCenterLeaderboards","id":"a"},{"type":"gameCenterLeaderboards","id":"b"}]}""",
            (client, token) => client.AddLeaderboardsToGameCenterLeaderboardSetAsync("1", ["a", "b"], token));
        await AssertLinkage(
            HttpMethod.Patch,
            "/v2/gameCenterLeaderboardSets/1/relationships/gameCenterLeaderboards",
            """{"data":[{"type":"gameCenterLeaderboards","id":"b"},{"type":"gameCenterLeaderboards","id":"a"}]}""",
            (client, token) => client.ReplaceLeaderboardsForGameCenterLeaderboardSetAsync("1", ["b", "a"], token));
        await AssertLinkage(
            HttpMethod.Delete,
            "/v2/gameCenterLeaderboardSets/1/relationships/gameCenterLeaderboards",
            """{"data":[{"type":"gameCenterLeaderboards","id":"a"}]}""",
            (client, token) => client.RemoveLeaderboardsFromGameCenterLeaderboardSetAsync("1", ["a"], token));
    }

    [Fact]
    public async Task ReplacesTheLeaderboardSetsOfAGameAndAGroup()
    {
        await AssertLinkage(
            HttpMethod.Patch,
            "/v1/gameCenterDetails/1/relationships/gameCenterLeaderboardSetsV2",
            """{"data":[{"type":"gameCenterLeaderboardSets","id":"a"},{"type":"gameCenterLeaderboardSets","id":"b"}]}""",
            (client, token) => client.ReplaceLeaderboardSetsForGameCenterDetailAsync("1", ["a", "b"], token));
        await AssertLinkage(
            HttpMethod.Patch,
            "/v1/gameCenterGroups/1/relationships/gameCenterLeaderboardSetsV2",
            """{"data":[{"type":"gameCenterLeaderboardSets","id":"a"}]}""",
            (client, token) => client.ReplaceLeaderboardSetsForGameCenterGroupAsync("1", ["a"], token));
    }

    [Fact]
    public async Task ListsTheNamesOfALeaderboardInASet()
    {
        var (client, handler) = GetClientWithBody(
            """
            {"data":[{"type":"gameCenterLeaderboardSetMemberLocalizations","id":"name-1",
            "attributes":{"name":"Level 1","locale":"en-US"}}],"links":{"self":"https://api.appstoreconnect.apple.com/v1/self"}}
            """);

        var response = await client.ListGameCenterLeaderboardSetMemberLocalizationsAsync(
            "set-1",
            "leaderboard-1",
            new AppStoreConnectQuery().Limit(5),
            TestContext.Current.CancellationToken);

        Assert.Equal(HttpMethod.Get, handler.CapturedRequest!.Method);
        Assert.Equal(
            BaseUrl + "/v1/gameCenterLeaderboardSetMemberLocalizations"
                + "?limit=5&filter[gameCenterLeaderboardSet]=set-1&filter[gameCenterLeaderboard]=leaderboard-1",
            handler.CapturedRequest.RequestUri!.ToString());

        var name = Assert.Single(response.Data).Attributes!;
        Assert.Equal("Level 1", name.Name);
        Assert.Equal("en-US", name.Locale);
    }

    [Theory]
    [InlineData("gameCenterLeaderboardSet")]
    [InlineData("gameCenterLeaderboard")]
    public async Task RefusesAQueryThatContradictsARequiredFilter(string filter)
    {
        var client = CreateClient(new TestHttpMessageHandler());

        await Assert.ThrowsAsync<ArgumentException>(() => client.ListGameCenterLeaderboardSetMemberLocalizationsAsync(
            "set-1",
            "leaderboard-1",
            new AppStoreConnectQuery().Filter(filter, "another"),
            TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task ReadsEveryRouteWithItsQuery()
    {
        var query = new AppStoreConnectQuery().Limit(5);

        await AssertList("/v1/gameCenterDetails/1/gameCenterLeaderboardSetsV2", (client, token) => client.ListLeaderboardSetsForGameCenterDetailAsync("1", query, token));
        await AssertList("/v1/gameCenterDetails/1/relationships/gameCenterLeaderboardSetsV2", (client, token) => client.ListLeaderboardSetIdsForGameCenterDetailAsync("1", query, token));
        await AssertList("/v1/gameCenterGroups/1/gameCenterLeaderboardSetsV2", (client, token) => client.ListLeaderboardSetsForGameCenterGroupAsync("1", query, token));
        await AssertList("/v1/gameCenterGroups/1/relationships/gameCenterLeaderboardSetsV2", (client, token) => client.ListLeaderboardSetIdsForGameCenterGroupAsync("1", query, token));
        await AssertList("/v2/gameCenterLeaderboardSets/1/gameCenterLeaderboards", (client, token) => client.ListLeaderboardsForGameCenterLeaderboardSetAsync("1", query, token));
        await AssertList("/v2/gameCenterLeaderboardSets/1/relationships/gameCenterLeaderboards", (client, token) => client.ListLeaderboardIdsForGameCenterLeaderboardSetAsync("1", query, token));
        await AssertList("/v2/gameCenterLeaderboardSets/1/versions", (client, token) => client.ListVersionsForGameCenterLeaderboardSetAsync("1", query, token));
        await AssertList("/v2/gameCenterLeaderboardSets/1/relationships/versions", (client, token) => client.ListVersionIdsForGameCenterLeaderboardSetAsync("1", query, token));
        await AssertList("/v2/gameCenterLeaderboardSetVersions/1/localizations", (client, token) => client.ListLocalizationsForGameCenterLeaderboardSetVersionAsync("1", query, token));
        await AssertList("/v2/gameCenterLeaderboardSetVersions/1/relationships/localizations", (client, token) => client.ListLocalizationIdsForGameCenterLeaderboardSetVersionAsync("1", query, token));

        await AssertRead("/v2/gameCenterLeaderboardSets/1?fields[gameCenterLeaderboardSets]=referenceName", (client, token) => client.GetGameCenterLeaderboardSetAsync("1", new AppStoreConnectQuery().Fields("gameCenterLeaderboardSets", "referenceName"), token));
        await AssertRead("/v2/gameCenterLeaderboardSetVersions/1?fields[gameCenterLeaderboardSetVersions]=version", (client, token) => client.GetGameCenterLeaderboardSetVersionAsync("1", new AppStoreConnectQuery().Fields("gameCenterLeaderboardSetVersions", "version"), token));
        await AssertRead("/v2/gameCenterLeaderboardSetLocalizations/1?fields[gameCenterLeaderboardSetLocalizations]=locale", (client, token) => client.GetGameCenterLeaderboardSetLocalizationAsync("1", new AppStoreConnectQuery().Fields("gameCenterLeaderboardSetLocalizations", "locale"), token));
        await AssertRead("/v2/gameCenterLeaderboardSetLocalizations/1/image?fields[gameCenterLeaderboardSetImages]=fileSize", (client, token) => client.GetImageForGameCenterLeaderboardSetLocalizationAsync("1", new AppStoreConnectQuery().Fields("gameCenterLeaderboardSetImages", "fileSize"), token));
        await AssertRead("/v2/gameCenterLeaderboardSetLocalizations/1/relationships/image", (client, token) => client.GetImageIdForGameCenterLeaderboardSetLocalizationAsync("1", token));
        await AssertRead("/v2/gameCenterLeaderboardSetImages/1?fields[gameCenterLeaderboardSetImages]=fileSize", (client, token) => client.GetGameCenterLeaderboardSetImageAsync("1", new AppStoreConnectQuery().Fields("gameCenterLeaderboardSetImages", "fileSize"), token));
    }

    [Fact]
    public async Task DeletesWithoutABody()
    {
        await AssertDelete("/v2/gameCenterLeaderboardSets/1", (client, token) => client.DeleteGameCenterLeaderboardSetAsync("1", token));
        await AssertDelete("/v2/gameCenterLeaderboardSetLocalizations/1", (client, token) => client.DeleteGameCenterLeaderboardSetLocalizationAsync("1", token));
        await AssertDelete("/v2/gameCenterLeaderboardSetImages/1", (client, token) => client.DeleteGameCenterLeaderboardSetImageAsync("1", token));
        await AssertDelete("/v1/gameCenterLeaderboardSetMemberLocalizations/1", (client, token) => client.DeleteGameCenterLeaderboardSetMemberLocalizationAsync("1", token));
    }
}
