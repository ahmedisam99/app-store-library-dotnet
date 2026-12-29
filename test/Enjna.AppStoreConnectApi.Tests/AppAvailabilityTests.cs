using System;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using Enjna.AppStoreConnectApi.Models;
using Enjna.AppStoreConnectApi.Models.Enums;
using Xunit;
using static Enjna.AppStoreConnectApi.Tests.TestUtilities;

namespace Enjna.AppStoreConnectApi.Tests;

public class AppAvailabilityTests
{
    [Fact]
    public async Task CreatesAnAvailabilityWithAPreOrder()
    {
        var (client, handler) = GetClientWithBody(
            """{"data":{"type":"appAvailabilities","id":"availability-1","attributes":{"availableInNewTerritories":true}}}""",
            HttpStatusCode.Created);

        var response = await client.CreateAppAvailabilityAsync(
            new AppAvailabilityV2CreateRequest
            {
                Data = new AppAvailabilityV2CreateRequestData
                {
                    Attributes = new AppAvailabilityV2CreateRequestDataAttributes { AvailableInNewTerritories = true },
                    Relationships = new AppAvailabilityV2CreateRequestDataRelationships
                    {
                        App = RelationshipDeclaration.To("apps", "1234567890"),
                        TerritoryAvailabilities = RelationshipDeclarationList.To("territoryAvailabilities", "${USA}", "${CHN}")
                    }
                },
                Included =
                [
                    new TerritoryAvailabilityInlineCreate
                    {
                        Id = "${USA}",
                        Attributes = new TerritoryAvailabilityInlineCreateAttributes
                        {
                            Available = true,
                            PreOrderEnabled = true,
                            ReleaseDate = new DateOnly(2027, 3, 1)
                        },
                        Relationships = new TerritoryAvailabilityInlineCreateRelationships
                        {
                            Territory = RelationshipDeclaration.To("territories", "USA")
                        }
                    },
                    new TerritoryAvailabilityInlineCreate
                    {
                        Id = "${CHN}",
                        Attributes = new TerritoryAvailabilityInlineCreateAttributes { Available = false },
                        Relationships = new TerritoryAvailabilityInlineCreateRelationships
                        {
                            Territory = RelationshipDeclaration.To("territories", "CHN")
                        }
                    }
                ]
            },
            TestContext.Current.CancellationToken);

        AssertSentJson(
            handler,
            HttpMethod.Post,
            "/v2/appAvailabilities",
            """
            {"data":{"type":"appAvailabilities","attributes":{"availableInNewTerritories":true},"relationships":{
            "app":{"data":{"type":"apps","id":"1234567890"}},
            "territoryAvailabilities":{"data":[{"type":"territoryAvailabilities","id":"${USA}"},{"type":"territoryAvailabilities","id":"${CHN}"}]}}},
            "included":[{"type":"territoryAvailabilities","id":"${USA}","attributes":{"available":true,"releaseDate":"2027-03-01","preOrderEnabled":true},
            "relationships":{"territory":{"data":{"type":"territories","id":"USA"}}}},
            {"type":"territoryAvailabilities","id":"${CHN}","attributes":{"available":false},
            "relationships":{"territory":{"data":{"type":"territories","id":"CHN"}}}}]}
            """);
        Assert.Equal("availability-1", response.Data.Id);
        Assert.True(response.Data.Attributes!.AvailableInNewTerritories);
    }

    [Fact]
    public async Task ListsTheAvailabilityInEachTerritory()
    {
        var (client, handler) = GetClientWithBody(
            """
            {"data":[{"type":"territoryAvailabilities","id":"usa-1","attributes":{"available":true,"releaseDate":"2027-03-01","preOrderEnabled":true,
            "preOrderPublishDate":"2026-12-01","contentStatuses":["AVAILABLE_FOR_PREORDER"]},
            "relationships":{"territory":{"data":{"type":"territories","id":"USA"}}}},
            {"type":"territoryAvailabilities","id":"chn-1","attributes":{"available":true,"releaseDate":null,"preOrderEnabled":false,
            "preOrderPublishDate":null,"contentStatuses":["MISSING_GRN","CANNOT_SELL_FREQUENT_WITHOUT_GRAC","SOMETHING_NEW"]},
            "relationships":{"territory":{"data":{"type":"territories","id":"CHN"}}}}]}
            """);

        var response = await client.ListTerritoryAvailabilitiesForAppAvailabilityAsync(
            "availability-1",
            new AppStoreConnectQuery().Include("territory").Limit(200),
            TestContext.Current.CancellationToken);

        Assert.Equal(HttpMethod.Get, handler.CapturedRequest!.Method);
        Assert.Equal(
            BaseUrl + "/v2/appAvailabilities/availability-1/territoryAvailabilities?include=territory&limit=200",
            handler.CapturedRequest.RequestUri!.ToString());

        var preOrder = response.Data[0].Attributes!;
        Assert.True(preOrder.Available);
        Assert.True(preOrder.PreOrderEnabled);
        Assert.Equal(new DateOnly(2027, 3, 1), preOrder.ReleaseDate);
        Assert.Equal(new DateOnly(2026, 12, 1), preOrder.PreOrderPublishDate);
        Assert.Equal([TerritoryAvailabilityContentStatus.AvailableForPreorder], preOrder.ContentStatuses!);
        Assert.Equal("USA", response.Data[0].Relationships!["territory"].ToOne()!.Id);

        Assert.Null(response.Data[1].Attributes!.ReleaseDate);
        Assert.Equal(
            [
                TerritoryAvailabilityContentStatus.MissingGrn,
                TerritoryAvailabilityContentStatus.CannotSellFrequentWithoutGrac,
                TerritoryAvailabilityContentStatus._Unmapped
            ],
            response.Data[1].Attributes!.ContentStatuses!);
    }

