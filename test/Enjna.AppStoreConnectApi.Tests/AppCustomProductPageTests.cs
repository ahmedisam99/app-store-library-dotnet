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
/// IDs. The request that creates a page leaves out the empty <c>appCustomProductPage</c> of its version.
/// </summary>
public class AppCustomProductPageTests
{
    private const string PageId = "eb2b3606-2fef-4aab-a54e-b2e5547c9bc3";

    private const string VersionId = "372e5398-047b-4793-951b-2935d8578ab2";

    private const string LocalizationId = "736966e2-178b-4e3f-bfb9-474eb19fbd8c";

    [Fact]
    public async Task ListsThePagesOfAnApp()
    {
        var (client, handler) = GetClientWithJson("models.appCustomProductPagesResponse.json");

        var response = await client.ListAppCustomProductPagesForAppAsync(
            "1234567890",
            new AppStoreConnectQuery().Filter("visible", "true", "false").Limit(200),
            TestContext.Current.CancellationToken);

        Assert.Equal(HttpMethod.Get, handler.CapturedRequest!.Method);
        Assert.Equal(
            BaseUrl + "/v1/apps/1234567890/appCustomProductPages?filter[visible]=true,false&limit=200",
            handler.CapturedRequest.RequestUri!.ToString());

        Assert.Equal(2, response.Data.Length);
        Assert.Equal("appCustomProductPages", response.Data[0].Type);
        Assert.Equal(PageId, response.Data[0].Id);
        Assert.Equal("Custom Product Page May 1", response.Data[0].Attributes!.Name);
        Assert.Equal($"https://apps.apple.com/us/app/name/id1234567890?ppid={PageId}", response.Data[0].Attributes!.Url);
        Assert.False(response.Data[0].Attributes!.Visible);
        Assert.True(response.Data[1].Attributes!.Visible);
        Assert.Equal(2, response.Meta!.Paging.Total);
    }

    [Fact]
    public async Task CreatesAPageWithItsFirstVersion()
    {
        var (client, handler) = GetClientWithJson("models.appCustomProductPageCreated.json", HttpStatusCode.Created);

        var response = await client.CreateAppCustomProductPageAsync(
            new AppCustomProductPageCreateRequest
            {
                Data = new AppCustomProductPageCreateRequestData
                {
                    Attributes = new AppCustomProductPageCreateRequestDataAttributes { Name = "Customer Product Page 1" },
                    Relationships = new AppCustomProductPageCreateRequestDataRelationships
                    {
                        App = RelationshipDeclaration.To("apps", "1234567890"),
                        AppStoreVersionTemplate = RelationshipDeclaration.To("appStoreVersions", "3b439e1a-5647-4734-9378-5e0b2b82ccb4"),
                        AppCustomProductPageVersions = RelationshipDeclarationList.To("appCustomProductPageVersions", "${new-appCustomProductPageVersion-id}")
                    }
                },
                Included =
                [
                    new AppCustomProductPageVersionInlineCreate
                    {
                        Id = "${new-appCustomProductPageVersion-id}",
                        Relationships = new AppCustomProductPageVersionInlineCreateRelationships
                        {
                            AppCustomProductPageLocalizations = RelationshipDeclarationList.To("appCustomProductPageLocalizations", "${new-appCustomProductPageLocalization-id}")
                        }
                    },
                    new AppCustomProductPageLocalizationInlineCreate
                    {
                        Id = "${new-appCustomProductPageLocalization-id}",
                        Attributes = new AppCustomProductPageLocalizationInlineCreateAttributes
                        {
                            Locale = "en-US",
                            PromotionalText = "This app will really excite!"
                        }
                    }
                ]
            },
            TestContext.Current.CancellationToken);

        AssertSent(handler, HttpMethod.Post, "/v1/appCustomProductPages", "models.appCustomProductPageCreateRequest.json");
        Assert.Equal(PageId, response.Data.Id);
        Assert.Equal("Customer Product Page 1", response.Data.Attributes!.Name);
        Assert.True(response.Data.Attributes.Visible);

        var versionId = Assert.Single(response.Data.Relationships!["appCustomProductPageVersions"].ToMany()).Id;
        Assert.True(response.TryGetIncluded<AppCustomProductPageVersion>("appCustomProductPageVersions", versionId, out var version));
        Assert.Equal("1", version.Attributes!.Version);

        var localizationId = Assert.Single(version.Relationships!["appCustomProductPageLocalizations"].ToMany()).Id;
        Assert.True(response.TryGetIncluded<AppCustomProductPageLocalization>("appCustomProductPageLocalizations", localizationId, out var localization));
        Assert.Equal("This app will really excite!", localization.Attributes!.PromotionalText);
    }

