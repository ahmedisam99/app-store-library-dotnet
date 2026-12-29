using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using Enjna.AppStoreConnectApi.Models;
using Xunit;
using static Enjna.AppStoreConnectApi.Tests.TestUtilities;

namespace Enjna.AppStoreConnectApi.Tests;

public class AndroidToIosAppMappingDetailTests
{
    [Fact]
    public async Task ListsTheMappingsOfAnApp()
    {
        var (client, handler) = GetClientWithBody(
            """
            {"data":[{"type":"androidToIosAppMappingDetails","id":"mapping-1","attributes":{"packageName":"com.example.trails",
            "appSigningKeyPublicCertificateSha256Fingerprints":["fingerprint-1","fingerprint-2"]}}],
            "links":{"self":"https://api.appstoreconnect.apple.com/v1/apps/app-1/androidToIosAppMappingDetails"},"meta":{"paging":{"total":1,"limit":200}}}
            """);

        var response = await client.ListAndroidToIosAppMappingDetailsForAppAsync(
            "app-1",
            new AppStoreConnectQuery().Limit(200),
            TestContext.Current.CancellationToken);

        Assert.Equal(HttpMethod.Get, handler.CapturedRequest!.Method);
        Assert.Equal(BaseUrl + "/v1/apps/app-1/androidToIosAppMappingDetails?limit=200", handler.CapturedRequest.RequestUri!.ToString());

        var mapping = Assert.Single(response.Data);
        Assert.Equal("androidToIosAppMappingDetails", mapping.Type);
        Assert.Equal("mapping-1", mapping.Id);
        Assert.Equal("com.example.trails", mapping.Attributes!.PackageName);
        Assert.Equal(["fingerprint-1", "fingerprint-2"], mapping.Attributes.AppSigningKeyPublicCertificateSha256Fingerprints!);
    }

    [Fact]
    public async Task MapsAnAndroidApp()
    {
        var (client, handler) = GetClientWithBody("""{"data":{"type":"androidToIosAppMappingDetails","id":"mapping-1"}}""", HttpStatusCode.Created);

        var response = await client.CreateAndroidToIosAppMappingDetailAsync(
            new AndroidToIosAppMappingDetailCreateRequest
            {
                Data = new AndroidToIosAppMappingDetailCreateRequestData
                {
                    Attributes = new AndroidToIosAppMappingDetailCreateRequestDataAttributes
                    {
                        PackageName = "com.example.trails",
                        AppSigningKeyPublicCertificateSha256Fingerprints = ["fingerprint-1"]
                    },
                    Relationships = new AndroidToIosAppMappingDetailCreateRequestDataRelationships
                    {
                        App = RelationshipDeclaration.To("apps", "app-1")
                    }
                }
            },
            TestContext.Current.CancellationToken);

        AssertSentJson(
            handler,
            HttpMethod.Post,
            "/v1/androidToIosAppMappingDetails",
            """
            {"data":{"type":"androidToIosAppMappingDetails","attributes":{"packageName":"com.example.trails",
            "appSigningKeyPublicCertificateSha256Fingerprints":["fingerprint-1"]},"relationships":{"app":{"data":{"type":"apps","id":"app-1"}}}}}
            """);
        Assert.Equal("mapping-1", response.Data.Id);
    }

    [Fact]
    public async Task ChangesAMapping()
    {
        var (client, handler) = GetClientWithBody(
            """{"data":{"type":"androidToIosAppMappingDetails","id":"mapping-1","attributes":{"packageName":"com.example.hikes"}}}""");

        var response = await client.UpdateAndroidToIosAppMappingDetailAsync(
            "mapping-1",
            new AndroidToIosAppMappingDetailUpdateRequest
            {
                Data = new AndroidToIosAppMappingDetailUpdateRequestData
                {
                    Id = "mapping-1",
                    Attributes = new AndroidToIosAppMappingDetailUpdateRequestDataAttributes
                    {
                        PackageName = "com.example.hikes",
                        AppSigningKeyPublicCertificateSha256Fingerprints = ["fingerprint-1", "fingerprint-2"]
                    }
                }
            },
            TestContext.Current.CancellationToken);

        AssertSentJson(
            handler,
            HttpMethod.Patch,
            "/v1/androidToIosAppMappingDetails/mapping-1",
            """
            {"data":{"type":"androidToIosAppMappingDetails","id":"mapping-1","attributes":{"packageName":"com.example.hikes",
            "appSigningKeyPublicCertificateSha256Fingerprints":["fingerprint-1","fingerprint-2"]}}}
            """);
        Assert.Equal("com.example.hikes", response.Data.Attributes!.PackageName);
    }

    [Fact]
    public async Task ReadsEveryRouteWithItsQuery()
    {
        await AssertList("/v1/apps/1/relationships/androidToIosAppMappingDetails", (client, token) => client.ListAndroidToIosAppMappingDetailIdsForAppAsync("1", new AppStoreConnectQuery().Limit(5), token));
        await AssertRead("/v1/androidToIosAppMappingDetails/1?fields[androidToIosAppMappingDetails]=packageName", (client, token) => client.GetAndroidToIosAppMappingDetailAsync("1", new AppStoreConnectQuery().Fields("androidToIosAppMappingDetails", "packageName"), token));
    }

    [Fact]
    public async Task DeletesAMappingWithoutABody()
    {
        await AssertDelete("/v1/androidToIosAppMappingDetails/1", (client, token) => client.DeleteAndroidToIosAppMappingDetailAsync("1", token));
    }
}
