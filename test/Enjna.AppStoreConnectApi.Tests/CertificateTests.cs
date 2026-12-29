using System;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Enjna.AppStoreConnectApi.Models;
using Enjna.AppStoreConnectApi.Models.Enums;
using Xunit;
using static Enjna.AppStoreConnectApi.Tests.TestUtilities;

namespace Enjna.AppStoreConnectApi.Tests;

/// <summary>
/// The content of the certificates and signing requests is made up, and isn't a certificate.
/// </summary>
public class CertificateTests
{
    private const string SigningRequest = "-----BEGIN CERTIFICATE REQUEST-----\nbWFkZSB1cA==\n-----END CERTIFICATE REQUEST-----";

    [Fact]
    public async Task ListsTheCertificatesWithTheirContent()
    {
        var (client, handler) = GetClientWithBody(
            """
            {"data":[{"type":"certificates","id":"certificate-1","attributes":{"name":"Apple Distribution: Example Team","certificateType":"DISTRIBUTION",
            "displayName":"Example Team","serialNumber":"0000000000000001","platform":null,"expirationDate":"2027-12-29T10:00:00.000+00:00",
            "certificateContent":"bWFkZSB1cA==","activated":null}},
            {"type":"certificates","id":"certificate-2","attributes":{"certificateType":"SOMETHING_NEW","platform":"MAC_OS","activated":true},
            "relationships":{"passTypeId":{"data":{"type":"passTypeIds","id":"pass-1"}}}}],
            "included":[{"type":"passTypeIds","id":"pass-1","attributes":{"name":"Trail pass","identifier":"pass.com.example.trails"}}],
            "links":{"self":"https://api.appstoreconnect.apple.com/v1/certificates"},"meta":{"paging":{"total":2,"limit":200}}}
            """);

        var response = await client.ListCertificatesAsync(
            new AppStoreConnectQuery().Filter("certificateType", "DISTRIBUTION", "PASS_TYPE_ID").Include("passTypeId").Limit(200),
            TestContext.Current.CancellationToken);

        Assert.Equal(HttpMethod.Get, handler.CapturedRequest!.Method);
        Assert.Equal(
            BaseUrl + "/v1/certificates?filter[certificateType]=DISTRIBUTION,PASS_TYPE_ID&include=passTypeId&limit=200",
            handler.CapturedRequest.RequestUri!.ToString());
        Assert.Equal(2, response.Data.Length);

        var certificate = response.Data[0];
        Assert.Equal("certificates", certificate.Type);
        Assert.Equal("certificate-1", certificate.Id);
        Assert.Equal("Apple Distribution: Example Team", certificate.Attributes!.Name);
        Assert.Equal(CertificateType.Distribution, certificate.Attributes.CertificateType);
        Assert.Equal("Example Team", certificate.Attributes.DisplayName);
        Assert.Equal("0000000000000001", certificate.Attributes.SerialNumber);
        Assert.Null(certificate.Attributes.Platform);
        Assert.Equal(DateTimeOffset.Parse("2027-12-29T10:00:00Z"), certificate.Attributes.ExpirationDate);
        Assert.Equal("made up", Encoding.UTF8.GetString(Convert.FromBase64String(certificate.Attributes.CertificateContent!)));
        Assert.Null(certificate.Attributes.Activated);

        var unknown = response.Data[1];
        Assert.Equal(CertificateType._Unmapped, unknown.Attributes!.CertificateType);
        Assert.Equal(BundleIdPlatform.MacOs, unknown.Attributes.Platform);
        Assert.True(unknown.Attributes.Activated);
        Assert.True(response.TryGetIncluded<PassTypeId>("passTypeIds", unknown.Relationships!["passTypeId"].ToOne()!.Id, out var passTypeId));
        Assert.Equal("pass.com.example.trails", passTypeId.Attributes!.Identifier);
    }

    [Fact]
    public async Task CreatesASigningCertificateWithoutRelationships()
    {
        var (client, handler) = GetClientWithBody(
            """{"data":{"type":"certificates","id":"certificate-1","attributes":{"certificateType":"DISTRIBUTION","certificateContent":"bWFkZSB1cA=="}}}""",
            HttpStatusCode.Created);

        var response = await client.CreateCertificateAsync(
            new CertificateCreateRequest
            {
                Data = new CertificateCreateRequestData
                {
                    Attributes = new CertificateCreateRequestDataAttributes
                    {
                        CertificateType = CertificateType.Distribution,
                        CsrContent = SigningRequest
                    }
                }
            },
            TestContext.Current.CancellationToken);

        AssertSentJson(
            handler,
            HttpMethod.Post,
            "/v1/certificates",
            """
            {"data":{"type":"certificates","attributes":{"certificateType":"DISTRIBUTION",
            "csrContent":"-----BEGIN CERTIFICATE REQUEST-----\nbWFkZSB1cA==\n-----END CERTIFICATE REQUEST-----"}}}
            """);
        Assert.Equal("certificate-1", response.Data.Id);
        Assert.Equal("bWFkZSB1cA==", response.Data.Attributes!.CertificateContent);
    }