    [Fact]
    public async Task CreatesAPageFromAnotherOneWithADeepLinkAndPlacements()
    {
        var (client, handler) = GetClientWithBody("""{"data":{"type":"appCustomProductPages","id":"page-2"}}""", HttpStatusCode.Created);

        await client.CreateAppCustomProductPageAsync(
            new AppCustomProductPageCreateRequest
            {
                Data = new AppCustomProductPageCreateRequestData
                {
                    Attributes = new AppCustomProductPageCreateRequestDataAttributes { Name = "Winter hikes" },
                    Relationships = new AppCustomProductPageCreateRequestDataRelationships
                    {
                        App = RelationshipDeclaration.To("apps", "app-1"),
                        CustomProductPageTemplate = RelationshipDeclaration.To("appCustomProductPages", "page-1"),
                        AppCustomProductPageVersions = RelationshipDeclarationList.To("appCustomProductPageVersions", "${version}")
                    }
                },
                Included =
                [
                    new AppCustomProductPageVersionInlineCreate
                    {
                        Id = "${version}",
                        Attributes = new AppCustomProductPageVersionInlineCreateAttributes { DeepLink = "https://example.com/winter" },
                        Relationships = new AppCustomProductPageVersionInlineCreateRelationships
                        {
                            AppCustomProductPage = RelationshipDeclaration.To("appCustomProductPages", "${page}"),
                            AppCustomProductPageLocalizations = RelationshipDeclarationList.To("appCustomProductPageLocalizations", "${localization}")
                        }
                    },
                    new AppCustomProductPageLocalizationInlineCreate
                    {
                        Id = "${localization}",
                        Attributes = new AppCustomProductPageLocalizationInlineCreateAttributes { Locale = "en-US" },
                        Relationships = new AppCustomProductPageLocalizationInlineCreateRelationships
                        {
                            AppCustomProductPageVersion = RelationshipDeclaration.To("appCustomProductPageVersions", "${version}"),
                            Placements = RelationshipDeclarationList.To("appAssetLibraryPlacements", "placement-1")
                        }
                    }
                ]
            },
            TestContext.Current.CancellationToken);

        AssertSentJson(
            handler,
            HttpMethod.Post,
            "/v1/appCustomProductPages",
            """
            {"data":{"type":"appCustomProductPages","attributes":{"name":"Winter hikes"},
            "relationships":{"app":{"data":{"type":"apps","id":"app-1"}},
            "customProductPageTemplate":{"data":{"type":"appCustomProductPages","id":"page-1"}},
            "appCustomProductPageVersions":{"data":[{"type":"appCustomProductPageVersions","id":"${version}"}]}}},
            "included":[{"type":"appCustomProductPageVersions","id":"${version}","attributes":{"deepLink":"https://example.com/winter"},
            "relationships":{"appCustomProductPage":{"data":{"type":"appCustomProductPages","id":"${page}"}},
            "appCustomProductPageLocalizations":{"data":[{"type":"appCustomProductPageLocalizations","id":"${localization}"}]}}},
            {"type":"appCustomProductPageLocalizations","id":"${localization}","attributes":{"locale":"en-US"},
            "relationships":{"appCustomProductPageVersion":{"data":{"type":"appCustomProductPageVersions","id":"${version}"}},
            "placements":{"data":[{"type":"appAssetLibraryPlacements","id":"placement-1"}]}}}]}
            """);
    }

    [Fact]
    public async Task HidesAPage()
    {
        var (client, handler) = GetClientWithJson("models.appCustomProductPageUpdated.json");

        var response = await client.UpdateAppCustomProductPageAsync(
            PageId,
            new AppCustomProductPageUpdateRequest
            {
                Data = new AppCustomProductPageUpdateRequestData
                {
                    Id = PageId,
                    Attributes = new AppCustomProductPageUpdateRequestDataAttributes { Name = "Custom Product Page May 1", Visible = false }
                }
            },
            TestContext.Current.CancellationToken);

        AssertSent(handler, HttpMethod.Patch, $"/v1/appCustomProductPages/{PageId}", "models.appCustomProductPageUpdateRequest.json");
        Assert.Equal("Custom Product Page May 1", response.Data.Attributes!.Name);
        Assert.False(response.Data.Attributes.Visible);
    }

