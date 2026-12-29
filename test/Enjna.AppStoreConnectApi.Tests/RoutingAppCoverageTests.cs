using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using Enjna.AppStoreConnectApi.Models;
using Enjna.AppStoreConnectApi.Models.Enums;
using Xunit;
using static Enjna.AppStoreConnectApi.Tests.TestUtilities;

namespace Enjna.AppStoreConnectApi.Tests;

public class RoutingAppCoverageTests
{
    [Fact]
    public async Task ReservesAndCommitsACoverageFile()
    {
        var handler = new TestHttpMessageHandler()
            .EnqueueJson(
                """
                {"data":{"type":"routingAppCoverages","id":"coverage-1","attributes":{"fileSize":512,"fileName":"coverage.geojson",
                "sourceFileChecksum":null,"uploadOperations":[{"method":"PUT","url":"https://upload.example.com/part-1","length":512,"offset":0,
                "requestHeaders":[{"name":"Content-Type","value":"application/json"}]}],
                "assetDeliveryState":{"state":"AWAITING_UPLOAD","errors":[],"warnings":null}}}}
                """,
                HttpStatusCode.Created)
            .EnqueueJson(
                """
                {"data":{"type":"routingAppCoverages","id":"coverage-1","attributes":{"sourceFileChecksum":"1a79a4d60de6718e8e5b326e338ae533",
                "uploadOperations":null,"assetDeliveryState":{"state":"FAILED","errors":[{"code":"INVALID_FILE","description":"Not GeoJSON."}]}}}}
                """);
        var client = CreateClient(handler);

        var reserved = await client.CreateRoutingAppCoverageAsync(
            new RoutingAppCoverageCreateRequest
            {
                Data = new RoutingAppCoverageCreateRequestData
                {
                    Attributes = new RoutingAppCoverageCreateRequestDataAttributes { FileSize = 512, FileName = "coverage.geojson" },
                    Relationships = new RoutingAppCoverageCreateRequestDataRelationships
                    {
                        AppStoreVersion = RelationshipDeclaration.To("appStoreVersions", "version-1")
                    }
                }
            },
            TestContext.Current.CancellationToken);

        AssertSentJson(
            handler,
            HttpMethod.Post,
            "/v1/routingAppCoverages",
            """
            {"data":{"type":"routingAppCoverages","attributes":{"fileSize":512,"fileName":"coverage.geojson"},
            "relationships":{"appStoreVersion":{"data":{"type":"appStoreVersions","id":"version-1"}}}}}
            """);
        Assert.Equal(512, reserved.Data.Attributes!.FileSize);
        Assert.Equal("coverage.geojson", reserved.Data.Attributes.FileName);
        Assert.Equal("https://upload.example.com/part-1", Assert.Single(reserved.Data.Attributes.UploadOperations!).Url);
        Assert.Equal(AppMediaAssetStateState.AwaitingUpload, reserved.Data.Attributes.AssetDeliveryState!.State);

        var committed = await client.UpdateRoutingAppCoverageAsync(
            "coverage-1",
            new RoutingAppCoverageUpdateRequest
            {
                Data = new RoutingAppCoverageUpdateRequestData
                {
                    Id = "coverage-1",
                    Attributes = new RoutingAppCoverageUpdateRequestDataAttributes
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
            "/v1/routingAppCoverages/coverage-1",
            """
            {"data":{"type":"routingAppCoverages","id":"coverage-1",
            "attributes":{"sourceFileChecksum":"1a79a4d60de6718e8e5b326e338ae533","uploaded":true}}}
            """);
        Assert.Equal("1a79a4d60de6718e8e5b326e338ae533", committed.Data.Attributes!.SourceFileChecksum);
        Assert.Equal(AppMediaAssetStateState.Failed, committed.Data.Attributes.AssetDeliveryState!.State);
        Assert.Equal("INVALID_FILE", Assert.Single(committed.Data.Attributes.AssetDeliveryState.Errors!).Code);
    }

    [Fact]
    public async Task ReadsEveryRouteWithItsQuery()
    {
        await AssertRead("/v1/appStoreVersions/1/routingAppCoverage?include=appStoreVersion", (client, token) => client.GetRoutingAppCoverageForAppStoreVersionAsync("1", new AppStoreConnectQuery().Include("appStoreVersion"), token));
        await AssertRead("/v1/appStoreVersions/1/relationships/routingAppCoverage", (client, token) => client.GetRoutingAppCoverageIdForAppStoreVersionAsync("1", token));
        await AssertRead("/v1/routingAppCoverages/1?fields[routingAppCoverages]=fileName", (client, token) => client.GetRoutingAppCoverageAsync("1", new AppStoreConnectQuery().Fields("routingAppCoverages", "fileName"), token));
    }

    [Fact]
    public async Task DeletesWithoutABody()
    {
        await AssertDelete("/v1/routingAppCoverages/1", (client, token) => client.DeleteRoutingAppCoverageAsync("1", token));
    }
}