    /// <summary>
    /// The first body is the one in Apple's guide to Payment Processing certificates.
    /// </summary>
    [Fact]
    public async Task CreatesACertificateForAMerchantIdOrAPassTypeId()
    {
        const string created = """{"data":{"type":"certificates","id":"certificate-1","attributes":{"activated":true}}}""";

        var (client, handler) = GetClientWithBody(created, HttpStatusCode.Created);
        var response = await client.CreateCertificateAsync(
            Request(
                CertificateType.ApplePay,
                new CertificateCreateRequestDataRelationships { MerchantId = RelationshipDeclaration.To("merchantIds", "1234567890") }),
            TestContext.Current.CancellationToken);

        AssertSentJson(
            handler,
            HttpMethod.Post,
            "/v1/certificates",
            """
            {"data":{"type":"certificates","attributes":{"certificateType":"APPLE_PAY","csrContent":"<PEM-CSR-Content>"},
            "relationships":{"merchantId":{"data":{"type":"merchantIds","id":"1234567890"}}}}}
            """);
        Assert.True(response.Data.Attributes!.Activated);

        (client, handler) = GetClientWithBody(created, HttpStatusCode.Created);
        await client.CreateCertificateAsync(
            Request(
                CertificateType.PassTypeId,
                new CertificateCreateRequestDataRelationships { PassTypeId = RelationshipDeclaration.To("passTypeIds", "pass-1") }),
            TestContext.Current.CancellationToken);

        AssertSentJson(
            handler,
            HttpMethod.Post,
            "/v1/certificates",
            """
            {"data":{"type":"certificates","attributes":{"certificateType":"PASS_TYPE_ID","csrContent":"<PEM-CSR-Content>"},
            "relationships":{"passTypeId":{"data":{"type":"passTypeIds","id":"pass-1"}}}}}
            """);
    }

    [Fact]
    public async Task ActivatesACertificate()
    {
        var (client, handler) = GetClientWithBody(
            """{"data":{"type":"certificates","id":"certificate-1","attributes":{"certificateType":"APPLE_PAY","activated":true}}}""");

        var response = await client.UpdateCertificateAsync(
            "certificate-1",
            new CertificateUpdateRequest
            {
                Data = new CertificateUpdateRequestData
                {
                    Id = "certificate-1",
                    Attributes = new CertificateUpdateRequestDataAttributes { Activated = true }
                }
            },
            TestContext.Current.CancellationToken);

        AssertSentJson(
            handler,
            HttpMethod.Patch,
            "/v1/certificates/certificate-1",
            """{"data":{"type":"certificates","id":"certificate-1","attributes":{"activated":true}}}""");
        Assert.True(response.Data.Attributes!.Activated);
    }

    [Fact]
    public async Task ReadsACertificateAndItsPassTypeId()
    {
        await AssertRead(
            "/v1/certificates/1?include=passTypeId",
            (client, token) => client.GetCertificateAsync("1", new AppStoreConnectQuery().Include("passTypeId"), token));
        await AssertRead(
            "/v1/certificates/1/passTypeId?include=certificates&limit[certificates]=50",
            (client, token) => client.GetPassTypeIdForCertificateAsync("1", new AppStoreConnectQuery().Include("certificates").Limit("certificates", 50), token));
    }

    [Fact]
    public async Task RevokesACertificate()
    {
        await AssertDelete("/v1/certificates/1", (client, token) => client.DeleteCertificateAsync("1", token));
    }

    private static CertificateCreateRequest Request(CertificateType type, CertificateCreateRequestDataRelationships relationships)
    {
        return new CertificateCreateRequest
        {
            Data = new CertificateCreateRequestData
            {
                Attributes = new CertificateCreateRequestDataAttributes { CertificateType = type, CsrContent = "<PEM-CSR-Content>" },
                Relationships = relationships
            }
        };
    }
}