    [Fact]
    public async Task ListsTheVersionsOfAPage()
    {
        var (client, handler) = GetClientWithJson("models.appCustomProductPageVersionsResponse.json");

        var response = await client.ListVersionsForAppCustomProductPageAsync(
            PageId,
            new AppStoreConnectQuery().Filter("state", "PREPARE_FOR_SUBMISSION", "REJECTED"),
            TestContext.Current.CancellationToken);

        Assert.Equal(HttpMethod.Get, handler.CapturedRequest!.Method);
        Assert.Equal(
            BaseUrl + $"/v1/appCustomProductPages/{PageId}/appCustomProductPageVersions?filter[state]=PREPARE_FOR_SUBMISSION,REJECTED",
            handler.CapturedRequest.RequestUri!.ToString());

        var version = Assert.Single(response.Data);
        Assert.Equal("c7eadc0b-48d9-48c4-bdb2-109dd94a793a", version.Id);
        Assert.Equal("1", version.Attributes!.Version);
        Assert.Equal(AppCustomProductPageVersionState.PrepareForSubmission, version.Attributes.State);
        Assert.Null(version.Attributes.DeepLink);
        Assert.Equal(1, response.Meta!.Paging.Total);
    }

    [Fact]
    public async Task CreatesTheNextVersion()
    {
        var (client, handler) = GetClientWithBody(
            """
            {"data":{"type":"appCustomProductPageVersions","id":"version-2","attributes":{"version":"2","state":"PREPARE_FOR_SUBMISSION",
            "deepLink":"https://example.com/winter"}}}
            """,
            HttpStatusCode.Created);

        var response = await client.CreateAppCustomProductPageVersionAsync(
            new AppCustomProductPageVersionCreateRequest
            {
                Data = new AppCustomProductPageVersionCreateRequestData
                {
                    Attributes = new AppCustomProductPageVersionCreateRequestDataAttributes { DeepLink = "https://example.com/winter" },
                    Relationships = new AppCustomProductPageVersionCreateRequestDataRelationships
                    {
                        AppCustomProductPage = RelationshipDeclaration.To("appCustomProductPages", "page-1"),
                        AppCustomProductPageLocalizations = RelationshipDeclarationList.To("appCustomProductPageLocalizations", "localization-1")
                    }
                }
            },
            TestContext.Current.CancellationToken);

        AssertSentJson(
            handler,
            HttpMethod.Post,
            "/v1/appCustomProductPageVersions",
            """
            {"data":{"type":"appCustomProductPageVersions","attributes":{"deepLink":"https://example.com/winter"},
            "relationships":{"appCustomProductPage":{"data":{"type":"appCustomProductPages","id":"page-1"}},
            "appCustomProductPageLocalizations":{"data":[{"type":"appCustomProductPageLocalizations","id":"localization-1"}]}}}}
            """);
        Assert.Equal("version-2", response.Data.Id);
        Assert.Equal("2", response.Data.Attributes!.Version);
        Assert.Equal("https://example.com/winter", response.Data.Attributes.DeepLink);
    }

    [Fact]
    public async Task ChangesTheDeepLinkOfAVersion()
    {
        var (client, handler) = GetClientWithJson("models.appCustomProductPageVersionUpdated.json");

        var response = await client.UpdateAppCustomProductPageVersionAsync(
            VersionId,
            DeepLinkRequest("https://example.com/deeplink"),
            TestContext.Current.CancellationToken);

        AssertSent(handler, HttpMethod.Patch, $"/v1/appCustomProductPageVersions/{VersionId}", "models.appCustomProductPageVersionUpdateRequest.json");
        Assert.Equal("3", response.Data.Attributes!.Version);
        Assert.Equal("https://example.com/deeplink", response.Data.Attributes.DeepLink);
    }

    [Fact]
    public async Task ClearsTheDeepLinkOfAVersion()
    {
        var (client, handler) = GetClientWithBody("""{"data":{"type":"appCustomProductPageVersions","id":"372e5398-047b-4793-951b-2935d8578ab2"}}""");

        await client.UpdateAppCustomProductPageVersionAsync(VersionId, DeepLinkRequest(null), TestContext.Current.CancellationToken);

        AssertSentJson(
            handler,
            HttpMethod.Patch,
            $"/v1/appCustomProductPageVersions/{VersionId}",
            """{"data":{"type":"appCustomProductPageVersions","id":"372e5398-047b-4793-951b-2935d8578ab2","attributes":{"deepLink":null}}}""");
    }

