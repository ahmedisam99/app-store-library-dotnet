using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using Enjna.AppStoreConnectApi.Models;
using Enjna.AppStoreConnectApi.Models.Enums;
using Xunit;
using static Enjna.AppStoreConnectApi.Tests.TestUtilities;

namespace Enjna.AppStoreConnectApi.Tests;

/// <summary>
/// The payloads are Apple's own examples, with an address at example.com.
/// </summary>
public class SandboxTesterTests
{
    private const string TesterId = "47be9e57-1a3f-49c2-8ce7-af27a977ebb0";

    [Fact]
    public async Task ListsTheSandboxTestersOfTheTeam()
    {
        var (client, handler) = GetClientWithBody(
            """
            {"data":[{"type":"sandboxTesters","id":"47be9e57-1a3f-49c2-8ce7-af27a977ebb0","attributes":{"firstName":"Anne","lastName":"Johnson",
            "acAccountName":"annejohnson1@example.com","territory":"USA","applePayCompatible":true,"interruptPurchases":false,
            "subscriptionRenewalRate":"MONTHLY_RENEWAL_EVERY_FIVE_MINUTES"}}],
            "links":{"self":"https://api.appstoreconnect.apple.com/v2/sandboxTesters"},"meta":{"paging":{"total":1,"limit":50}}}
            """);

        var response = await client.ListSandboxTestersAsync(
            new AppStoreConnectQuery().Limit(200),
            TestContext.Current.CancellationToken);

        Assert.Equal(HttpMethod.Get, handler.CapturedRequest!.Method);
        Assert.Equal(BaseUrl + "/v2/sandboxTesters?limit=200", handler.CapturedRequest.RequestUri!.ToString());
        Assert.Equal(1, response.Meta!.Paging!.Total);

        var tester = Assert.Single(response.Data);
        Assert.Equal("sandboxTesters", tester.Type);
        Assert.Equal(TesterId, tester.Id);

        var attributes = tester.Attributes!;
        Assert.Equal("Anne", attributes.FirstName);
        Assert.Equal("Johnson", attributes.LastName);
        Assert.Equal("annejohnson1@example.com", attributes.AcAccountName);
        Assert.Equal(TerritoryCode.Usa, attributes.Territory);
        Assert.True(attributes.ApplePayCompatible);
        Assert.False(attributes.InterruptPurchases);
        Assert.Equal(SandboxTesterSubscriptionRenewalRate.MonthlyRenewalEveryFiveMinutes, attributes.SubscriptionRenewalRate);
    }

    [Fact]
    public async Task ChangesASandboxTester()
    {
        var (client, handler) = GetClientWithBody(
            """
            {"data":{"type":"sandboxTesters","id":"47be9e57-1a3f-49c2-8ce7-af27a977ebb0","attributes":{"territory":"CAN",
            "interruptPurchases":true,"subscriptionRenewalRate":"MONTHLY_RENEWAL_EVERY_THIRTY_MINUTES"}}}
            """);

        var response = await client.UpdateSandboxTesterAsync(
            TesterId,
            new SandboxTesterV2UpdateRequest
            {
                Data = new SandboxTesterV2UpdateRequestData
                {
                    Id = TesterId,
                    Attributes = new SandboxTesterV2UpdateRequestDataAttributes
                    {
                        Territory = TerritoryCode.Can,
                        InterruptPurchases = true,
                        SubscriptionRenewalRate = SandboxTesterSubscriptionRenewalRate.MonthlyRenewalEveryThirtyMinutes
                    }
                }
            },
            TestContext.Current.CancellationToken);

        AssertSentJson(
            handler,
            HttpMethod.Patch,
            "/v2/sandboxTesters/" + TesterId,
            """
            {"data":{"type":"sandboxTesters","id":"47be9e57-1a3f-49c2-8ce7-af27a977ebb0","attributes":{"territory":"CAN",
            "interruptPurchases":true,"subscriptionRenewalRate":"MONTHLY_RENEWAL_EVERY_THIRTY_MINUTES"}}}
            """);
        Assert.Equal(TerritoryCode.Can, response.Data.Attributes!.Territory);
        Assert.True(response.Data.Attributes.InterruptPurchases);
    }

    [Fact]
    public async Task ClearsThePurchasesOfSandboxTesters()
    {
        var (client, handler) = GetClientWithBody(
            """
            {"data":{"type":"sandboxTestersClearPurchaseHistoryRequest","id":"c47f2eda-042e-4f4b-9bb9-ded24c507e41","links":{
            "self":"https://api.appstoreconnect.apple.com/v2/sandboxTestersClearPurchaseHistoryRequest/c47f2eda-042e-4f4b-9bb9-ded24c507e41"}},
            "links":{"self":"https://api.appstoreconnect.apple.com/v2/sandboxTestersClearPurchaseHistoryRequest"}}
            """,
            HttpStatusCode.Created);

        var response = await client.CreateSandboxTestersClearPurchaseHistoryRequestAsync(
            new SandboxTestersClearPurchaseHistoryRequestV2CreateRequest
            {
                Data = new SandboxTestersClearPurchaseHistoryRequestV2CreateRequestData
                {
                    Relationships = new SandboxTestersClearPurchaseHistoryRequestV2CreateRequestDataRelationships
                    {
                        SandboxTesters = RelationshipDeclarationList.To("sandboxTesters", TesterId)
                    }
                }
            },
            TestContext.Current.CancellationToken);

        AssertSentJson(
            handler,
            HttpMethod.Post,
            "/v2/sandboxTestersClearPurchaseHistoryRequest",
            """
            {"data":{"type":"sandboxTestersClearPurchaseHistoryRequest","relationships":{"sandboxTesters":{"data":[
            {"id":"47be9e57-1a3f-49c2-8ce7-af27a977ebb0","type":"sandboxTesters"}]}}}}
            """);
        Assert.Equal("sandboxTestersClearPurchaseHistoryRequest", response.Data.Type);
        Assert.Equal("c47f2eda-042e-4f4b-9bb9-ded24c507e41", response.Data.Id);
        Assert.EndsWith("/c47f2eda-042e-4f4b-9bb9-ded24c507e41", response.Data.Links!.Self);
    }
}
