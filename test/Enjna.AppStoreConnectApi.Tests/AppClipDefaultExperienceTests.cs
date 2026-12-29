using System;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using Enjna.AppStoreConnectApi.Models;
using Enjna.AppStoreConnectApi.Models.Enums;
using Xunit;
using static Enjna.AppStoreConnectApi.Tests.TestUtilities;

namespace Enjna.AppStoreConnectApi.Tests;

public class AppClipDefaultExperienceTests
{
    private const string Experience =
        """
        {"data":{"type":"appClipDefaultExperiences","id":"experience-1","attributes":{"action":"PLAY"},
        "relationships":{"releaseWithAppStoreVersion":{"data":{"type":"appStoreVersions","id":"version-1"}}}}}
        """;

    private const string Localization =
        """
        {"data":{"type":"appClipDefaultExperienceLocalizations","id":"localization-1",
        "attributes":{"locale":"en-US","subtitle":"Order a coffee in seconds."}}}
        """;

    private const string ReviewDetail =
        """
        {"data":{"type":"appClipAppStoreReviewDetails","id":"detail-1",
        "attributes":{"invocationUrls":["https://example.com/menu","https://example.com/order"]}}}
        """;

    [Fact]
    public async Task ListsTheDefaultExperiencesOfAnAppClip()
    {
        var (client, handler) = GetClientWithBody(
            """
            {"data":[
            {"type":"appClipDefaultExperiences","id":"experience-1","attributes":{"action":"OPEN"},
            "relationships":{"releaseWithAppStoreVersion":{"data":{"type":"appStoreVersions","id":"version-1"}}}},
            {"type":"appClipDefaultExperiences","id":"experience-2","attributes":{"action":"VIEW"}},
            {"type":"appClipDefaultExperiences","id":"experience-3","attributes":{"action":"PLAY"}},
            {"type":"appClipDefaultExperiences","id":"experience-4","attributes":{"action":"SOMETHING_NEW"}},
            {"type":"appClipDefaultExperiences","id":"experience-5","attributes":{"action":null}}],
            "links":{"self":"https://api.appstoreconnect.apple.com/v1/appClips/clip-1/appClipDefaultExperiences"}}
            """);

        var response = await client.ListDefaultExperiencesForAppClipAsync(
            "clip-1",
            new AppStoreConnectQuery().Exists("releaseWithAppStoreVersion", "true").Include("releaseWithAppStoreVersion").Limit(200),
            TestContext.Current.CancellationToken);

        Assert.Equal(HttpMethod.Get, handler.CapturedRequest!.Method);
        Assert.Equal(
            BaseUrl + "/v1/appClips/clip-1/appClipDefaultExperiences"
                + "?exists[releaseWithAppStoreVersion]=true&include=releaseWithAppStoreVersion&limit=200",
            handler.CapturedRequest.RequestUri!.ToString());
        Assert.Equal("version-1", response.Data[0].Relationships!["releaseWithAppStoreVersion"].ToOne()!.Id);
        Assert.Equal(
            new AppClipAction?[] { AppClipAction.Open, AppClipAction.View, AppClipAction.Play, AppClipAction._Unmapped, null },
            Array.ConvertAll(response.Data, experience => experience.Attributes!.Action));
    }

    [Fact]
    public async Task ReadsTheDefaultExperienceOfAVersion()
    {
        var (client, handler) = GetClientWithBody(Experience);

        var response = await client.GetAppClipDefaultExperienceForAppStoreVersionAsync(
            "version-1",
            new AppStoreConnectQuery().Include("releaseWithAppStoreVersion"),
            TestContext.Current.CancellationToken);

        Assert.Equal(HttpMethod.Get, handler.CapturedRequest!.Method);
        Assert.Equal(
            BaseUrl + "/v1/appStoreVersions/version-1/appClipDefaultExperience?include=releaseWithAppStoreVersion",
            handler.CapturedRequest.RequestUri!.ToString());
        Assert.Equal("appClipDefaultExperiences", response.Data.Type);
        Assert.Equal("experience-1", response.Data.Id);
        Assert.Equal(AppClipAction.Play, response.Data.Attributes!.Action);
        Assert.Equal("version-1", response.Data.Relationships!["releaseWithAppStoreVersion"].ToOne()!.Id);
    }

