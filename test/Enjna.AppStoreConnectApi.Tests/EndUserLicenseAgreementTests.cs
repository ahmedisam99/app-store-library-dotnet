using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using Enjna.AppStoreConnectApi.Models;
using Xunit;
using static Enjna.AppStoreConnectApi.Tests.TestUtilities;

namespace Enjna.AppStoreConnectApi.Tests;

public class EndUserLicenseAgreementTests
{
    private const string AgreementId = "b25d1669-d6b1-4e9b-8679-02863557222a";

    [Fact]
    public async Task ReadsApplesExampleOfAnAgreement()
    {
        var (client, handler) = GetClientWithJson("models.endUserLicenseAgreementResponse.json");

        var response = await client.GetEndUserLicenseAgreementForAppAsync(
            "1234567890",
            new AppStoreConnectQuery().Fields("endUserLicenseAgreements", "agreementText", "territories"),
            TestContext.Current.CancellationToken);

        Assert.Equal(HttpMethod.Get, handler.CapturedRequest!.Method);
        Assert.Equal(
            BaseUrl + "/v1/apps/1234567890/endUserLicenseAgreement?fields[endUserLicenseAgreements]=agreementText,territories",
            handler.CapturedRequest.RequestUri!.ToString());
        Assert.Equal("endUserLicenseAgreements", response.Data.Type);
        Assert.Equal("This is the agreement. It is vital you read it.", response.Data.Attributes!.AgreementText);
        Assert.EndsWith("/territories", response.Data.Relationships!["territories"].Links!.Related);
    }

    [Fact]
    public async Task CreatesTheAgreementOfApplesExample()
    {
        var (client, handler) = GetClientWithJson("models.endUserLicenseAgreementCreated.json", HttpStatusCode.Created);

        var response = await client.CreateEndUserLicenseAgreementAsync(
            new EndUserLicenseAgreementCreateRequest
            {
                Data = new EndUserLicenseAgreementCreateRequestData
                {
                    Attributes = new EndUserLicenseAgreementCreateRequestDataAttributes { AgreementText = "..." },
                    Relationships = new EndUserLicenseAgreementCreateRequestDataRelationships
                    {
                        App = RelationshipDeclaration.To("apps", "1234567890"),
                        Territories = RelationshipDeclarationList.To("territories", "USA", "CHN")
                    }
                }
            },
            TestContext.Current.CancellationToken);

        AssertSent(handler, HttpMethod.Post, "/v1/endUserLicenseAgreements", "models.endUserLicenseAgreementCreateRequest.json");
        Assert.Equal(AgreementId, response.Data.Id);
        Assert.Equal("...", response.Data.Attributes!.AgreementText);
    }

    [Fact]
    public async Task ReplacesTheTerritoriesOfApplesExample()
    {
        var (client, handler) = GetClientWithJson("models.endUserLicenseAgreementCreated.json");

        await client.UpdateEndUserLicenseAgreementAsync(
            AgreementId,
            new EndUserLicenseAgreementUpdateRequest
            {
                Data = new EndUserLicenseAgreementUpdateRequestData
                {
                    Id = AgreementId,
                    Relationships = new EndUserLicenseAgreementUpdateRequestDataRelationships
                    {
                        Territories = RelationshipDeclarationList.To("territories", "JPN", "CAN")
                    }
                }
            },
            TestContext.Current.CancellationToken);

        AssertSent(
            handler,
            HttpMethod.Patch,
            "/v1/endUserLicenseAgreements/" + AgreementId,
            "models.endUserLicenseAgreementTerritoriesUpdateRequest.json");
    }

    [Fact]
    public async Task ChangesOnlyTheTextOfAnAgreement()
    {
        var (client, handler) = GetClientWithBody(
            """{"data":{"type":"endUserLicenseAgreements","id":"agreement-1","attributes":{"agreementText":"New terms."}}}""");

        var response = await client.UpdateEndUserLicenseAgreementAsync(
            "agreement-1",
            new EndUserLicenseAgreementUpdateRequest
            {
                Data = new EndUserLicenseAgreementUpdateRequestData
                {
                    Id = "agreement-1",
                    Attributes = new EndUserLicenseAgreementUpdateRequestDataAttributes { AgreementText = "New terms." }
                }
            },
            TestContext.Current.CancellationToken);

        AssertSentJson(
            handler,
            HttpMethod.Patch,
            "/v1/endUserLicenseAgreements/agreement-1",
            """{"data":{"type":"endUserLicenseAgreements","id":"agreement-1","attributes":{"agreementText":"New terms."}}}""");
        Assert.Equal("New terms.", response.Data.Attributes!.AgreementText);
    }

    [Fact]
    public async Task ReadsEveryRouteWithItsQuery()
    {
        var query = new AppStoreConnectQuery().Limit(5);

        await AssertList("/v1/endUserLicenseAgreements/1/territories", (client, token) => client.ListTerritoriesForEndUserLicenseAgreementAsync("1", query, token));
        await AssertList("/v1/endUserLicenseAgreements/1/relationships/territories", (client, token) => client.ListTerritoryIdsForEndUserLicenseAgreementAsync("1", query, token));

        await AssertRead("/v1/apps/1/relationships/endUserLicenseAgreement", (client, token) => client.GetEndUserLicenseAgreementIdForAppAsync("1", token));
        await AssertRead("/v1/endUserLicenseAgreements/1?include=territories", (client, token) => client.GetEndUserLicenseAgreementAsync("1", new AppStoreConnectQuery().Include("territories"), token));
    }

    [Fact]
    public async Task DeletesWithoutABody()
    {
        await AssertDelete("/v1/endUserLicenseAgreements/1", (client, token) => client.DeleteEndUserLicenseAgreementAsync("1", token));
    }
}
