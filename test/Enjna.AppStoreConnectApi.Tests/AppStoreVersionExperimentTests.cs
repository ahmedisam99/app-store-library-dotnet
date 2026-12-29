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
/// The fixtures are the example requests and responses in Apple's documentation, with straight
/// quotation marks and made-up app IDs.
/// </summary>
public class AppStoreVersionExperimentTests
{
    private const string ExperimentId = "1a22d9a7-f574-4669-b1ca-1ba88f786c19";

    private const string VersionId = "fb3bb89c-47c3-4cbf-8af7-677fb801c09f";

    [Fact]
    public async Task CreatesAnExperiment()
    {
        var (client, handler) = GetClientWithJson("models.appStoreVersionExperimentCreated.json", HttpStatusCode.Created);

        var response = await client.CreateAppStoreVersionExperimentAsync(ExperimentRequest(), TestContext.Current.CancellationToken);

        AssertSent(handler, HttpMethod.Post, "/v2/appStoreVersionExperiments", "models.appStoreVersionExperimentCreateRequest.json");
        Assert.Equal("appStoreVersionExperiments", response.Data.Type);
        Assert.Equal(ExperimentId, response.Data.Id);

        var experiment = response.Data.Attributes!;
        Assert.Equal("PPO Test 1", experiment.Name);
        Assert.Equal(Platform.Ios, experiment.Platform);
        Assert.Equal(66, experiment.TrafficProportion);
        Assert.Equal(AppStoreVersionExperimentState.PrepareForSubmission, experiment.State);
        Assert.False(experiment.ReviewRequired);
        Assert.Null(experiment.StartDate);
        Assert.Null(experiment.EndDate);
    }

    [Fact]
    public async Task ChangesAnExperiment()
    {
        var (client, handler) = GetClientWithJson("models.appStoreVersionExperimentUpdated.json");

        var response = await client.UpdateAppStoreVersionExperimentAsync(
            ExperimentId,
            new AppStoreVersionExperimentV2UpdateRequest
            {
                Data = new AppStoreVersionExperimentV2UpdateRequestData
                {
                    Id = ExperimentId,
                    Attributes = new AppStoreVersionExperimentV2UpdateRequestDataAttributes { Name = "PPO Test 1", TrafficProportion = 50 }
                }
            },
            TestContext.Current.CancellationToken);

        AssertSent(handler, HttpMethod.Patch, $"/v2/appStoreVersionExperiments/{ExperimentId}", "models.appStoreVersionExperimentUpdateRequest.json");
        Assert.Equal(50, response.Data.Attributes!.TrafficProportion);
        Assert.True(response.Data.Attributes.ReviewRequired);
    }

    [Fact]
    public async Task StartsAnExperiment()
    {
        var (client, handler) = GetClientWithBody(
            """
            {"data":{"type":"appStoreVersionExperiments","id":"experiment-1","attributes":{"state":"APPROVED",
            "startDate":"2026-12-01T10:00:00-08:00","endDate":"2027-03-01T10:00:00-08:00"}}}
            """);

        var response = await client.UpdateAppStoreVersionExperimentAsync(
            "experiment-1",
            new AppStoreVersionExperimentV2UpdateRequest
            {
                Data = new AppStoreVersionExperimentV2UpdateRequestData
                {
                    Id = "experiment-1",
                    Attributes = new AppStoreVersionExperimentV2UpdateRequestDataAttributes { Started = true }
                }
            },
            TestContext.Current.CancellationToken);

        AssertSentJson(
            handler,
            HttpMethod.Patch,
            "/v2/appStoreVersionExperiments/experiment-1",
            """{"data":{"type":"appStoreVersionExperiments","id":"experiment-1","attributes":{"started":true}}}""");
        Assert.Equal(AppStoreVersionExperimentState.Approved, response.Data.Attributes!.State);
        Assert.Equal(DateTimeOffset.Parse("2026-12-01T10:00:00-08:00"), response.Data.Attributes.StartDate);
        Assert.Equal(DateTimeOffset.Parse("2027-03-01T10:00:00-08:00"), response.Data.Attributes.EndDate);
    }