    [Fact]
    public async Task ReadsAVersionWithoutADefaultExperience()
    {
        var (client, _) = GetClientWithBody("""{"data":null}""");

        var response = await client.GetAppClipDefaultExperienceForAppStoreVersionAsync(
            "version-1",
            cancellationToken: TestContext.Current.CancellationToken);

        Assert.Null(response.Data);
    }

    [Fact]
    public async Task CreatesADefaultExperienceForAVersion()
    {
        var (client, handler) = GetClientWithBody(Experience, HttpStatusCode.Created);

        var response = await client.CreateAppClipDefaultExperienceAsync(
            new AppClipDefaultExperienceCreateRequest
            {
                Data = new AppClipDefaultExperienceCreateRequestData
                {
                    Attributes = new AppClipDefaultExperienceCreateRequestDataAttributes { Action = AppClipAction.Play },
                    Relationships = new AppClipDefaultExperienceCreateRequestDataRelationships
                    {
                        AppClip = RelationshipDeclaration.To("appClips", "clip-1"),
                        ReleaseWithAppStoreVersion = RelationshipDeclaration.To("appStoreVersions", "version-1"),
                        AppClipDefaultExperienceTemplate = RelationshipDeclaration.To("appClipDefaultExperiences", "experience-0")
                    }
                }
            },
            TestContext.Current.CancellationToken);

        AssertSentJson(
            handler,
            HttpMethod.Post,
            "/v1/appClipDefaultExperiences",
            """
            {"data":{"type":"appClipDefaultExperiences","attributes":{"action":"PLAY"},"relationships":{
            "appClip":{"data":{"type":"appClips","id":"clip-1"}},
            "releaseWithAppStoreVersion":{"data":{"type":"appStoreVersions","id":"version-1"}},
            "appClipDefaultExperienceTemplate":{"data":{"type":"appClipDefaultExperiences","id":"experience-0"}}}}}
            """);
        Assert.Equal("experience-1", response.Data.Id);
        Assert.Equal(AppClipAction.Play, response.Data.Attributes!.Action);
    }

    [Fact]
    public async Task ReadsADefaultExperience()
    {
        var (client, handler) = GetClientWithBody(Experience);

        var response = await client.GetAppClipDefaultExperienceAsync(
            "experience-1",
            new AppStoreConnectQuery().Include("appClipDefaultExperienceLocalizations").Limit("appClipDefaultExperienceLocalizations", 50),
            TestContext.Current.CancellationToken);

        Assert.Equal(HttpMethod.Get, handler.CapturedRequest!.Method);
        Assert.Equal(
            BaseUrl + "/v1/appClipDefaultExperiences/experience-1?include=appClipDefaultExperienceLocalizations"
                + "&limit[appClipDefaultExperienceLocalizations]=50",
            handler.CapturedRequest.RequestUri!.ToString());
        Assert.Equal("experience-1", response.Data.Id);
        Assert.Equal(AppClipAction.Play, response.Data.Attributes!.Action);
    }

    [Fact]
    public async Task ChangesADefaultExperience()
    {
        var (client, handler) = GetClientWithBody(Experience);

        var response = await client.UpdateAppClipDefaultExperienceAsync(
            "experience-1",
            new AppClipDefaultExperienceUpdateRequest
            {
                Data = new AppClipDefaultExperienceUpdateRequestData
                {
                    Id = "experience-1",
                    Attributes = new AppClipDefaultExperienceUpdateRequestDataAttributes { Action = AppClipAction.Play },
                    Relationships = new AppClipDefaultExperienceUpdateRequestDataRelationships
                    {
                        ReleaseWithAppStoreVersion = RelationshipDeclaration.To("appStoreVersions", "version-1")
                    }
                }
            },
            TestContext.Current.CancellationToken);

        AssertSentJson(
            handler,
            HttpMethod.Patch,
            "/v1/appClipDefaultExperiences/experience-1",
            """
            {"data":{"type":"appClipDefaultExperiences","id":"experience-1","attributes":{"action":"PLAY"},"relationships":{
            "releaseWithAppStoreVersion":{"data":{"type":"appStoreVersions","id":"version-1"}}}}}
            """);
        Assert.Equal(AppClipAction.Play, response.Data.Attributes!.Action);
    }

