using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using Enjna.AppStoreConnectApi.Models;
using Enjna.AppStoreConnectApi.Models.Enums;
using Xunit;
using static Enjna.AppStoreConnectApi.Tests.TestUtilities;

namespace Enjna.AppStoreConnectApi.Tests;

public class PassTypeIdTests
{
    [Fact]
    public async Task ListsThePassTypeIdsWithTheirCertificates()
    {
        var (client, handler) = GetClientWithBody(
            """
            {"data":[{"type":"passTypeIds","id":"pass-1","attributes":{"name":"Trails","identifier":"pass.com.example.trails"},
            "relationships":{"certificates":{"data":[{"type":"certificates","id":"certificate-1"}]}}}],
            "included":[{"type":"certificates","id":"certificate-1","attributes":{"certificateType":"PASS_TYPE_ID_WITH_NFC"}}],
            "links":{"self":"https://api.appstoreconnect.apple.com/v1/passTypeIds"},"meta":{"paging":{"total":1,"limit":200}}}
            """);

        var response = await client.ListPassTypeIdsAsync(
            new AppStoreConnectQuery().Filter("identifier", "pass.com.example.trails").Include("certificates").Limit(200),
            TestContext.Current.CancellationToken);

        Assert.Equal(HttpMethod.Get, handler.CapturedRequest!.Method);
        Assert.Equal(
            BaseUrl + "/v1/passTypeIds?filter[identifier]=pass.com.example.trails&include=certificates&limit=200",
            handler.CapturedRequest.RequestUri!.ToString());

        var passTypeId = Assert.Single(response.Data);
        Assert.Equal("passTypeIds", passTypeId.Type);
        Assert.Equal("pass-1", passTypeId.Id);
        Assert.Equal("Trails", passTypeId.Attributes!.Name);
        Assert.Equal("pass.com.example.trails", passTypeId.Attributes.Identifier);

        var linkage = Assert.Single(passTypeId.Relationships!["certificates"].ToMany());
        Assert.True(response.TryGetIncluded<Certificate>(linkage.Type, linkage.Id, out var certificate));
        Assert.Equal(CertificateType.PassTypeIdWithNfc, certificate.Attributes!.CertificateType);
    }

    [Fact]
    public async Task CreatesAPassTypeId()
    {
        var (client, handler) = GetClientWithBody(
            """{"data":{"type":"passTypeIds","id":"pass-1","attributes":{"name":"Trails","identifier":"pass.com.example.trails"}}}""",
            HttpStatusCode.Created);

        var response = await client.CreatePassTypeIdAsync(
            new PassTypeIdCreateRequest
            {
                Data = new PassTypeIdCreateRequestData
                {
                    Attributes = new PassTypeIdCreateRequestDataAttributes { Name = "Trails", Identifier = "pass.com.example.trails" }
                }
            },
            TestContext.Current.CancellationToken);

        AssertSentJson(
            handler,
            HttpMethod.Post,
            "/v1/passTypeIds",
            """{"data":{"type":"passTypeIds","attributes":{"name":"Trails","identifier":"pass.com.example.trails"}}}""");
        Assert.Equal("pass-1", response.Data.Id);
        Assert.Equal("pass.com.example.trails", response.Data.Attributes!.Identifier);
    }

    [Fact]
    public async Task RenamesAPassTypeId()
    {
        var (client, handler) = GetClientWithBody(
            """{"data":{"type":"passTypeIds","id":"pass-1","attributes":{"name":"Trails 2"}}}""");

        var response = await client.UpdatePassTypeIdAsync(
            "pass-1",
            new PassTypeIdUpdateRequest
            {
                Data = new PassTypeIdUpdateRequestData
                {
                    Id = "pass-1",
                    Attributes = new PassTypeIdUpdateRequestDataAttributes { Name = "Trails 2" }
                }
            },
            TestContext.Current.CancellationToken);

        AssertSentJson(
            handler,
            HttpMethod.Patch,
            "/v1/passTypeIds/pass-1",
            """{"data":{"type":"passTypeIds","id":"pass-1","attributes":{"name":"Trails 2"}}}""");
        Assert.Equal("Trails 2", response.Data.Attributes!.Name);
    }

    [Fact]
    public async Task ReadsAPassTypeIdAndItsCertificates()
    {
        await AssertRead(
            "/v1/passTypeIds/1?include=certificates&limit[certificates]=50",
            (client, token) => client.GetPassTypeIdAsync("1", new AppStoreConnectQuery().Include("certificates").Limit("certificates", 50), token));
        await AssertList(
            "/v1/passTypeIds/1/certificates",
            (client, token) => client.ListCertificatesForPassTypeIdAsync("1", new AppStoreConnectQuery().Limit(5), token));
    }

    [Fact]
    public async Task DeletesAPassTypeId()
    {
        await AssertDelete("/v1/passTypeIds/1", (client, token) => client.DeletePassTypeIdAsync("1", token));
    }
}
