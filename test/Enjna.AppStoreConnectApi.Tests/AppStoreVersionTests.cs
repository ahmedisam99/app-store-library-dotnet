using System;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using Enjna.AppStoreConnectApi.Models;
using Enjna.AppStoreConnectApi.Models.Enums;
using Xunit;
using static Enjna.AppStoreConnectApi.Tests.TestUtilities;

namespace Enjna.AppStoreConnectApi.Tests;

/// <summary>
/// The fixtures are the example requests and responses in Apple's documentation, with made-up app
/// IDs. The request that creates a version leaves out <c>usesIdfa</c>, which Apple deprecated.
/// </summary>
public class AppStoreVersionTests
{
    private const string VersionId = "f5b10fc0-afda-4b31-b3e8-cdbcbe945622";

    [Fact]
    public async Task FindsTheVersionBeingPrepared()
    {
        var (client, handler) = GetClientWithJson("models.appStoreVersionsResponse.json");

        var response = await client.ListAppStoreVersionsForAppAsync(
            "1234567890",
            new AppStoreConnectQuery().Filter("platform", "IOS").Filter("appVersionState", "PREPARE_FOR_SUBMISSION", "REJECTED"),
            TestContext.Current.CancellationToken);

        Assert.Equal(HttpMethod.Get, handler.CapturedRequest!.Method);
        Assert.Equal(
            BaseUrl + "/v1/apps/1234567890/appStoreVersions?filter[platform]=IOS&filter[appVersionState]=PREPARE_FOR_SUBMISSION,REJECTED",
            handler.CapturedRequest.RequestUri!.ToString());

        var version = Assert.Single(response.Data);
        Assert.Equal("2395b439-fccd-4645-95bc-97afbe9e379e", version.Id);
        Assert.Equal(Platform.Ios, version.Attributes!.Platform);
        Assert.Equal("1.0", version.Attributes.VersionString);
        Assert.Equal("2022 YNC", version.Attributes.Copyright);
        Assert.Equal(AppStoreVersionReleaseType.Manual, version.Attributes.ReleaseType);
        Assert.Null(version.Attributes.EarliestReleaseDate);
        Assert.True(version.Attributes.Downloadable);
        Assert.Equal(DateTimeOffset.Parse("2022-08-31T09:28:28-07:00"), version.Attributes.CreatedDate);
        Assert.Equal(1, response.Meta!.Paging.Total);
    }

    [Fact]
    public async Task CreatesAVersion()
    {
        var (client, handler) = GetClientWithJson("models.appStoreVersionCreated.json", HttpStatusCode.Created);

        var response = await client.CreateAppStoreVersionAsync(
            new AppStoreVersionCreateRequest
            {
                Data = new AppStoreVersionCreateRequestData
                {
                    Attributes = new AppStoreVersionCreateRequestDataAttributes
                    {
                        Platform = Platform.Ios,
                        VersionString = "1.1",
                        Copyright = "© 2020 Apple, Inc.",
                        ReleaseType = AppStoreVersionReleaseType.Manual
                    },
                    Relationships = new AppStoreVersionCreateRequestDataRelationships
                    {
                        App = RelationshipDeclaration.To("apps", "1234567890")
                    }
                }
            },
            TestContext.Current.CancellationToken);

        AssertSent(handler, HttpMethod.Post, "/v1/appStoreVersions", "models.appStoreVersionCreateRequest.json");
        Assert.Equal(VersionId, response.Data.Id);
        Assert.Equal(Platform.Ios, response.Data.Attributes!.Platform);
        Assert.Equal("1.1", response.Data.Attributes.VersionString);
        Assert.Equal("© 2020 Apple, Inc.", response.Data.Attributes.Copyright);
        Assert.Equal(AppStoreVersionReleaseType.Manual, response.Data.Attributes.ReleaseType);
        Assert.True(response.Data.Attributes.Downloadable);
        Assert.Equal(BaseUrl + $"/v1/appStoreVersions/{VersionId}/build", response.Data.Relationships!["build"].Links!.Related);
    }