    [Fact]
    public async Task ReadsTheVersionOfADefaultExperience()
    {
        var (client, handler) = GetClientWithBody(
            """{"data":{"type":"appStoreVersions","id":"version-1","attributes":{"versionString":"1.1","appVersionState":"PREPARE_FOR_SUBMISSION"}}}""");

        var response = await client.GetAppStoreVersionForAppClipDefaultExperienceAsync(
            "experience-1",
            new AppStoreConnectQuery().Fields("appStoreVersions", "versionString", "appVersionState"),
            TestContext.Current.CancellationToken);

        Assert.Equal(HttpMethod.Get, handler.CapturedRequest!.Method);
        Assert.Equal(
            BaseUrl + "/v1/appClipDefaultExperiences/experience-1/releaseWithAppStoreVersion"
                + "?fields[appStoreVersions]=versionString,appVersionState",
            handler.CapturedRequest.RequestUri!.ToString());
        Assert.Equal("version-1", response.Data.Id);
        Assert.Equal("1.1", response.Data.Attributes!.VersionString);
        Assert.Equal(AppVersionState.PrepareForSubmission, response.Data.Attributes.AppVersionState);
    }

    [Fact]
    public async Task AttachesADefaultExperienceToAVersionFromEitherSide()
    {
        await AssertLinkage(
            HttpMethod.Patch,
            "/v1/appStoreVersions/version-1/relationships/appClipDefaultExperience",
            """{"data":{"type":"appClipDefaultExperiences","id":"experience-1"}}""",
            (client, token) => client.ReplaceAppClipDefaultExperienceForAppStoreVersionAsync("version-1", "experience-1", token));
        await AssertLinkage(
            HttpMethod.Patch,
            "/v1/appClipDefaultExperiences/experience-1/relationships/releaseWithAppStoreVersion",
            """{"data":{"type":"appStoreVersions","id":"version-1"}}""",
            (client, token) => client.ReplaceAppStoreVersionForAppClipDefaultExperienceAsync("experience-1", "version-1", token));
    }

    [Fact]
    public async Task ListsTheLocalizationsOfADefaultExperience()
    {
        var (client, handler) = GetClientWithBody(
            """
            {"data":[{"type":"appClipDefaultExperienceLocalizations","id":"localization-1",
            "attributes":{"locale":"en-US","subtitle":"Order a coffee in seconds."},
            "relationships":{"appClipHeaderImage":{"data":{"type":"appClipHeaderImages","id":"image-1"}}}}],
            "links":{"self":"https://api.appstoreconnect.apple.com/v1/self"}}
            """);

        var response = await client.ListLocalizationsForAppClipDefaultExperienceAsync(
            "experience-1",
            new AppStoreConnectQuery().Filter("locale", "en-US").Include("appClipHeaderImage"),
            TestContext.Current.CancellationToken);

        Assert.Equal(HttpMethod.Get, handler.CapturedRequest!.Method);
        Assert.Equal(
            BaseUrl + "/v1/appClipDefaultExperiences/experience-1/appClipDefaultExperienceLocalizations"
                + "?filter[locale]=en-US&include=appClipHeaderImage",
            handler.CapturedRequest.RequestUri!.ToString());

        var localization = Assert.Single(response.Data);
        Assert.Equal("localization-1", localization.Id);
        Assert.Equal("en-US", localization.Attributes!.Locale);
        Assert.Equal("Order a coffee in seconds.", localization.Attributes.Subtitle);
        Assert.Equal("image-1", localization.Relationships!["appClipHeaderImage"].ToOne()!.Id);
    }

    [Fact]
    public async Task AddsALanguage()
    {
        var (client, handler) = GetClientWithBody(Localization, HttpStatusCode.Created);

        var response = await client.CreateAppClipDefaultExperienceLocalizationAsync(
            new AppClipDefaultExperienceLocalizationCreateRequest
            {
                Data = new AppClipDefaultExperienceLocalizationCreateRequestData
                {
                    Attributes = new AppClipDefaultExperienceLocalizationCreateRequestDataAttributes
                    {
                        Locale = "en-US",
                        Subtitle = "Order a coffee in seconds."
                    },
                    Relationships = new AppClipDefaultExperienceLocalizationCreateRequestDataRelationships
                    {
                        AppClipDefaultExperience = RelationshipDeclaration.To("appClipDefaultExperiences", "experience-1")
                    }
                }
            },
            TestContext.Current.CancellationToken);

        AssertSentJson(
            handler,
            HttpMethod.Post,
            "/v1/appClipDefaultExperienceLocalizations",
            """
            {"data":{"type":"appClipDefaultExperienceLocalizations",
            "attributes":{"locale":"en-US","subtitle":"Order a coffee in seconds."},
            "relationships":{"appClipDefaultExperience":{"data":{"type":"appClipDefaultExperiences","id":"experience-1"}}}}}
            """);
        Assert.Equal("localization-1", response.Data.Id);
        Assert.Equal("en-US", response.Data.Attributes!.Locale);
    }