    [Fact]
    public async Task ListsTheLocalizationsOfAVersion()
    {
        var (client, handler) = GetClientWithJson("models.appCustomProductPageLocalizationsResponse.json");

        var response = await client.ListLocalizationsForAppCustomProductPageVersionAsync(
            "6c0df710-d69a-454f-be7c-f5b014788dee",
            new AppStoreConnectQuery().Filter("locale", "en-CA", "en-US", "nl-NL"),
            TestContext.Current.CancellationToken);

        Assert.Equal(HttpMethod.Get, handler.CapturedRequest!.Method);
        Assert.Equal(
            BaseUrl + "/v1/appCustomProductPageVersions/6c0df710-d69a-454f-be7c-f5b014788dee/appCustomProductPageLocalizations?filter[locale]=en-CA,en-US,nl-NL",
            handler.CapturedRequest.RequestUri!.ToString());

        Assert.Equal(3, response.Data.Length);
        Assert.Equal("en-CA", response.Data[0].Attributes!.Locale);
        Assert.Equal("This app will bring you inspiration.", response.Data[0].Attributes!.PromotionalText);
        Assert.Equal(LocalizationId, response.Data[2].Id);
        Assert.Equal(3, response.Meta!.Paging.Total);
    }

    [Fact]
    public async Task AddsALanguage()
    {
        var (client, handler) = GetClientWithJson("models.appCustomProductPageLocalizationCreated.json", HttpStatusCode.Created);

        var response = await client.CreateAppCustomProductPageLocalizationAsync(
            new AppCustomProductPageLocalizationCreateRequest
            {
                Data = new AppCustomProductPageLocalizationCreateRequestData
                {
                    Attributes = new AppCustomProductPageLocalizationCreateRequestDataAttributes
                    {
                        Locale = "en-CA",
                        PromotionalText = "There will be so much fun."
                    },
                    Relationships = new AppCustomProductPageLocalizationCreateRequestDataRelationships
                    {
                        AppCustomProductPageVersion = RelationshipDeclaration.To("appCustomProductPageVersions", "46e3a412-7248-43f8-a6bf-cf445eafa3ef")
                    }
                }
            },
            TestContext.Current.CancellationToken);

        AssertSent(handler, HttpMethod.Post, "/v1/appCustomProductPageLocalizations", "models.appCustomProductPageLocalizationCreateRequest.json");
        Assert.Equal("0ff34f9c-e2f9-4317-a3e5-44e012c2ffbc", response.Data.Id);
        Assert.Equal("en-CA", response.Data.Attributes!.Locale);
        Assert.Equal("There will be so much fun.", response.Data.Attributes.PromotionalText);
    }

    [Fact]
    public async Task AddsALanguageWithPlacements()
    {
        var (client, handler) = GetClientWithBody("""{"data":{"type":"appCustomProductPageLocalizations","id":"localization-1"}}""", HttpStatusCode.Created);

        await client.CreateAppCustomProductPageLocalizationAsync(
            new AppCustomProductPageLocalizationCreateRequest
            {
                Data = new AppCustomProductPageLocalizationCreateRequestData
                {
                    Attributes = new AppCustomProductPageLocalizationCreateRequestDataAttributes { Locale = "ar-SA" },
                    Relationships = new AppCustomProductPageLocalizationCreateRequestDataRelationships
                    {
                        AppCustomProductPageVersion = RelationshipDeclaration.To("appCustomProductPageVersions", "version-1"),
                        Placements = RelationshipDeclarationList.To("appAssetLibraryPlacements", "placement-1")
                    }
                }
            },
            TestContext.Current.CancellationToken);

        AssertSentJson(
            handler,
            HttpMethod.Post,
            "/v1/appCustomProductPageLocalizations",
            """
            {"data":{"type":"appCustomProductPageLocalizations","attributes":{"locale":"ar-SA"},
            "relationships":{"appCustomProductPageVersion":{"data":{"type":"appCustomProductPageVersions","id":"version-1"}},
            "placements":{"data":[{"type":"appAssetLibraryPlacements","id":"placement-1"}]}}}}
            """);
    }