    [Fact]
    public async Task ListsTheExperimentsOfAVersion()
    {
        var (client, handler) = GetClientWithJson("models.appStoreVersionExperimentsResponse.json");

        var response = await client.ListAppStoreVersionExperimentsForAppStoreVersionAsync(
            VersionId,
            new AppStoreConnectQuery().Filter("state", "READY_FOR_REVIEW"),
            TestContext.Current.CancellationToken);

        Assert.Equal(HttpMethod.Get, handler.CapturedRequest!.Method);
        Assert.Equal(
            BaseUrl + $"/v1/appStoreVersions/{VersionId}/appStoreVersionExperimentsV2?filter[state]=READY_FOR_REVIEW",
            handler.CapturedRequest.RequestUri!.ToString());

        var experiment = Assert.Single(response.Data);
        Assert.Equal(ExperimentId, experiment.Id);
        Assert.Equal(AppStoreVersionExperimentState.ReadyForReview, experiment.Attributes!.State);
        Assert.Equal(1, response.Meta!.Paging.Total);
    }

    [Fact]
    public async Task ListsTheTreatmentsOfAnExperiment()
    {
        var (client, handler) = GetClientWithJson("models.appStoreVersionExperimentTreatmentsResponse.json");

        var response = await client.ListTreatmentsForAppStoreVersionExperimentAsync(
            ExperimentId,
            new AppStoreConnectQuery().Limit(200),
            TestContext.Current.CancellationToken);

        Assert.Equal(HttpMethod.Get, handler.CapturedRequest!.Method);
        Assert.Equal(
            BaseUrl + $"/v2/appStoreVersionExperiments/{ExperimentId}/appStoreVersionExperimentTreatments?limit=200",
            handler.CapturedRequest.RequestUri!.ToString());

        Assert.Equal(2, response.Data.Length);
        Assert.Equal("appStoreVersionExperimentTreatments", response.Data[0].Type);
        Assert.Equal("0af1be11-a7d9-4e94-aef5-f8ea12bc3be7", response.Data[0].Id);
        Assert.Equal("Treatment Bravo", response.Data[0].Attributes!.Name);
        Assert.Null(response.Data[0].Attributes!.AppIcon);
        Assert.Null(response.Data[0].Attributes!.AppIconName);
        Assert.Null(response.Data[0].Attributes!.PromotedDate);
        Assert.Equal("Treatment Alpha", response.Data[1].Attributes!.Name);
    }

    [Fact]
    public async Task AddsATreatmentWithAnIcon()
    {
        var (client, handler) = GetClientWithBody(
            """
            {"data":{"type":"appStoreVersionExperimentTreatments","id":"treatment-1","attributes":{"name":"Snow","appIconName":"SnowIcon",
            "appIcon":{"templateUrl":"https://example.com/{w}x{h}bb.{f}","width":1024,"height":1024},"promotedDate":"2026-12-20T09:00:00-08:00"}}}
            """,
            HttpStatusCode.Created);

        var response = await client.CreateAppStoreVersionExperimentTreatmentAsync(
            new AppStoreVersionExperimentTreatmentCreateRequest
            {
                Data = new AppStoreVersionExperimentTreatmentCreateRequestData
                {
                    Attributes = new AppStoreVersionExperimentTreatmentCreateRequestDataAttributes { Name = "Snow", AppIconName = "SnowIcon" },
                    Relationships = new AppStoreVersionExperimentTreatmentCreateRequestDataRelationships
                    {
                        AppStoreVersionExperimentV2 = RelationshipDeclaration.To("appStoreVersionExperiments", "experiment-1")
                    }
                }
            },
            TestContext.Current.CancellationToken);

        AssertSentJson(
            handler,
            HttpMethod.Post,
            "/v1/appStoreVersionExperimentTreatments",
            """
            {"data":{"type":"appStoreVersionExperimentTreatments","attributes":{"name":"Snow","appIconName":"SnowIcon"},
            "relationships":{"appStoreVersionExperimentV2":{"data":{"type":"appStoreVersionExperiments","id":"experiment-1"}}}}}
            """);
        Assert.Equal("treatment-1", response.Data.Id);
        Assert.Equal("SnowIcon", response.Data.Attributes!.AppIconName);
        Assert.Equal("https://example.com/{w}x{h}bb.{f}", response.Data.Attributes.AppIcon!.TemplateUrl);
        Assert.Equal(1024, response.Data.Attributes.AppIcon.Width);
        Assert.Equal(DateTimeOffset.Parse("2026-12-20T09:00:00-08:00"), response.Data.Attributes.PromotedDate);
    }