    [Fact]
    public async Task ReadsALocalization()
    {
        var (client, handler) = GetClientWithBody(Localization);

        var response = await client.GetAppClipDefaultExperienceLocalizationAsync(
            "localization-1",
            new AppStoreConnectQuery().Include("appClipHeaderImage"),
            TestContext.Current.CancellationToken);

        Assert.Equal(HttpMethod.Get, handler.CapturedRequest!.Method);
        Assert.Equal(
            BaseUrl + "/v1/appClipDefaultExperienceLocalizations/localization-1?include=appClipHeaderImage",
            handler.CapturedRequest.RequestUri!.ToString());
        Assert.Equal("localization-1", response.Data.Id);
        Assert.Equal("Order a coffee in seconds.", response.Data.Attributes!.Subtitle);
    }

    [Fact]
    public async Task ChangesTheSubtitleOfALanguage()
    {
        var (client, handler) = GetClientWithBody(Localization);

        var response = await client.UpdateAppClipDefaultExperienceLocalizationAsync(
            "localization-1",
            new AppClipDefaultExperienceLocalizationUpdateRequest
            {
                Data = new AppClipDefaultExperienceLocalizationUpdateRequestData
                {
                    Id = "localization-1",
                    Attributes = new AppClipDefaultExperienceLocalizationUpdateRequestDataAttributes
                    {
                        Subtitle = "Order a coffee in seconds."
                    }
                }
            },
            TestContext.Current.CancellationToken);

        AssertSentJson(
            handler,
            HttpMethod.Patch,
            "/v1/appClipDefaultExperienceLocalizations/localization-1",
            """
            {"data":{"type":"appClipDefaultExperienceLocalizations","id":"localization-1",
            "attributes":{"subtitle":"Order a coffee in seconds."}}}
            """);
        Assert.Equal("Order a coffee in seconds.", response.Data.Attributes!.Subtitle);
    }

    [Fact]
    public async Task ReservesAHeaderImage()
    {
        var (client, handler) = GetClientWithBody(
            """
            {"data":{"type":"appClipHeaderImages","id":"image-1","attributes":{"fileSize":2048,"fileName":"clip.png",
            "sourceFileChecksum":null,"imageAsset":null,"uploadOperations":[{"method":"PUT","url":"https://upload.example.apple.com/1",
            "length":2048,"offset":0,"requestHeaders":[{"name":"Content-Type","value":"image/png"}]}],
            "assetDeliveryState":{"errors":[],"warnings":null,"state":"AWAITING_UPLOAD"}}}}
            """,
            HttpStatusCode.Created);

        var response = await client.CreateAppClipHeaderImageAsync(
            new AppClipHeaderImageCreateRequest
            {
                Data = new AppClipHeaderImageCreateRequestData
                {
                    Attributes = new AppClipHeaderImageCreateRequestDataAttributes { FileSize = 2048, FileName = "clip.png" },
                    Relationships = new AppClipHeaderImageCreateRequestDataRelationships
                    {
                        AppClipDefaultExperienceLocalization = RelationshipDeclaration.To("appClipDefaultExperienceLocalizations", "localization-1")
                    }
                }
            },
            TestContext.Current.CancellationToken);

        AssertSentJson(
            handler,
            HttpMethod.Post,
            "/v1/appClipHeaderImages",
            """
            {"data":{"type":"appClipHeaderImages","attributes":{"fileSize":2048,"fileName":"clip.png"},"relationships":{
            "appClipDefaultExperienceLocalization":{"data":{"type":"appClipDefaultExperienceLocalizations","id":"localization-1"}}}}}
            """);

        var attributes = response.Data.Attributes!;
        Assert.Equal("image-1", response.Data.Id);
        Assert.Equal(2048, attributes.FileSize);
        Assert.Equal("clip.png", attributes.FileName);
        Assert.Null(attributes.SourceFileChecksum);
        Assert.Null(attributes.ImageAsset);
        Assert.Equal(AppMediaAssetStateState.AwaitingUpload, attributes.AssetDeliveryState!.State);
        Assert.Equal("https://upload.example.apple.com/1", Assert.Single(attributes.UploadOperations!).Url);
    }