    [Fact]
    public async Task CreatesAScheduledVersionWithItsBuildAndLocalizations()
    {
        var (client, handler) = GetClientWithBody(
            """
            {"data":{"type":"appStoreVersions","id":"version-1","attributes":{"platform":"VISION_OS","appVersionState":"PREPARE_FOR_SUBMISSION",
            "reviewType":"APP_STORE","releaseType":"SCHEDULED","earliestReleaseDate":"2026-09-01T10:00:00-07:00"}}}
            """,
            HttpStatusCode.Created);

        var response = await client.CreateAppStoreVersionAsync(
            new AppStoreVersionCreateRequest
            {
                Data = new AppStoreVersionCreateRequestData
                {
                    Attributes = new AppStoreVersionCreateRequestDataAttributes
                    {
                        Platform = Platform.VisionOs,
                        VersionString = "2.0",
                        ReviewType = AppStoreVersionReviewType.AppStore,
                        ReleaseType = AppStoreVersionReleaseType.Scheduled,
                        EarliestReleaseDate = DateTimeOffset.Parse("2026-09-01T10:00:00-07:00")
                    },
                    Relationships = new AppStoreVersionCreateRequestDataRelationships
                    {
                        App = RelationshipDeclaration.To("apps", "app-1"),
                        AppStoreVersionLocalizations = RelationshipDeclarationList.To("appStoreVersionLocalizations", "localization-1"),
                        Build = RelationshipDeclaration.To("builds", "build-1")
                    }
                }
            },
            TestContext.Current.CancellationToken);

        AssertSentJson(
            handler,
            HttpMethod.Post,
            "/v1/appStoreVersions",
            """
            {"data":{"type":"appStoreVersions","attributes":{"platform":"VISION_OS","versionString":"2.0","reviewType":"APP_STORE",
            "releaseType":"SCHEDULED","earliestReleaseDate":"2026-09-01T10:00:00-07:00"},
            "relationships":{"app":{"data":{"type":"apps","id":"app-1"}},
            "appStoreVersionLocalizations":{"data":[{"type":"appStoreVersionLocalizations","id":"localization-1"}]},
            "build":{"data":{"type":"builds","id":"build-1"}}}}}
            """);
        Assert.Equal(AppVersionState.PrepareForSubmission, response.Data.Attributes!.AppVersionState);
        Assert.Equal(AppStoreVersionReviewType.AppStore, response.Data.Attributes.ReviewType);
        Assert.Equal(AppStoreVersionReleaseType.Scheduled, response.Data.Attributes.ReleaseType);
        Assert.Equal(DateTimeOffset.Parse("2026-09-01T10:00:00-07:00"), response.Data.Attributes.EarliestReleaseDate);
    }

    [Fact]
    public async Task ChangesAVersionAndClearsItsReleaseDate()
    {
        var (client, handler) = GetClientWithBody(
            """
            {"data":{"type":"appStoreVersions","id":"version-1","attributes":{"versionString":"1.2","reviewType":"NOTARIZATION",
            "releaseType":"AFTER_APPROVAL","downloadable":false}}}
            """);

        var response = await client.UpdateAppStoreVersionAsync(
            "version-1",
            new AppStoreVersionUpdateRequest
            {
                Data = new AppStoreVersionUpdateRequestData
                {
                    Id = "version-1",
                    Attributes = new AppStoreVersionUpdateRequestDataAttributes
                    {
                        VersionString = "1.2",
                        Copyright = "2026 Example, Inc.",
                        ReviewType = AppStoreVersionReviewType.Notarization,
                        ReleaseType = AppStoreVersionReleaseType.AfterApproval,
                        EarliestReleaseDate = null,
                        Downloadable = false
                    },
                    Relationships = new AppStoreVersionUpdateRequestDataRelationships
                    {
                        Build = RelationshipDeclaration.To("builds", "build-1"),
                        AppClipDefaultExperience = RelationshipDeclaration.To("appClipDefaultExperiences", "experience-1")
                    }
                }
            },
            TestContext.Current.CancellationToken);

        AssertSentJson(
            handler,
            HttpMethod.Patch,
            "/v1/appStoreVersions/version-1",
            """
            {"data":{"type":"appStoreVersions","id":"version-1","attributes":{"versionString":"1.2","copyright":"2026 Example, Inc.",
            "reviewType":"NOTARIZATION","releaseType":"AFTER_APPROVAL","earliestReleaseDate":null,"downloadable":false},
            "relationships":{"build":{"data":{"type":"builds","id":"build-1"}},
            "appClipDefaultExperience":{"data":{"type":"appClipDefaultExperiences","id":"experience-1"}}}}}
            """);
        Assert.Equal("1.2", response.Data.Attributes!.VersionString);
        Assert.Equal(AppStoreVersionReviewType.Notarization, response.Data.Attributes.ReviewType);
        Assert.Equal(AppStoreVersionReleaseType.AfterApproval, response.Data.Attributes.ReleaseType);
        Assert.False(response.Data.Attributes.Downloadable);
    }