    [Fact]
    public async Task RenamesATreatmentAndClearsItsIcon()
    {
        var (client, handler) = GetClientWithBody(
            """{"data":{"type":"appStoreVersionExperimentTreatments","id":"treatment-1","attributes":{"name":"Snow first","appIconName":null}}}""");

        var response = await client.UpdateAppStoreVersionExperimentTreatmentAsync(
            "treatment-1",
            new AppStoreVersionExperimentTreatmentUpdateRequest
            {
                Data = new AppStoreVersionExperimentTreatmentUpdateRequestData
                {
                    Id = "treatment-1",
                    Attributes = new AppStoreVersionExperimentTreatmentUpdateRequestDataAttributes { Name = "Snow first", AppIconName = null }
                }
            },
            TestContext.Current.CancellationToken);

        AssertSentJson(
            handler,
            HttpMethod.Patch,
            "/v1/appStoreVersionExperimentTreatments/treatment-1",
            """
            {"data":{"type":"appStoreVersionExperimentTreatments","id":"treatment-1",
            "attributes":{"name":"Snow first","appIconName":null}}}
            """);
        Assert.Equal("Snow first", response.Data.Attributes!.Name);
        Assert.Null(response.Data.Attributes.AppIconName);
    }

    [Fact]
    public async Task AddsALanguageToATreatment()
    {
        var (client, handler) = GetClientWithBody(
            """{"data":{"type":"appStoreVersionExperimentTreatmentLocalizations","id":"localization-1","attributes":{"locale":"en-US"}}}""",
            HttpStatusCode.Created);

        var response = await client.CreateAppStoreVersionExperimentTreatmentLocalizationAsync(
            new AppStoreVersionExperimentTreatmentLocalizationCreateRequest
            {
                Data = new AppStoreVersionExperimentTreatmentLocalizationCreateRequestData
                {
                    Attributes = new AppStoreVersionExperimentTreatmentLocalizationCreateRequestDataAttributes { Locale = "en-US" },
                    Relationships = new AppStoreVersionExperimentTreatmentLocalizationCreateRequestDataRelationships
                    {
                        AppStoreVersionExperimentTreatment = RelationshipDeclaration.To("appStoreVersionExperimentTreatments", "treatment-1"),
                        Placements = RelationshipDeclarationList.To("appAssetLibraryPlacements", "placement-1")
                    }
                }
            },
            TestContext.Current.CancellationToken);

        AssertSentJson(
            handler,
            HttpMethod.Post,
            "/v1/appStoreVersionExperimentTreatmentLocalizations",
            """
            {"data":{"type":"appStoreVersionExperimentTreatmentLocalizations","attributes":{"locale":"en-US"},
            "relationships":{"appStoreVersionExperimentTreatment":{"data":{"type":"appStoreVersionExperimentTreatments","id":"treatment-1"}},
            "placements":{"data":[{"type":"appAssetLibraryPlacements","id":"placement-1"}]}}}}
            """);
        Assert.Equal("localization-1", response.Data.Id);
        Assert.Equal("en-US", response.Data.Attributes!.Locale);
    }