    [Fact]
    public async Task ReadsAHeaderImageByItselfAndThroughItsLocalization()
    {
        const string image =
            """
            {"data":{"type":"appClipHeaderImages","id":"image-1","attributes":{"fileSize":2048,"fileName":"clip.png",
            "sourceFileChecksum":"1a79a4d60de6718e8e5b326e338ae533",
            "imageAsset":{"templateUrl":"https://example.com/{w}x{h}bb.{f}","width":1800,"height":1200},
            "assetDeliveryState":{"errors":[],"state":"COMPLETE"}}}}
            """;
        var query = new AppStoreConnectQuery().Include("appClipDefaultExperienceLocalization");
        var token = TestContext.Current.CancellationToken;

        var (client, handler) = GetClientWithBody(image);
        var response = await client.GetAppClipHeaderImageAsync("image-1", query, token);

        Assert.Equal(HttpMethod.Get, handler.CapturedRequest!.Method);
        Assert.Equal(
            BaseUrl + "/v1/appClipHeaderImages/image-1?include=appClipDefaultExperienceLocalization",
            handler.CapturedRequest.RequestUri!.ToString());
        Assert.Equal("1a79a4d60de6718e8e5b326e338ae533", response.Data.Attributes!.SourceFileChecksum);
        Assert.Equal(1800, response.Data.Attributes.ImageAsset!.Width);
        Assert.Equal(AppMediaAssetStateState.Complete, response.Data.Attributes.AssetDeliveryState!.State);

        (client, handler) = GetClientWithBody(image);
        response = await client.GetHeaderImageForAppClipDefaultExperienceLocalizationAsync("localization-1", query, token);

        Assert.Equal(HttpMethod.Get, handler.CapturedRequest!.Method);
        Assert.Equal(
            BaseUrl + "/v1/appClipDefaultExperienceLocalizations/localization-1/appClipHeaderImage?include=appClipDefaultExperienceLocalization",
            handler.CapturedRequest.RequestUri!.ToString());
        Assert.Equal("image-1", response.Data.Id);
    }

    [Fact]
    public async Task CommitsAHeaderImage()
    {
        var (client, handler) = GetClientWithBody(
            """
            {"data":{"type":"appClipHeaderImages","id":"image-1","attributes":{"assetDeliveryState":{"state":"FAILED",
            "errors":[{"code":"IMAGE_INCORRECT_DIMENSIONS","description":"The image has the wrong size."}]}}}}
            """);

        var response = await client.UpdateAppClipHeaderImageAsync(
            "image-1",
            new AppClipHeaderImageUpdateRequest
            {
                Data = new AppClipHeaderImageUpdateRequestData
                {
                    Id = "image-1",
                    Attributes = new AppClipHeaderImageUpdateRequestDataAttributes
                    {
                        SourceFileChecksum = "1a79a4d60de6718e8e5b326e338ae533",
                        Uploaded = true
                    }
                }
            },
            TestContext.Current.CancellationToken);

        AssertSentJson(
            handler,
            HttpMethod.Patch,
            "/v1/appClipHeaderImages/image-1",
            """
            {"data":{"type":"appClipHeaderImages","id":"image-1",
            "attributes":{"sourceFileChecksum":"1a79a4d60de6718e8e5b326e338ae533","uploaded":true}}}
            """);

        var state = response.Data.Attributes!.AssetDeliveryState!;
        Assert.Equal(AppMediaAssetStateState.Failed, state.State);
        Assert.Equal("IMAGE_INCORRECT_DIMENSIONS", Assert.Single(state.Errors!).Code);
    }

