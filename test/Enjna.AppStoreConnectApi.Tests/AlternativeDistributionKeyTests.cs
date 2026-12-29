using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using Enjna.AppStoreConnectApi.Models;
using Xunit;
using static Enjna.AppStoreConnectApi.Tests.TestUtilities;

namespace Enjna.AppStoreConnectApi.Tests;

/// <summary>
/// The content of the keys is made up, and isn't a key.
/// </summary>
public class AlternativeDistributionKeyTests
{
    private const string PublicKey = "-----BEGIN PUBLIC KEY-----\nbWFkZSB1cA==\n-----END PUBLIC KEY-----";

    [Fact]
    public async Task ListsTheKeysThatAreForOneApp()
    {
        var (client, handler) = GetClientWithBody(
            """
            {"data":[{"type":"alternativeDistributionKeys","id":"key-1","attributes":{"publicKey":"-----BEGIN PUBLIC KEY-----bWFkZSB1cA==-----END PUBLIC KEY-----"},
            "links":{"self":"https://api.appstoreconnect.apple.com/v1/alternativeDistributionKeys/key-1"}},{"type":"alternativeDistributionKeys","id":"key-2"}],
            "links":{"self":"https://api.appstoreconnect.apple.com/v1/alternativeDistributionKeys"},"meta":{"paging":{"total":2,"limit":200}}}
            """);

        var response = await client.ListAlternativeDistributionKeysAsync(
            new AppStoreConnectQuery().Exists("app", "true").Limit(200),
            TestContext.Current.CancellationToken);

        Assert.Equal(HttpMethod.Get, handler.CapturedRequest!.Method);
        Assert.Equal(
            BaseUrl + "/v1/alternativeDistributionKeys?exists[app]=true&limit=200",
            handler.CapturedRequest.RequestUri!.ToString());
        Assert.Equal(2, response.Data.Length);
        Assert.Equal("alternativeDistributionKeys", response.Data[0].Type);
        Assert.Equal("key-1", response.Data[0].Id);
        Assert.Equal("-----BEGIN PUBLIC KEY-----bWFkZSB1cA==-----END PUBLIC KEY-----", response.Data[0].Attributes!.PublicKey);
        Assert.Equal(BaseUrl + "/v1/alternativeDistributionKeys/key-1", response.Data[0].Links!.Self);
        Assert.Null(response.Data[1].Attributes);
        Assert.Equal(2, response.Meta!.Paging!.Total);
    }

    /// <summary>
    /// The bodies have the shape of the two examples in Apple's reference for this endpoint.
    /// </summary>
    [Fact]
    public async Task CreatesAKeyForOneAppOrForAllOfThem()
    {
        const string created =
            """{"data":{"type":"alternativeDistributionKeys","id":"key-1","attributes":{"publicKey":"-----BEGIN PUBLIC KEY-----\nbWFkZSB1cA==\n-----END PUBLIC KEY-----"}}}""";

        var (client, handler) = GetClientWithBody(created, HttpStatusCode.Created);
        var response = await client.CreateAlternativeDistributionKeyAsync(
            Request(new AlternativeDistributionKeyCreateRequestDataRelationships { App = RelationshipDeclaration.To("apps", "6476788026") }),
            TestContext.Current.CancellationToken);

        AssertSentJson(
            handler,
            HttpMethod.Post,
            "/v1/alternativeDistributionKeys",
            """
            {"data":{"type":"alternativeDistributionKeys","attributes":{"publicKey":"-----BEGIN PUBLIC KEY-----\nbWFkZSB1cA==\n-----END PUBLIC KEY-----"},
            "relationships":{"app":{"data":{"type":"apps","id":"6476788026"}}}}}
            """);
        Assert.Equal("key-1", response.Data.Id);
        Assert.Equal(PublicKey, response.Data.Attributes!.PublicKey);

        (client, handler) = GetClientWithBody(created, HttpStatusCode.Created);
        await client.CreateAlternativeDistributionKeyAsync(Request(null), TestContext.Current.CancellationToken);

        AssertSentJson(
            handler,
            HttpMethod.Post,
            "/v1/alternativeDistributionKeys",
            """{"data":{"type":"alternativeDistributionKeys","attributes":{"publicKey":"-----BEGIN PUBLIC KEY-----\nbWFkZSB1cA==\n-----END PUBLIC KEY-----"}}}""");
    }

    [Fact]
    public async Task ReadsAKey()
    {
        var (client, handler) = GetClientWithBody(
            """{"data":{"type":"alternativeDistributionKeys","id":"key-1","attributes":{"publicKey":"-----BEGIN PUBLIC KEY-----\nbWFkZSB1cA==\n-----END PUBLIC KEY-----"}}}""");

        var response = await client.GetAlternativeDistributionKeyAsync(
            "key-1",
            new AppStoreConnectQuery().Fields("alternativeDistributionKeys", "publicKey"),
            TestContext.Current.CancellationToken);

        Assert.Equal(HttpMethod.Get, handler.CapturedRequest!.Method);
        Assert.Equal(
            BaseUrl + "/v1/alternativeDistributionKeys/key-1?fields[alternativeDistributionKeys]=publicKey",
            handler.CapturedRequest.RequestUri!.ToString());
        Assert.Equal("key-1", response.Data.Id);
        Assert.Equal(PublicKey, response.Data.Attributes!.PublicKey);
    }

    [Fact]
    public async Task DeletesAKey()
    {
        await AssertDelete("/v1/alternativeDistributionKeys/key-1", (client, token) => client.DeleteAlternativeDistributionKeyAsync("key-1", token));
    }

    [Fact]
    public async Task ReadsTheKeyOfAnAppThatMayHaveNone()
    {
        var (client, handler) = GetClientWithBody(
            """{"data":{"type":"alternativeDistributionKeys","id":"key-1","attributes":{"publicKey":"-----BEGIN PUBLIC KEY-----\nbWFkZSB1cA==\n-----END PUBLIC KEY-----"}}}""");
        handler.EnqueueJson("""{"data":null,"links":{"self":"https://api.appstoreconnect.apple.com/v1/apps/1/alternativeDistributionKey"}}""");

        var response = await client.GetAlternativeDistributionKeyForAppAsync(
            "1",
            new AppStoreConnectQuery().Fields("alternativeDistributionKeys", "publicKey"),
            TestContext.Current.CancellationToken);

        Assert.Equal(HttpMethod.Get, handler.CapturedRequest!.Method);
        Assert.Equal(
            BaseUrl + "/v1/apps/1/alternativeDistributionKey?fields[alternativeDistributionKeys]=publicKey",
            handler.CapturedRequest.RequestUri!.ToString());
        Assert.Equal("key-1", response.Data.Id);
        Assert.Equal(PublicKey, response.Data.Attributes!.PublicKey);

        response = await client.GetAlternativeDistributionKeyForAppAsync("1", cancellationToken: TestContext.Current.CancellationToken);
        Assert.Null(response.Data);
    }

    private static AlternativeDistributionKeyCreateRequest Request(AlternativeDistributionKeyCreateRequestDataRelationships? relationships)
    {
        return new AlternativeDistributionKeyCreateRequest
        {
            Data = new AlternativeDistributionKeyCreateRequestData
            {
                Attributes = new AlternativeDistributionKeyCreateRequestDataAttributes { PublicKey = PublicKey },
                Relationships = relationships
            }
        };
    }
}