    [Fact]
    public async Task ChangesTheAvailabilityInOneTerritory()
    {
        var (client, handler) = GetClientWithBody(
            """{"data":{"type":"territoryAvailabilities","id":"usa-1","attributes":{"available":true,"releaseDate":"2027-04-01","preOrderEnabled":true}}}""");

        var response = await client.UpdateTerritoryAvailabilityAsync(
            "usa-1",
            new TerritoryAvailabilityUpdateRequest
            {
                Data = new TerritoryAvailabilityUpdateRequestData
                {
                    Id = "usa-1",
                    Attributes = new TerritoryAvailabilityUpdateRequestDataAttributes
                    {
                        Available = true,
                        ReleaseDate = new DateOnly(2027, 4, 1),
                        PreOrderEnabled = true
                    }
                }
            },
            TestContext.Current.CancellationToken);

        AssertSentJson(
            handler,
            HttpMethod.Patch,
            "/v1/territoryAvailabilities/usa-1",
            """
            {"data":{"type":"territoryAvailabilities","id":"usa-1",
            "attributes":{"available":true,"releaseDate":"2027-04-01","preOrderEnabled":true}}}
            """);
        Assert.Equal(new DateOnly(2027, 4, 1), response.Data.Attributes!.ReleaseDate);
    }

    [Fact]
    public async Task EndsAPreOrder()
    {
        var (client, handler) = GetClientWithBody(
            """{"data":{"type":"endAppAvailabilityPreOrders","id":"end-1"}}""",
            HttpStatusCode.Created);

        var response = await client.CreateEndAppAvailabilityPreOrderAsync(
            new EndAppAvailabilityPreOrderCreateRequest
            {
                Data = new EndAppAvailabilityPreOrderCreateRequestData
                {
                    Relationships = new EndAppAvailabilityPreOrderCreateRequestDataRelationships
                    {
                        TerritoryAvailabilities = RelationshipDeclarationList.To("territoryAvailabilities", "usa-1", "can-1")
                    }
                }
            },
            TestContext.Current.CancellationToken);

        AssertSentJson(
            handler,
            HttpMethod.Post,
            "/v1/endAppAvailabilityPreOrders",
            """
            {"data":{"type":"endAppAvailabilityPreOrders","relationships":{"territoryAvailabilities":{"data":[
            {"type":"territoryAvailabilities","id":"usa-1"},{"type":"territoryAvailabilities","id":"can-1"}]}}}}
            """);
        Assert.Equal("end-1", response.Data.Id);
    }

    [Fact]
    public async Task ReadsEveryRouteWithItsQuery()
    {
        var query = new AppStoreConnectQuery().Include("territoryAvailabilities");

        await AssertRead("/v1/apps/1/appAvailabilityV2?include=territoryAvailabilities", (client, token) => client.GetAvailabilityForAppAsync("1", query, token));
        await AssertRead("/v1/apps/1/relationships/appAvailabilityV2", (client, token) => client.GetAvailabilityIdForAppAsync("1", token));
        await AssertRead("/v2/appAvailabilities/1?include=territoryAvailabilities", (client, token) => client.GetAppAvailabilityAsync("1", query, token));
        await AssertList("/v2/appAvailabilities/1/relationships/territoryAvailabilities", (client, token) => client.ListTerritoryAvailabilityIdsForAppAvailabilityAsync("1", new AppStoreConnectQuery().Limit(5), token));
    }
}