    [Fact]
    public async Task AppliesATreatment()
    {
        var (client, handler) = GetClientWithBody("""{"data":{"type":"appStoreVersionPromotions","id":"promotion-1"}}""", HttpStatusCode.Created);

        var response = await client.CreateAppStoreVersionPromotionAsync(
            new AppStoreVersionPromotionCreateRequest
            {
                Data = new AppStoreVersionPromotionCreateRequestData
                {
                    Relationships = new AppStoreVersionPromotionCreateRequestDataRelationships
                    {
                        AppStoreVersion = RelationshipDeclaration.To("appStoreVersions", "version-1"),
                        AppStoreVersionExperimentTreatment = RelationshipDeclaration.To("appStoreVersionExperimentTreatments", "treatment-1")
                    }
                }
            },
            TestContext.Current.CancellationToken);

        AssertSentJson(
            handler,
            HttpMethod.Post,
            "/v1/appStoreVersionPromotions",
            """
            {"data":{"type":"appStoreVersionPromotions","relationships":{"appStoreVersion":{"data":{"type":"appStoreVersions","id":"version-1"}},
            "appStoreVersionExperimentTreatment":{"data":{"type":"appStoreVersionExperimentTreatments","id":"treatment-1"}}}}}
            """);
        Assert.Equal("appStoreVersionPromotions", response.Data.Type);
        Assert.Equal("promotion-1", response.Data.Id);
    }

    [Fact]
    public async Task ReadsEveryRouteWithItsQuery()
    {
        var query = new AppStoreConnectQuery().Limit(5);

        await AssertList("/v1/apps/1/appStoreVersionExperimentsV2", (client, token) => client.ListAppStoreVersionExperimentsForAppAsync("1", query, token));
        await AssertList("/v1/apps/1/relationships/appStoreVersionExperimentsV2", (client, token) => client.ListAppStoreVersionExperimentIdsForAppAsync("1", query, token));
        await AssertList("/v1/appStoreVersions/1/relationships/appStoreVersionExperimentsV2", (client, token) => client.ListAppStoreVersionExperimentIdsForAppStoreVersionAsync("1", query, token));
        await AssertList("/v2/appStoreVersionExperiments/1/relationships/appStoreVersionExperimentTreatments", (client, token) => client.ListTreatmentIdsForAppStoreVersionExperimentAsync("1", query, token));
        await AssertList("/v1/appStoreVersionExperimentTreatments/1/appStoreVersionExperimentTreatmentLocalizations", (client, token) => client.ListLocalizationsForAppStoreVersionExperimentTreatmentAsync("1", query, token));
        await AssertList("/v1/appStoreVersionExperimentTreatments/1/relationships/appStoreVersionExperimentTreatmentLocalizations", (client, token) => client.ListLocalizationIdsForAppStoreVersionExperimentTreatmentAsync("1", query, token));

        await AssertRead("/v2/appStoreVersionExperiments/1?include=controlVersions", (client, token) => client.GetAppStoreVersionExperimentAsync("1", new AppStoreConnectQuery().Include("controlVersions"), token));
        await AssertRead("/v1/appStoreVersionExperimentTreatments/1?fields[appStoreVersionExperimentTreatments]=name", (client, token) => client.GetAppStoreVersionExperimentTreatmentAsync("1", new AppStoreConnectQuery().Fields("appStoreVersionExperimentTreatments", "name"), token));
        await AssertRead("/v1/appStoreVersionExperimentTreatmentLocalizations/1?include=placements", (client, token) => client.GetAppStoreVersionExperimentTreatmentLocalizationAsync("1", new AppStoreConnectQuery().Include("placements"), token));
    }

    [Fact]
    public async Task DeletesWithoutABody()
    {
        await AssertDelete("/v2/appStoreVersionExperiments/1", (client, token) => client.DeleteAppStoreVersionExperimentAsync("1", token));
        await AssertDelete("/v1/appStoreVersionExperimentTreatments/1", (client, token) => client.DeleteAppStoreVersionExperimentTreatmentAsync("1", token));
        await AssertDelete("/v1/appStoreVersionExperimentTreatmentLocalizations/1", (client, token) => client.DeleteAppStoreVersionExperimentTreatmentLocalizationAsync("1", token));
    }

    private static AppStoreVersionExperimentV2CreateRequest ExperimentRequest() => new()
    {
        Data = new AppStoreVersionExperimentV2CreateRequestData
        {
            Attributes = new AppStoreVersionExperimentV2CreateRequestDataAttributes
            {
                Name = "PPO Test 1",
                Platform = Platform.Ios,
                TrafficProportion = 66
            },
            Relationships = new AppStoreVersionExperimentV2CreateRequestDataRelationships
            {
                App = RelationshipDeclaration.To("apps", "1234567890")
            }
        }
    };
}