    [Fact]
    public async Task GivesAppReviewItsLinks()
    {
        var (client, handler) = GetClientWithBody(ReviewDetail, HttpStatusCode.Created);

        var response = await client.CreateAppClipAppStoreReviewDetailAsync(
            new AppClipAppStoreReviewDetailCreateRequest
            {
                Data = new AppClipAppStoreReviewDetailCreateRequestData
                {
                    Attributes = new AppClipAppStoreReviewDetailCreateRequestDataAttributes
                    {
                        InvocationUrls = ["https://example.com/menu", "https://example.com/order"]
                    },
                    Relationships = new AppClipAppStoreReviewDetailCreateRequestDataRelationships
                    {
                        AppClipDefaultExperience = RelationshipDeclaration.To("appClipDefaultExperiences", "experience-1")
                    }
                }
            },
            TestContext.Current.CancellationToken);

        AssertSentJson(
            handler,
            HttpMethod.Post,
            "/v1/appClipAppStoreReviewDetails",
            """
            {"data":{"type":"appClipAppStoreReviewDetails",
            "attributes":{"invocationUrls":["https://example.com/menu","https://example.com/order"]},
            "relationships":{"appClipDefaultExperience":{"data":{"type":"appClipDefaultExperiences","id":"experience-1"}}}}}
            """);
        Assert.Equal("detail-1", response.Data.Id);
        Assert.Equal(["https://example.com/menu", "https://example.com/order"], response.Data.Attributes!.InvocationUrls!);
    }

    [Fact]
    public async Task ReadsTheLinksOfAppReviewByThemselvesAndThroughTheExperience()
    {
        var query = new AppStoreConnectQuery().Include("appClipDefaultExperience");
        var token = TestContext.Current.CancellationToken;

        var (client, handler) = GetClientWithBody(ReviewDetail);
        var response = await client.GetAppClipAppStoreReviewDetailAsync("detail-1", query, token);

        Assert.Equal(HttpMethod.Get, handler.CapturedRequest!.Method);
        Assert.Equal(
            BaseUrl + "/v1/appClipAppStoreReviewDetails/detail-1?include=appClipDefaultExperience",
            handler.CapturedRequest.RequestUri!.ToString());
        Assert.Equal(2, response.Data.Attributes!.InvocationUrls!.Length);

        (client, handler) = GetClientWithBody(ReviewDetail);
        response = await client.GetAppStoreReviewDetailForAppClipDefaultExperienceAsync("experience-1", query, token);

        Assert.Equal(HttpMethod.Get, handler.CapturedRequest!.Method);
        Assert.Equal(
            BaseUrl + "/v1/appClipDefaultExperiences/experience-1/appClipAppStoreReviewDetail?include=appClipDefaultExperience",
            handler.CapturedRequest.RequestUri!.ToString());
        Assert.Equal("detail-1", response.Data.Id);
    }

    [Fact]
    public async Task ChangesTheLinksOfAppReview()
    {
        var (client, handler) = GetClientWithBody(ReviewDetail);

        var response = await client.UpdateAppClipAppStoreReviewDetailAsync(
            "detail-1",
            new AppClipAppStoreReviewDetailUpdateRequest
            {
                Data = new AppClipAppStoreReviewDetailUpdateRequestData
                {
                    Id = "detail-1",
                    Attributes = new AppClipAppStoreReviewDetailUpdateRequestDataAttributes
                    {
                        InvocationUrls = ["https://example.com/menu"]
                    }
                }
            },
            TestContext.Current.CancellationToken);

        AssertSentJson(
            handler,
            HttpMethod.Patch,
            "/v1/appClipAppStoreReviewDetails/detail-1",
            """
            {"data":{"type":"appClipAppStoreReviewDetails","id":"detail-1",
            "attributes":{"invocationUrls":["https://example.com/menu"]}}}
            """);
        Assert.Equal("detail-1", response.Data.Id);
    }

    [Fact]
    public async Task DeletesAnExperienceALanguageAndAnImage()
    {
        await AssertDelete("/v1/appClipDefaultExperiences/1", (client, token) => client.DeleteAppClipDefaultExperienceAsync("1", token));
        await AssertDelete("/v1/appClipDefaultExperienceLocalizations/1", (client, token) => client.DeleteAppClipDefaultExperienceLocalizationAsync("1", token));
        await AssertDelete("/v1/appClipHeaderImages/1", (client, token) => client.DeleteAppClipHeaderImageAsync("1", token));
    }
}