    [Fact]
    public async Task AttachesABuildAndRemovesIt()
    {
        const string path = $"/v1/appStoreVersions/{VersionId}/relationships/build";

        await AssertLinkage(
            HttpMethod.Patch,
            path,
            """{"data":{"type":"builds","id":"b539f38f-8af4-4fbd-b5fc-fde89aab410f"}}""",
            (client, token) => client.ReplaceBuildForAppStoreVersionAsync(VersionId, "b539f38f-8af4-4fbd-b5fc-fde89aab410f", token));
        await AssertLinkage(
            HttpMethod.Patch,
            path,
            """{"data":null}""",
            (client, token) => client.ReplaceBuildForAppStoreVersionAsync(VersionId, null, token));
    }

    [Fact]
    public async Task ReadsTheReviewsOfAVersion()
    {
        var (client, handler) = GetClientWithJson("models.appStoreVersionCustomerReviewsResponse.json");

        var response = await client.ListCustomerReviewsForAppStoreVersionAsync(
            VersionId,
            new AppStoreConnectQuery().Limit(1).Filter("territory", "USA"),
            TestContext.Current.CancellationToken);

        Assert.Equal(HttpMethod.Get, handler.CapturedRequest!.Method);
        Assert.Equal(
            BaseUrl + $"/v1/appStoreVersions/{VersionId}/customerReviews?limit=1&filter[territory]=USA",
            handler.CapturedRequest.RequestUri!.ToString());

        var review = Assert.Single(response.Data).Attributes!;
        Assert.Equal(5, review.Rating);
        Assert.Equal("Pretty Stellar", review.Title);
        Assert.Equal(TerritoryCode.Usa, review.Territory);
        Assert.Equal(10, response.Meta!.Paging.Total);
        Assert.NotNull(response.Links.Next);
    }

    [Fact]
    public async Task CreatesALocalization()
    {
        var (client, handler) = GetClientWithJson("models.appStoreVersionLocalizationCreated.json", HttpStatusCode.Created);
        const string description =
            "Go wild and discover trails, parks and off-the-beaten-track terrain with Forest Explorer. Whether you’re bushwalking in the outback or looking for a quick local hike, Forest Explorer has thousands of trails and destinations from around the globe to explore.";

        var response = await client.CreateAppStoreVersionLocalizationAsync(
            new AppStoreVersionLocalizationCreateRequest
            {
                Data = new AppStoreVersionLocalizationCreateRequestData
                {
                    Attributes = new AppStoreVersionLocalizationCreateRequestDataAttributes
                    {
                        Locale = "en-US",
                        Description = description,
                        Keywords = "hiking, trails, backcountry, parks, path, terrain, forest",
                        MarketingUrl = "https://www.apple.com/forestexplorer",
                        PromotionalText = "Get Forest Explorer free for a limited time.",
                        SupportUrl = "https://support.apple.com",
                        WhatsNew = "Now includes trails in Europe and South America"
                    },
                    Relationships = new AppStoreVersionLocalizationCreateRequestDataRelationships
                    {
                        AppStoreVersion = RelationshipDeclaration.To("appStoreVersions", "54457681-4b65-4071-a636-ea66cb98c8e9")
                    }
                }
            },
            TestContext.Current.CancellationToken);

        AssertSent(handler, HttpMethod.Post, "/v1/appStoreVersionLocalizations", "models.appStoreVersionLocalizationCreateRequest.json");
        Assert.Equal("af806ced-8826-4a9d-8a0f-9f3402ce3629", response.Data.Id);

        var localization = response.Data.Attributes!;
        Assert.Equal("en-US", localization.Locale);
        Assert.Equal(description, localization.Description);
        Assert.Equal("hiking, trails, backcountry, parks, path, terrain, forest", localization.Keywords);
        Assert.Equal("https://www.apple.com/forestexplorer", localization.MarketingUrl);
        Assert.Equal("Get Forest Explorer free for a limited time.", localization.PromotionalText);
        Assert.Equal("https://support.apple.com", localization.SupportUrl);
        Assert.Equal("Now includes trails in Europe and South America", localization.WhatsNew);
    }

