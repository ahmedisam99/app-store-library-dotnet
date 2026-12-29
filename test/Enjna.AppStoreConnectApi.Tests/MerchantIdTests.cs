using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using Enjna.AppStoreConnectApi.Models;
using Enjna.AppStoreConnectApi.Models.Enums;
using Xunit;
using static Enjna.AppStoreConnectApi.Tests.TestUtilities;

namespace Enjna.AppStoreConnectApi.Tests;

public class MerchantIdTests
{
    [Fact]
    public async Task ListsTheMerchantIdsWithTheirCertificates()
    {
        var (client, handler) = GetClientWithBody(
            """
            {"data":[{"type":"merchantIds","id":"merchant-1","attributes":{"name":"Trails","identifier":"merchant.com.example.trails"},
            "relationships":{"certificates":{"data":[{"type":"certificates","id":"certificate-1"}]}}}],
            "included":[{"type":"certificates","id":"certificate-1","attributes":{"certificateType":"APPLE_PAY"}}],
            "links":{"self":"https://api.appstoreconnect.apple.com/v1/merchantIds"},"meta":{"paging":{"total":1,"limit":200}}}
            """);

        var response = await client.ListMerchantIdsAsync(
            new AppStoreConnectQuery().Filter("identifier", "merchant.com.example.trails").Include("certificates").Limit(200),
            TestContext.Current.CancellationToken);

        Assert.Equal(HttpMethod.Get, handler.CapturedRequest!.Method);
        Assert.Equal(
            BaseUrl + "/v1/merchantIds?filter[identifier]=merchant.com.example.trails&include=certificates&limit=200",
            handler.CapturedRequest.RequestUri!.ToString());

        var merchantId = Assert.Single(response.Data);
        Assert.Equal("merchantIds", merchantId.Type);
        Assert.Equal("merchant-1", merchantId.Id);
        Assert.Equal("Trails", merchantId.Attributes!.Name);
        Assert.Equal("merchant.com.example.trails", merchantId.Attributes.Identifier);

        var linkage = Assert.Single(merchantId.Relationships!["certificates"].ToMany());
        Assert.True(response.TryGetIncluded<Certificate>(linkage.Type, linkage.Id, out var certificate));
        Assert.Equal(CertificateType.ApplePay, certificate.Attributes!.CertificateType);
    }

    [Fact]
    public async Task CreatesAMerchantId()
    {
        var (client, handler) = GetClientWithBody(
            """{"data":{"type":"merchantIds","id":"merchant-1","attributes":{"name":"Trails","identifier":"merchant.com.example.trails"}}}""",
            HttpStatusCode.Created);

        var response = await client.CreateMerchantIdAsync(
            new MerchantIdCreateRequest
            {
                Data = new MerchantIdCreateRequestData
                {
                    Attributes = new MerchantIdCreateRequestDataAttributes { Name = "Trails", Identifier = "merchant.com.example.trails" }
                }
            },
            TestContext.Current.CancellationToken);

        AssertSentJson(
            handler,
            HttpMethod.Post,
            "/v1/merchantIds",
            """{"data":{"type":"merchantIds","attributes":{"name":"Trails","identifier":"merchant.com.example.trails"}}}""");
        Assert.Equal("merchant-1", response.Data.Id);
        Assert.Equal("merchant.com.example.trails", response.Data.Attributes!.Identifier);
    }

    [Fact]
    public async Task RenamesAMerchantId()
    {
        var (client, handler) = GetClientWithBody(
            """{"data":{"type":"merchantIds","id":"merchant-1","attributes":{"name":"Trails 2"}}}""");

        var response = await client.UpdateMerchantIdAsync(
            "merchant-1",
            new MerchantIdUpdateRequest
            {
                Data = new MerchantIdUpdateRequestData
                {
                    Id = "merchant-1",
                    Attributes = new MerchantIdUpdateRequestDataAttributes { Name = "Trails 2" }
                }
            },
            TestContext.Current.CancellationToken);

        AssertSentJson(
            handler,
            HttpMethod.Patch,
            "/v1/merchantIds/merchant-1",
            """{"data":{"type":"merchantIds","id":"merchant-1","attributes":{"name":"Trails 2"}}}""");
        Assert.Equal("Trails 2", response.Data.Attributes!.Name);
    }

    [Fact]
    public async Task ReadsAMerchantIdAndItsCertificates()
    {
        await AssertRead(
            "/v1/merchantIds/1?include=certificates&limit[certificates]=50",
            (client, token) => client.GetMerchantIdAsync("1", new AppStoreConnectQuery().Include("certificates").Limit("certificates", 50), token));
        await AssertList(
            "/v1/merchantIds/1/certificates",
            (client, token) => client.ListCertificatesForMerchantIdAsync("1", new AppStoreConnectQuery().Limit(5), token));
    }

    [Fact]
    public async Task DeletesAMerchantId()
    {
        await AssertDelete("/v1/merchantIds/1", (client, token) => client.DeleteMerchantIdAsync("1", token));
    }
}
