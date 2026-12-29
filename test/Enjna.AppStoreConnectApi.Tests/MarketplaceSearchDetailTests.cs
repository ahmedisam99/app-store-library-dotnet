using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using Enjna.AppStoreConnectApi.Models;
using Xunit;
using static Enjna.AppStoreConnectApi.Tests.TestUtilities;

namespace Enjna.AppStoreConnectApi.Tests;

/// <summary>
/// The bodies are the examples in Apple's reference for these endpoints.
/// </summary>
public class MarketplaceSearchDetailTests
{
    private const string SearchDetailId = "cfcfc44f-8291-4b75-84f0-4d9a55e8b878";

    [Fact]
    public async Task ReadsTheSearchDetailsOfAnAppThatMayHaveNone()
    {
        var (client, handler) = GetClientWithBody(Response("https://example.com/crawler-site/sitemap.xml"));
        handler.EnqueueJson("""{"data":null,"links":{"self":"https://api.appstoreconnect.apple.com/v1/apps/6476788026/marketplaceSearchDetail"}}""");

        var response = await client.GetMarketplaceSearchDetailForAppAsync(
            "6476788026",
            new AppStoreConnectQuery().Fields("marketplaceSearchDetails", "catalogUrl"),
            TestContext.Current.CancellationToken);

        Assert.Equal(HttpMethod.Get, handler.CapturedRequest!.Method);
        Assert.Equal(
            BaseUrl + "/v1/apps/6476788026/marketplaceSearchDetail?fields[marketplaceSearchDetails]=catalogUrl",
            handler.CapturedRequest.RequestUri!.ToString());
        Assert.Equal("marketplaceSearchDetails", response.Data.Type);
        Assert.Equal(SearchDetailId, response.Data.Id);
        Assert.Equal("https://example.com/crawler-site/sitemap.xml", response.Data.Attributes!.CatalogUrl);

        response = await client.GetMarketplaceSearchDetailForAppAsync("6476788026", cancellationToken: TestContext.Current.CancellationToken);
        Assert.Null(response.Data);
    }

    [Fact]
    public async Task AddsTheSearchDetails()
    {
        var (client, handler) = GetClientWithBody(Response("https://example.com/crawler-site/sitemap.xml"), HttpStatusCode.Created);

        var response = await client.CreateMarketplaceSearchDetailAsync(
            new MarketplaceSearchDetailCreateRequest
            {
                Data = new MarketplaceSearchDetailCreateRequestData
                {
                    Attributes = new MarketplaceSearchDetailCreateRequestDataAttributes
                    {
                        CatalogUrl = "https://example.com/crawler-site/sitemap.xml"
                    },
                    Relationships = new MarketplaceSearchDetailCreateRequestDataRelationships
                    {
                        App = RelationshipDeclaration.To("apps", "6476788026")
                    }
                }
            },
            TestContext.Current.CancellationToken);

        AssertSentJson(
            handler,
            HttpMethod.Post,
            "/v1/marketplaceSearchDetails",
            """
            {"data":{"type":"marketplaceSearchDetails","attributes":{"catalogUrl":"https://example.com/crawler-site/sitemap.xml"},
            "relationships":{"app":{"data":{"type":"apps","id":"6476788026"}}}}}
            """);
        Assert.Equal(SearchDetailId, response.Data.Id);
        Assert.Equal("https://example.com/crawler-site/sitemap.xml", response.Data.Attributes!.CatalogUrl);
    }

    [Fact]
    public async Task MovesTheSitemap()
    {
        var (client, handler) = GetClientWithBody(Response("https://example2.com/crawler-site/sitemap.xml"));

        var response = await client.UpdateMarketplaceSearchDetailAsync(
            SearchDetailId,
            new MarketplaceSearchDetailUpdateRequest
            {
                Data = new MarketplaceSearchDetailUpdateRequestData
                {
                    Id = SearchDetailId,
                    Attributes = new MarketplaceSearchDetailUpdateRequestDataAttributes
                    {
                        CatalogUrl = "https://example2.com/crawler-site/sitemap.xml"
                    }
                }
            },
            TestContext.Current.CancellationToken);

        AssertSentJson(
            handler,
            HttpMethod.Patch,
            $"/v1/marketplaceSearchDetails/{SearchDetailId}",
            """
            {"data":{"type":"marketplaceSearchDetails","id":"cfcfc44f-8291-4b75-84f0-4d9a55e8b878",
            "attributes":{"catalogUrl":"https://example2.com/crawler-site/sitemap.xml"}}}
            """);
        Assert.Equal("https://example2.com/crawler-site/sitemap.xml", response.Data.Attributes!.CatalogUrl);
    }

    [Fact]
    public async Task DeletesTheSearchDetails()
    {
        await AssertDelete($"/v1/marketplaceSearchDetails/{SearchDetailId}", (client, token) => client.DeleteMarketplaceSearchDetailAsync(SearchDetailId, token));
    }

    private static string Response(string catalogUrl)
    {
        return $$$$"""{"data":{"type":"marketplaceSearchDetails","id":"{{{{SearchDetailId}}}}","attributes":{"catalogUrl":"{{{{catalogUrl}}}}"}}}""";
    }
}