    [Fact]
    public async Task CreatesALocalizationWithPlacements()
    {
        var (client, handler) = GetClientWithBody("""{"data":{"type":"appStoreVersionLocalizations","id":"localization-1"}}""", HttpStatusCode.Created);

        await client.CreateAppStoreVersionLocalizationAsync(
            new AppStoreVersionLocalizationCreateRequest
            {
                Data = new AppStoreVersionLocalizationCreateRequestData
                {
                    Attributes = new AppStoreVersionLocalizationCreateRequestDataAttributes { Locale = "ar-SA" },
                    Relationships = new AppStoreVersionLocalizationCreateRequestDataRelationships
                    {
                        AppStoreVersion = RelationshipDeclaration.To("appStoreVersions", "version-1"),
                        Placements = RelationshipDeclarationList.To("appAssetLibraryPlacements", "placement-1", "placement-2")
                    }
                }
            },
            TestContext.Current.CancellationToken);

        AssertSentJson(
            handler,
            HttpMethod.Post,
            "/v1/appStoreVersionLocalizations",
            """
            {"data":{"type":"appStoreVersionLocalizations","attributes":{"locale":"ar-SA"},
            "relationships":{"appStoreVersion":{"data":{"type":"appStoreVersions","id":"version-1"}},
            "placements":{"data":[{"type":"appAssetLibraryPlacements","id":"placement-1"},{"type":"appAssetLibraryPlacements","id":"placement-2"}]}}}}
            """);
    }

    [Fact]
    public async Task ChangesALocalizationAndClearsItsPromotionalText()
    {
        var (client, handler) = GetClientWithBody(
            """{"data":{"type":"appStoreVersionLocalizations","id":"localization-1","attributes":{"locale":"en-US","whatsNew":"New trails."}}}""");

        var response = await client.UpdateAppStoreVersionLocalizationAsync(
            "localization-1",
            new AppStoreVersionLocalizationUpdateRequest
            {
                Data = new AppStoreVersionLocalizationUpdateRequestData
                {
                    Id = "localization-1",
                    Attributes = new AppStoreVersionLocalizationUpdateRequestDataAttributes
                    {
                        Description = "Find a trail.",
                        Keywords = "hiking,trails",
                        MarketingUrl = "https://example.com",
                        PromotionalText = null,
                        SupportUrl = "https://example.com/support",
                        WhatsNew = "New trails."
                    }
                }
            },
            TestContext.Current.CancellationToken);

        AssertSentJson(
            handler,
            HttpMethod.Patch,
            "/v1/appStoreVersionLocalizations/localization-1",
            """
            {"data":{"type":"appStoreVersionLocalizations","id":"localization-1","attributes":{"description":"Find a trail.",
            "keywords":"hiking,trails","marketingUrl":"https://example.com","promotionalText":null,
            "supportUrl":"https://example.com/support","whatsNew":"New trails."}}}
            """);
        Assert.Equal("New trails.", response.Data.Attributes!.WhatsNew);
        Assert.Null(response.Data.Attributes.PromotionalText);
    }

    [Fact]
    public async Task AddsAndRemovesSearchKeywords()
    {
        const string path = "/v1/appStoreVersionLocalizations/1/relationships/searchKeywords";
        const string body = """{"data":[{"type":"appKeywords","id":"keyword-1"},{"type":"appKeywords","id":"keyword-2"}]}""";

        await AssertLinkage(HttpMethod.Post, path, body, (client, token) => client.AddSearchKeywordsToAppStoreVersionLocalizationAsync("1", ["keyword-1", "keyword-2"], token));
        await AssertLinkage(HttpMethod.Delete, path, body, (client, token) => client.RemoveSearchKeywordsFromAppStoreVersionLocalizationAsync("1", ["keyword-1", "keyword-2"], token));
    }

