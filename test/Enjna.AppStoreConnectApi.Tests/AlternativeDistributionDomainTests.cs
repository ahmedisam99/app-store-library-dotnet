using System;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using Enjna.AppStoreConnectApi.Models;
using Xunit;
using static Enjna.AppStoreConnectApi.Tests.TestUtilities;

namespace Enjna.AppStoreConnectApi.Tests;

public class AlternativeDistributionDomainTests
{
    private const string Domain =
        """{"type":"alternativeDistributionDomains","id":"domain-1","attributes":{"domain":"example.com","referenceName":"exampleREF","createdDate":"2024-03-24T07:50:59Z"}}""";

    [Fact]
    public async Task ListsTheDomains()
    {
        var (client, handler) = GetClientWithBody(
            $$$$"""{"data":[{{{{Domain}}}}],"links":{"self":"https://api.appstoreconnect.apple.com/v1/alternativeDistributionDomains"},"meta":{"paging":{"total":1,"limit":200}}}""");

        var response = await client.ListAlternativeDistributionDomainsAsync(
            new AppStoreConnectQuery().Limit(200),
            TestContext.Current.CancellationToken);

        Assert.Equal(HttpMethod.Get, handler.CapturedRequest!.Method);
        Assert.Equal(BaseUrl + "/v1/alternativeDistributionDomains?limit=200", handler.CapturedRequest.RequestUri!.ToString());
        AssertDomain(Assert.Single(response.Data));
        Assert.Equal(1, response.Meta!.Paging!.Total);
    }

    /// <summary>
    /// The response is the example in Apple's reference for this endpoint, which has no request body.
    /// </summary>
    [Fact]
    public async Task AddsADomain()
    {
        var (client, handler) = GetClientWithBody($$$$"""{"data":{{{{Domain}}}}}""", HttpStatusCode.Created);

        var response = await client.CreateAlternativeDistributionDomainAsync(
            new AlternativeDistributionDomainCreateRequest
            {
                Data = new AlternativeDistributionDomainCreateRequestData
                {
                    Attributes = new AlternativeDistributionDomainCreateRequestDataAttributes
                    {
                        Domain = "example.com",
                        ReferenceName = "exampleREF"
                    }
                }
            },
            TestContext.Current.CancellationToken);

        AssertSentJson(
            handler,
            HttpMethod.Post,
            "/v1/alternativeDistributionDomains",
            """{"data":{"type":"alternativeDistributionDomains","attributes":{"domain":"example.com","referenceName":"exampleREF"}}}""");
        AssertDomain(response.Data);
    }

    [Fact]
    public async Task ReadsADomain()
    {
        var (client, handler) = GetClientWithBody($$$$"""{"data":{{{{Domain}}}}}""");

        var response = await client.GetAlternativeDistributionDomainAsync(
            "domain-1",
            new AppStoreConnectQuery().Fields("alternativeDistributionDomains", "domain", "referenceName", "createdDate"),
            TestContext.Current.CancellationToken);

        Assert.Equal(HttpMethod.Get, handler.CapturedRequest!.Method);
        Assert.Equal(
            BaseUrl + "/v1/alternativeDistributionDomains/domain-1?fields[alternativeDistributionDomains]=domain,referenceName,createdDate",
            handler.CapturedRequest.RequestUri!.ToString());
        AssertDomain(response.Data);
    }

    [Fact]
    public async Task DeletesADomain()
    {
        await AssertDelete("/v1/alternativeDistributionDomains/domain-1", (client, token) => client.DeleteAlternativeDistributionDomainAsync("domain-1", token));
    }

    private static void AssertDomain(AlternativeDistributionDomain domain)
    {
        Assert.Equal("alternativeDistributionDomains", domain.Type);
        Assert.Equal("domain-1", domain.Id);
        Assert.Equal("example.com", domain.Attributes!.Domain);
        Assert.Equal("exampleREF", domain.Attributes.ReferenceName);
        Assert.Equal(DateTimeOffset.Parse("2024-03-24T07:50:59Z"), domain.Attributes.CreatedDate);
    }
}
