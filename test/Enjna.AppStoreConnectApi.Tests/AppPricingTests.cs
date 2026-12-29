using System;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using Enjna.AppStoreConnectApi.Models;
using Xunit;
using static Enjna.AppStoreConnectApi.Tests.TestUtilities;

namespace Enjna.AppStoreConnectApi.Tests;

public class AppPricingTests
{
    private const string AppId = "1234567890";

    private const string CanadianPricePointId = "eyJzIjoiMTIzNDU2Nzg5MCIsInQiOiJDQU4iLCJwIjoiMTAwMDEifQ";

    [Fact]
    public async Task ListsApplesExampleOfPricePoints()
    {
        var (client, handler) = GetClientWithJson("models.appPricePointsResponse.json");

        var response = await client.ListPricePointsForAppAsync(
            AppId,
            new AppStoreConnectQuery().Filter("territory", "USA", "CAN").Include("territory").Limit(5),
            TestContext.Current.CancellationToken);

        Assert.Equal(HttpMethod.Get, handler.CapturedRequest!.Method);
        Assert.Equal(
            BaseUrl + "/v1/apps/1234567890/appPricePoints?filter[territory]=USA,CAN&include=territory&limit=5",
            handler.CapturedRequest.RequestUri!.ToString());

        Assert.Equal("appPricePoints", response.Data[0].Type);
        Assert.Equal("0.0", response.Data[0].Attributes!.CustomerPrice);

        var pricePoint = response.Data[1];
        Assert.Equal(CanadianPricePointId, pricePoint.Id);
        Assert.Equal("1.39", pricePoint.Attributes!.CustomerPrice);
        Assert.Equal("0.97", pricePoint.Attributes.Proceeds);
        Assert.Equal("CAN", pricePoint.Relationships!["territory"].ToOne()!.Id);
        Assert.True(response.TryGetIncluded<Territory>("territories", "CAN", out var territory));
        Assert.Equal("CAD", territory.Attributes!.Currency);
    }

    [Fact]
    public async Task ReadsApplesExampleOfAPricePoint()
    {
        var (client, handler) = GetClientWithJson("models.appPricePointResponse.json");

        var response = await client.GetAppPricePointAsync(
            CanadianPricePointId,
            new AppStoreConnectQuery().Include("territory"),
            TestContext.Current.CancellationToken);

        Assert.Equal(HttpMethod.Get, handler.CapturedRequest!.Method);
        Assert.Equal(BaseUrl + "/v3/appPricePoints/" + CanadianPricePointId + "?include=territory", handler.CapturedRequest.RequestUri!.ToString());
        Assert.Equal(CanadianPricePointId, response.Data.Id);
        Assert.Equal("1.39", response.Data.Attributes!.CustomerPrice);
        Assert.Equal("0.97", response.Data.Attributes.Proceeds);
    }

    [Fact]
    public async Task ReadsApplesExampleOfAPriceSchedule()
    {
        var (client, handler) = GetClientWithJson("models.appPriceScheduleResponse.json");

        var response = await client.GetPriceScheduleForAppAsync(
            AppId,
            new AppStoreConnectQuery().Include("baseTerritory"),
            TestContext.Current.CancellationToken);

        Assert.Equal(HttpMethod.Get, handler.CapturedRequest!.Method);
        Assert.Equal(BaseUrl + "/v1/apps/1234567890/appPriceSchedule?include=baseTerritory", handler.CapturedRequest.RequestUri!.ToString());
        Assert.Equal("appPriceSchedules", response.Data.Type);
        Assert.Equal(AppId, response.Data.Id);
        Assert.EndsWith("/automaticPrices", response.Data.Relationships!["automaticPrices"].Links!.Related);
    }