    [Fact]
    public async Task TurnsOnPhasedRelease()
    {
        var (client, handler) = GetClientWithBody(
            """{"data":{"type":"appStoreVersionPhasedReleases","id":"phased-1","attributes":{"phasedReleaseState":"INACTIVE","startDate":null,"totalPauseDuration":0,"currentDayNumber":null}}}""",
            HttpStatusCode.Created);

        var response = await client.CreateAppStoreVersionPhasedReleaseAsync(
            new AppStoreVersionPhasedReleaseCreateRequest
            {
                Data = new AppStoreVersionPhasedReleaseCreateRequestData
                {
                    Attributes = new AppStoreVersionPhasedReleaseCreateRequestDataAttributes { PhasedReleaseState = PhasedReleaseState.Inactive },
                    Relationships = new AppStoreVersionPhasedReleaseCreateRequestDataRelationships
                    {
                        AppStoreVersion = RelationshipDeclaration.To("appStoreVersions", "version-1")
                    }
                }
            },
            TestContext.Current.CancellationToken);

        AssertSentJson(
            handler,
            HttpMethod.Post,
            "/v1/appStoreVersionPhasedReleases",
            """
            {"data":{"type":"appStoreVersionPhasedReleases","attributes":{"phasedReleaseState":"INACTIVE"},
            "relationships":{"appStoreVersion":{"data":{"type":"appStoreVersions","id":"version-1"}}}}}
            """);
        Assert.Equal("phased-1", response.Data.Id);
        Assert.Equal(PhasedReleaseState.Inactive, response.Data.Attributes!.PhasedReleaseState);
        Assert.Null(response.Data.Attributes.StartDate);
        Assert.Null(response.Data.Attributes.CurrentDayNumber);
    }

    [Fact]
    public async Task PausesAPhasedRelease()
    {
        var (client, handler) = GetClientWithBody(
            """
            {"data":{"type":"appStoreVersionPhasedReleases","id":"phased-1","attributes":{"phasedReleaseState":"PAUSED",
            "startDate":"2026-09-01T10:00:00-07:00","totalPauseDuration":4,"currentDayNumber":3}}}
            """);

        var response = await client.UpdateAppStoreVersionPhasedReleaseAsync(
            "phased-1",
            new AppStoreVersionPhasedReleaseUpdateRequest
            {
                Data = new AppStoreVersionPhasedReleaseUpdateRequestData
                {
                    Id = "phased-1",
                    Attributes = new AppStoreVersionPhasedReleaseUpdateRequestDataAttributes { PhasedReleaseState = PhasedReleaseState.Paused }
                }
            },
            TestContext.Current.CancellationToken);

        AssertSentJson(
            handler,
            HttpMethod.Patch,
            "/v1/appStoreVersionPhasedReleases/phased-1",
            """{"data":{"type":"appStoreVersionPhasedReleases","id":"phased-1","attributes":{"phasedReleaseState":"PAUSED"}}}""");
        Assert.Equal(PhasedReleaseState.Paused, response.Data.Attributes!.PhasedReleaseState);
        Assert.Equal(DateTimeOffset.Parse("2026-09-01T10:00:00-07:00"), response.Data.Attributes.StartDate);
        Assert.Equal(4, response.Data.Attributes.TotalPauseDuration);
        Assert.Equal(3, response.Data.Attributes.CurrentDayNumber);
    }

    [Fact]
    public async Task ReleasesAnApprovedVersion()
    {
        var (client, handler) = GetClientWithBody(
            """{"data":{"type":"appStoreVersionReleaseRequests","id":"request-1","links":{"self":"https://api.appstoreconnect.apple.com/v1/appStoreVersionReleaseRequests/request-1"}}}""",
            HttpStatusCode.Created);

        var response = await client.CreateAppStoreVersionReleaseRequestAsync(
            new AppStoreVersionReleaseRequestCreateRequest
            {
                Data = new AppStoreVersionReleaseRequestCreateRequestData
                {
                    Relationships = new AppStoreVersionReleaseRequestCreateRequestDataRelationships
                    {
                        AppStoreVersion = RelationshipDeclaration.To("appStoreVersions", "version-1")
                    }
                }
            },
            TestContext.Current.CancellationToken);

        AssertSentJson(
            handler,
            HttpMethod.Post,
            "/v1/appStoreVersionReleaseRequests",
            """{"data":{"type":"appStoreVersionReleaseRequests","relationships":{"appStoreVersion":{"data":{"type":"appStoreVersions","id":"version-1"}}}}}""");
        Assert.Equal("appStoreVersionReleaseRequests", response.Data.Type);
        Assert.Equal("request-1", response.Data.Id);
        Assert.Equal(BaseUrl + "/v1/appStoreVersionReleaseRequests/request-1", response.Data.Links!.Self);
    }