    [Fact]
    public async Task ChangesThePromotionalText()
    {
        var (client, handler) = GetClientWithJson("models.appCustomProductPageLocalizationUpdated.json");

        var response = await client.UpdateAppCustomProductPageLocalizationAsync(
            LocalizationId,
            new AppCustomProductPageLocalizationUpdateRequest
            {
                Data = new AppCustomProductPageLocalizationUpdateRequestData
                {
                    Id = LocalizationId,
                    Attributes = new AppCustomProductPageLocalizationUpdateRequestDataAttributes { PromotionalText = "Ogenblik!" }
                }
            },
            TestContext.Current.CancellationToken);

        AssertSent(handler, HttpMethod.Patch, $"/v1/appCustomProductPageLocalizations/{LocalizationId}", "models.appCustomProductPageLocalizationUpdateRequest.json");
        Assert.Equal("nl-NL", response.Data.Attributes!.Locale);
        Assert.Equal("Ogenblik!", response.Data.Attributes.PromotionalText);
    }

    [Fact]
    public async Task AddsAndRemovesSearchKeywords()
    {
        const string path = "/v1/appCustomProductPageLocalizations/1/relationships/searchKeywords";
        const string body = """{"data":[{"type":"appKeywords","id":"keyword-1"},{"type":"appKeywords","id":"keyword-2"}]}""";

        await AssertLinkage(HttpMethod.Post, path, body, (client, token) => client.AddSearchKeywordsToAppCustomProductPageLocalizationAsync("1", ["keyword-1", "keyword-2"], token));
        await AssertLinkage(HttpMethod.Delete, path, body, (client, token) => client.RemoveSearchKeywordsFromAppCustomProductPageLocalizationAsync("1", ["keyword-1", "keyword-2"], token));
    }

    [Fact]
    public async Task ReadsEveryRouteWithItsQuery()
    {
        var query = new AppStoreConnectQuery().Limit(5);

        await AssertList("/v1/apps/1/relationships/appCustomProductPages", (client, token) => client.ListAppCustomProductPageIdsForAppAsync("1", query, token));
        await AssertList("/v1/appCustomProductPages/1/relationships/appCustomProductPageVersions", (client, token) => client.ListVersionIdsForAppCustomProductPageAsync("1", query, token));
        await AssertList("/v1/appCustomProductPageVersions/1/relationships/appCustomProductPageLocalizations", (client, token) => client.ListLocalizationIdsForAppCustomProductPageVersionAsync("1", query, token));
        await AssertList("/v1/appCustomProductPageLocalizations/1/searchKeywords", (client, token) => client.ListSearchKeywordsForAppCustomProductPageLocalizationAsync("1", query, token));
        await AssertList("/v1/appCustomProductPageLocalizations/1/relationships/searchKeywords", (client, token) => client.ListSearchKeywordIdsForAppCustomProductPageLocalizationAsync("1", query, token));

        await AssertRead("/v1/appCustomProductPages/1?include=appCustomProductPageVersions", (client, token) => client.GetAppCustomProductPageAsync("1", new AppStoreConnectQuery().Include("appCustomProductPageVersions"), token));
        await AssertRead("/v1/appCustomProductPageVersions/1?fields[appCustomProductPageVersions]=state", (client, token) => client.GetAppCustomProductPageVersionAsync("1", new AppStoreConnectQuery().Fields("appCustomProductPageVersions", "state"), token));
        await AssertRead("/v1/appCustomProductPageLocalizations/1?include=searchKeywords", (client, token) => client.GetAppCustomProductPageLocalizationAsync("1", new AppStoreConnectQuery().Include("searchKeywords"), token));
    }

    [Fact]
    public async Task DeletesWithoutABody()
    {
        await AssertDelete("/v1/appCustomProductPages/1", (client, token) => client.DeleteAppCustomProductPageAsync("1", token));
        await AssertDelete("/v1/appCustomProductPageLocalizations/1", (client, token) => client.DeleteAppCustomProductPageLocalizationAsync("1", token));
    }

    private static AppCustomProductPageVersionUpdateRequest DeepLinkRequest(string? deepLink) => new()
    {
        Data = new AppCustomProductPageVersionUpdateRequestData
        {
            Id = VersionId,
            Attributes = new AppCustomProductPageVersionUpdateRequestDataAttributes { DeepLink = deepLink }
        }
    };
}