    [Fact]
    public async Task ListsApplesExampleOfManualPrices()
    {
        var (client, handler) = GetClientWithJson("models.appPricesManualResponse.json");

        var response = await client.ListManualPricesForAppPriceScheduleAsync(
            AppId,
            new AppStoreConnectQuery().Include("appPricePoint", "territory").Limit(200),
            TestContext.Current.CancellationToken);

        Assert.Equal(HttpMethod.Get, handler.CapturedRequest!.Method);
        Assert.Equal(
            BaseUrl + "/v1/appPriceSchedules/1234567890/manualPrices?include=appPricePoint,territory&limit=200",
            handler.CapturedRequest.RequestUri!.ToString());

        Assert.Equal("appPrices", response.Data[0].Type);
        Assert.Null(response.Data[0].Attributes!.EndDate);

        var price = response.Data[1];
        Assert.True(price.Attributes!.Manual);
        Assert.Null(price.Attributes.StartDate);
        Assert.Equal(new DateOnly(2023, 2, 28), price.Attributes.EndDate);
        Assert.Equal("USA", price.Relationships!["territory"].ToOne()!.Id);
        Assert.True(response.TryGetIncluded<AppPricePointV3>("appPricePoints", price.Relationships["appPricePoint"].ToOne()!.Id, out var pricePoint));
        Assert.Equal("0.89", pricePoint.Attributes!.CustomerPrice);
    }

    [Fact]
    public async Task ListsApplesExampleOfAutomaticPrices()
    {
        var (client, handler) = GetClientWithJson("models.appPricesAutomaticResponse.json");

        var response = await client.ListAutomaticPricesForAppPriceScheduleAsync(
            AppId,
            new AppStoreConnectQuery().Filter("territory", "AFG", "AGO"),
            TestContext.Current.CancellationToken);

        Assert.Equal(HttpMethod.Get, handler.CapturedRequest!.Method);
        Assert.Equal(BaseUrl + "/v1/appPriceSchedules/1234567890/automaticPrices?filter[territory]=AFG,AGO", handler.CapturedRequest.RequestUri!.ToString());
        Assert.Equal(2, response.Data.Length);
        Assert.False(response.Data[0].Attributes!.Manual);
        Assert.Equal(new DateOnly(2023, 2, 28), response.Data[0].Attributes!.StartDate);
    }

    [Fact]
    public async Task ReadsApplesExampleOfABaseTerritory()
    {
        var (client, handler) = GetClientWithJson("models.appPriceScheduleBaseTerritoryResponse.json");

        var response = await client.GetBaseTerritoryForAppPriceScheduleAsync(
            AppId,
            new AppStoreConnectQuery().Fields("territories", "currency"),
            TestContext.Current.CancellationToken);

        Assert.Equal(HttpMethod.Get, handler.CapturedRequest!.Method);
        Assert.Equal(BaseUrl + "/v1/appPriceSchedules/1234567890/baseTerritory?fields[territories]=currency", handler.CapturedRequest.RequestUri!.ToString());
        Assert.Equal("CAN", response.Data.Id);
        Assert.Equal("CAD", response.Data.Attributes!.Currency);
    }

    [Fact]
    public async Task SetsThePriceScheduleOfApplesExample()
    {
        var (client, handler) = GetClientWithJson("models.appPriceScheduleResponse.json", HttpStatusCode.Created);
        var change = new DateOnly(2023, 3, 11);

        var response = await client.CreateAppPriceScheduleAsync(
            new AppPriceScheduleCreateRequest
            {
                Data = new AppPriceScheduleCreateRequestData
                {
                    Relationships = new AppPriceScheduleCreateRequestDataRelationships
                    {
                        App = RelationshipDeclaration.To("apps", AppId),
                        ManualPrices = RelationshipDeclarationList.To("appPrices", "${newprice-0}", "${newprice-1}", "${newprice-2}", "${newprice-3}"),
                        BaseTerritory = RelationshipDeclaration.To("territories", "CAN")
                    }
                },
                Included =
                [
                    Price("${newprice-0}", "eyJzIjoiMTIzNDU2Nzg5MCIsInQiOiJBTEIiLCJwIjoiMTAwMTQifQ", null, change),
                    Price("${newprice-1}", "eyJzIjoiMTIzNDU2Nzg5MCIsInQiOiJBUkciLCJwIjoiMTAwMzQifQ", null, change),
                    Price("${newprice-2}", "eyJzIjoiMTIzNDU2Nzg5MCIsInQiOiJDQU4iLCJwIjoiMTAwMDcifQ", null, change),
                    Price("${newprice-3}", "eyJzIjoiMTIzNDU2Nzg5MCIsInQiOiJDQU4iLCJwIjoiMTAwMTAifQ", change, null)
                ]
            },
            TestContext.Current.CancellationToken);

        AssertSent(handler, HttpMethod.Post, "/v1/appPriceSchedules", "models.appPriceScheduleCreateRequest.json");
        Assert.Equal(AppId, response.Data.Id);
    }