    [Fact]
    public async Task ReadsEveryRouteWithItsQuery()
    {
        var query = new AppStoreConnectQuery().Limit(5);

        await AssertList("/v1/apps/1/relationships/appStoreVersions", (client, token) => client.ListAppStoreVersionIdsForAppAsync("1", query, token));
        await AssertList("/v1/apps/1/searchKeywords", (client, token) => client.ListSearchKeywordsForAppAsync("1", query, token));
        await AssertList("/v1/apps/1/relationships/searchKeywords", (client, token) => client.ListSearchKeywordIdsForAppAsync("1", query, token));
        await AssertList("/v1/appStoreVersions/1/appStoreVersionLocalizations", (client, token) => client.ListLocalizationsForAppStoreVersionAsync("1", query, token));
        await AssertList("/v1/appStoreVersions/1/relationships/appStoreVersionLocalizations", (client, token) => client.ListLocalizationIdsForAppStoreVersionAsync("1", query, token));
        await AssertList("/v1/appStoreVersions/1/relationships/customerReviews", (client, token) => client.ListCustomerReviewIdsForAppStoreVersionAsync("1", query, token));
        await AssertList("/v1/appStoreVersionLocalizations/1/searchKeywords", (client, token) => client.ListSearchKeywordsForAppStoreVersionLocalizationAsync("1", query, token));
        await AssertList("/v1/appStoreVersionLocalizations/1/relationships/searchKeywords", (client, token) => client.ListSearchKeywordIdsForAppStoreVersionLocalizationAsync("1", query, token));

        await AssertRead("/v1/builds/1/appStoreVersion?fields[appStoreVersions]=versionString", (client, token) => client.GetAppStoreVersionForBuildAsync("1", new AppStoreConnectQuery().Fields("appStoreVersions", "versionString"), token));
        await AssertRead("/v1/builds/1/relationships/appStoreVersion", (client, token) => client.GetAppStoreVersionIdForBuildAsync("1", token));
        await AssertRead("/v1/appStoreVersions/1?include=build", (client, token) => client.GetAppStoreVersionAsync("1", new AppStoreConnectQuery().Include("build"), token));
        await AssertRead("/v1/appStoreVersions/1/build?fields[builds]=version", (client, token) => client.GetBuildForAppStoreVersionAsync("1", new AppStoreConnectQuery().Fields("builds", "version"), token));
        await AssertRead("/v1/appStoreVersions/1/relationships/build", (client, token) => client.GetBuildIdForAppStoreVersionAsync("1", token));
        await AssertRead("/v1/appStoreVersions/1/appStoreVersionPhasedRelease?fields[appStoreVersionPhasedReleases]=startDate", (client, token) => client.GetPhasedReleaseForAppStoreVersionAsync("1", new AppStoreConnectQuery().Fields("appStoreVersionPhasedReleases", "startDate"), token));
        await AssertRead("/v1/appStoreVersions/1/relationships/appStoreVersionPhasedRelease", (client, token) => client.GetPhasedReleaseIdForAppStoreVersionAsync("1", token));
        await AssertRead("/v1/appStoreVersionLocalizations/1?include=searchKeywords", (client, token) => client.GetAppStoreVersionLocalizationAsync("1", new AppStoreConnectQuery().Include("searchKeywords"), token));
    }

    [Fact]
    public async Task DeletesWithoutABody()
    {
        await AssertDelete("/v1/appStoreVersions/1", (client, token) => client.DeleteAppStoreVersionAsync("1", token));
        await AssertDelete("/v1/appStoreVersionLocalizations/1", (client, token) => client.DeleteAppStoreVersionLocalizationAsync("1", token));
        await AssertDelete("/v1/appStoreVersionPhasedReleases/1", (client, token) => client.DeleteAppStoreVersionPhasedReleaseAsync("1", token));
    }
}