    [Fact]
    public async Task SendsATerritoryBesideAPrice()
    {
        var (client, handler) = GetClientWithJson("models.appPriceScheduleResponse.json", HttpStatusCode.Created);

        await client.CreateAppPriceScheduleAsync(
            new AppPriceScheduleCreateRequest
            {
                Data = new AppPriceScheduleCreateRequestData
                {
                    Relationships = new AppPriceScheduleCreateRequestDataRelationships
                    {
                        App = RelationshipDeclaration.To("apps", AppId),
                        ManualPrices = RelationshipDeclarationList.To("appPrices", "${price1}"),
                        BaseTerritory = RelationshipDeclaration.To("territories", "CAN")
                    }
                },
                Included = [Price("${price1}", CanadianPricePointId, null, null), new TerritoryInlineCreate { Id = "CAN" }]
            },
            TestContext.Current.CancellationToken);

        AssertSentJson(
            handler,
            HttpMethod.Post,
            "/v1/appPriceSchedules",
            """
            {"data":{"type":"appPriceSchedules","relationships":{"app":{"data":{"type":"apps","id":"1234567890"}},
            "manualPrices":{"data":[{"type":"appPrices","id":"${price1}"}]},"baseTerritory":{"data":{"type":"territories","id":"CAN"}}}},
            "included":[{"type":"appPrices","id":"${price1}","attributes":{"startDate":null,"endDate":null},"relationships":{"appPricePoint":{"data":
            {"type":"appPricePoints","id":"eyJzIjoiMTIzNDU2Nzg5MCIsInQiOiJDQU4iLCJwIjoiMTAwMDEifQ"}}}},{"type":"territories","id":"CAN"}]}
            """);
    }

    [Fact]
    public async Task ReadsEveryRouteWithItsQuery()
    {
        var query = new AppStoreConnectQuery().Limit(5);

        await AssertList("/v1/apps/1/relationships/appPricePoints", (client, token) => client.ListPricePointIdsForAppAsync("1", query, token));
        await AssertList("/v3/appPricePoints/1/equalizations", (client, token) => client.ListEqualizationsForAppPricePointAsync("1", query, token));
        await AssertList("/v3/appPricePoints/1/relationships/equalizations", (client, token) => client.ListEqualizationIdsForAppPricePointAsync("1", query, token));
        await AssertList("/v1/appPriceSchedules/1/relationships/manualPrices", (client, token) => client.ListManualPriceIdsForAppPriceScheduleAsync("1", query, token));
        await AssertList("/v1/appPriceSchedules/1/relationships/automaticPrices", (client, token) => client.ListAutomaticPriceIdsForAppPriceScheduleAsync("1", query, token));

        await AssertRead("/v1/apps/1/relationships/appPriceSchedule", (client, token) => client.GetPriceScheduleIdForAppAsync("1", token));
        await AssertRead("/v1/appPriceSchedules/1?include=manualPrices", (client, token) => client.GetAppPriceScheduleAsync("1", new AppStoreConnectQuery().Include("manualPrices"), token));
        await AssertRead("/v1/appPriceSchedules/1/relationships/baseTerritory", (client, token) => client.GetBaseTerritoryIdForAppPriceScheduleAsync("1", token));
    }

    private static AppPriceV2InlineCreate Price(string id, string pricePointId, DateOnly? startDate, DateOnly? endDate)
    {
        return new AppPriceV2InlineCreate
        {
            Id = id,
            Attributes = new AppPriceV2InlineCreateAttributes { StartDate = startDate, EndDate = endDate },
            Relationships = new AppPriceV2InlineCreateRelationships
            {
                AppPricePoint = RelationshipDeclaration.To("appPricePoints", pricePointId)
            }
        };
    }
}
