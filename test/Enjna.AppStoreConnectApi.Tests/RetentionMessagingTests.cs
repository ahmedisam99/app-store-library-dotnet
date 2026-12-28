using System;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Enjna.AppStoreConnectApi.Models;
using Enjna.AppStoreConnectApi.Models.Enums;
using Xunit;

namespace Enjna.AppStoreConnectApi.Tests;

/// <summary>
/// The request bodies are the ones in Apple's article on setting up retention messaging.
/// </summary>
public class RetentionMessagingTests
{
    private const string BaseUrl = "https://api.appstoreconnect.apple.com";

    private const string ListResponse =
        """{"data":[{"type":"things","id":"first"}],"links":{"self":"https://api.appstoreconnect.apple.com/v1/self"}}""";

    [Fact]
    public async Task CreatesAMessage()
    {
        var (client, handler) = TestUtilities.GetClientWithBody(
            """{"data":{"type":"retentionMessages","id":"9137205548","attributes":{"referenceName":"exa-winter-stay-with-us"}}}""",
            HttpStatusCode.Created);

        var response = await client.CreateRetentionMessageAsync(
            new RetentionMessageCreateRequest
            {
                Data = new RetentionMessageCreateRequestData
                {
                    Attributes = new RetentionMessageCreateRequestDataAttributes { ReferenceName = "exa-winter-stay-with-us" },
                    Relationships = new RetentionMessageCreateRequestDataRelationships
                    {
                        App = RelationshipDeclaration.To("apps", "6446671421")
                    }
                }
            },
            TestContext.Current.CancellationToken);

        AssertSent(handler, HttpMethod.Post, "/v1/retentionMessages", "models.retentionMessageCreateRequest.json");
        Assert.Equal("9137205548", response.Data.Id);
        Assert.Equal("exa-winter-stay-with-us", response.Data.Attributes!.ReferenceName);
    }

    [Fact]
    public async Task CreatesAVersion()
    {
        var (client, handler) = TestUtilities.GetClientWithBody(
            """{"data":{"type":"retentionMessageVersions","id":"4820193376","attributes":{"state":"PREPARE_FOR_SUBMISSION"}}}""",
            HttpStatusCode.Created);

        var response = await client.CreateRetentionMessageVersionAsync(
            new RetentionMessageVersionCreateRequest
            {
                Data = new RetentionMessageVersionCreateRequestData
                {
                    Relationships = new RetentionMessageVersionCreateRequestDataRelationships
                    {
                        RetentionMessage = RelationshipDeclaration.To("retentionMessages", "9137205548"),
                        Placement = RelationshipDeclaration.To("appAssetLibraryPlacements", "c3a1f0e2-6b7d-4e55-9a0c-2f4d8b1e7a90")
                    }
                }
            },
            TestContext.Current.CancellationToken);

        AssertSent(handler, HttpMethod.Post, "/v1/retentionMessageVersions", "models.retentionMessageVersionCreateRequest.json");
        Assert.Equal("4820193376", response.Data.Id);
        Assert.Equal(RetentionMessageVersionState.PrepareForSubmission, response.Data.Attributes!.State);
    }

    [Fact]
    public async Task CreatesALocalization()
    {
        var (client, handler) = TestUtilities.GetClientWithBody(
            """
            {"data":{"type":"retentionMessageLocalizations","id":"loc-1","attributes":{"locale":"en-US",
            "header":"Your cortado is waiting","body":"Stay subscribed and keep your daily cortado coming."}}}
            """,
            HttpStatusCode.Created);

        var response = await client.CreateRetentionMessageLocalizationAsync(
            new RetentionMessageLocalizationCreateRequest
            {
                Data = new RetentionMessageLocalizationCreateRequestData
                {
                    Attributes = new RetentionMessageLocalizationCreateRequestDataAttributes
                    {
                        Locale = "en-US",
                        Header = "Your cortado is waiting",
                        Body = "Stay subscribed and keep your daily cortado coming."
                    },
                    Relationships = new RetentionMessageLocalizationCreateRequestDataRelationships
                    {
                        RetentionMessageVersion = RelationshipDeclaration.To("retentionMessageVersions", "4820193376")
                    }
                }
            },
            TestContext.Current.CancellationToken);

        AssertSent(handler, HttpMethod.Post, "/v1/retentionMessageLocalizations", "models.retentionMessageLocalizationCreateRequest.json");
        Assert.Equal("en-US", response.Data.Attributes!.Locale);
        Assert.Equal("Your cortado is waiting", response.Data.Attributes.Header);
        Assert.Equal("Stay subscribed and keep your daily cortado coming.", response.Data.Attributes.Body);
    }

    [Fact]
    public async Task UpdatesOnlyTheTextThatIsAssigned()
    {
        var (client, handler) = TestUtilities.GetClientWithBody("""{"data":{"type":"retentionMessageLocalizations","id":"loc-1"}}""");

        await client.UpdateRetentionMessageLocalizationAsync(
            "loc-1",
            new RetentionMessageLocalizationUpdateRequest
            {
                Data = new RetentionMessageLocalizationUpdateRequestData
                {
                    Id = "loc-1",
                    Attributes = new RetentionMessageLocalizationUpdateRequestDataAttributes { Header = "Still waiting" }
                }
            },
            TestContext.Current.CancellationToken);

        Assert.Equal(HttpMethod.Patch, handler.CapturedRequest!.Method);
        Assert.Equal(BaseUrl + "/v1/retentionMessageLocalizations/loc-1", handler.CapturedRequest.RequestUri!.ToString());
        TestUtilities.AssertJsonEquivalent(
            """{"data":{"type":"retentionMessageLocalizations","id":"loc-1","attributes":{"header":"Still waiting"}}}""",
            handler.CapturedRequestBody);
    }

    [Fact]
    public async Task CreatesAnOfferWithItsPrices()
    {
        var (client, handler) = TestUtilities.GetClientWithBody(
            """
            {"data":{"type":"retentionOffers","id":"7710428835","attributes":{"referenceName":"exa-winter-one-month-offer",
            "offerId":"exa_winter_one_month","duration":"ONE_MONTH","offerMode":"PAY_UP_FRONT","periodCount":1,
            "customerEligibilityPaidSubscriptionDurationInMonths":3,"customerEligibilityWaitBetweenOffersInMonths":6,
            "targetSubscriptionPlanType":"UPFRONT"}}}
            """,
            HttpStatusCode.Created);

        var response = await client.CreateRetentionOfferAsync(
            new RetentionOfferCreateRequest
            {
                Data = new RetentionOfferCreateRequestData
                {
                    Attributes = new RetentionOfferCreateRequestDataAttributes
                    {
                        ReferenceName = "exa-winter-one-month-offer",
                        OfferId = "exa_winter_one_month",
                        Duration = SubscriptionOfferDuration.OneMonth,
                        OfferMode = SubscriptionOfferMode.PayUpFront,
                        PeriodCount = 1,
                        CustomerEligibilityPaidSubscriptionDurationInMonths = 3,
                        CustomerEligibilityWaitBetweenOffersInMonths = 6,
                        TargetSubscriptionPlanType = SubscriptionPlanType.Upfront
                    },
                    Relationships = new RetentionOfferCreateRequestDataRelationships
                    {
                        Subscription = RelationshipDeclaration.To("subscriptions", "6446671421"),
                        Prices = RelationshipDeclarationList.To("retentionOfferPrices", "${price1}")
                    }
                },
                Included =
                [
                    new RetentionOfferPriceInlineCreate
                    {
                        Id = "${price1}",
                        Relationships = new RetentionOfferPriceInlineCreateRelationships
                        {
                            SubscriptionPricePoint = RelationshipDeclaration.To(
                                "subscriptionPricePoints",
                                "eyJzIjoiNjQ0NjY3MTQyMSIsInQiOiJVU0EiLCJwIjoiMTAwMDEifQ")
                        }
                    }
                ]
            },
            TestContext.Current.CancellationToken);

        AssertSent(handler, HttpMethod.Post, "/v1/retentionOffers", "models.retentionOfferCreateRequest.json");

        var offer = response.Data.Attributes!;
        Assert.Equal("exa-winter-one-month-offer", offer.ReferenceName);
        Assert.Equal("exa_winter_one_month", offer.OfferId);
        Assert.Equal(SubscriptionOfferDuration.OneMonth, offer.Duration);
        Assert.Equal(SubscriptionOfferMode.PayUpFront, offer.OfferMode);
        Assert.Equal(1, offer.PeriodCount);
        Assert.Equal(3, offer.CustomerEligibilityPaidSubscriptionDurationInMonths);
        Assert.Equal(6, offer.CustomerEligibilityWaitBetweenOffersInMonths);
        Assert.Equal(SubscriptionPlanType.Upfront, offer.TargetSubscriptionPlanType);
    }

    [Fact]
    public async Task ClearsTheWaitBetweenOffers()
    {
        var (client, handler) = TestUtilities.GetClientWithBody("""{"data":{"type":"retentionOffers","id":"7710428835"}}""");

        await client.UpdateRetentionOfferAsync(
            "7710428835",
            new RetentionOfferUpdateRequest
            {
                Data = new RetentionOfferUpdateRequestData
                {
                    Id = "7710428835",
                    Attributes = new RetentionOfferUpdateRequestDataAttributes
                    {
                        CustomerEligibilityPaidSubscriptionDurationInMonths = 12,
                        CustomerEligibilityWaitBetweenOffersInMonths = null
                    }
                }
            },
            TestContext.Current.CancellationToken);

        Assert.Equal(HttpMethod.Patch, handler.CapturedRequest!.Method);
        Assert.Equal(BaseUrl + "/v1/retentionOffers/7710428835", handler.CapturedRequest.RequestUri!.ToString());
        TestUtilities.AssertJsonEquivalent(
            """
            {"data":{"type":"retentionOffers","id":"7710428835","attributes":{
            "customerEligibilityPaidSubscriptionDurationInMonths":12,"customerEligibilityWaitBetweenOffersInMonths":null}}}
            """,
            handler.CapturedRequestBody);
    }

    [Fact]
    public async Task AssignsTheMessageAndOffersOfASubscription()
    {
        var handler = new TestHttpMessageHandler().EnqueueEmpty().EnqueueEmpty().EnqueueEmpty();
        var client = TestUtilities.CreateClient(handler);
        var token = TestContext.Current.CancellationToken;

        await client.ReplaceRetentionMessageForSubscriptionAsync("6446671421", "9137205548", token);
        await client.AddRetentionMessageOffersToSubscriptionAsync("6446671421", ["7710428835"], token);
        await client.RemoveRetentionMessageOffersFromSubscriptionAsync("6446671421", ["7710428835"], token);

        const string offers = """{"data":[{"type":"retentionOffers","id":"7710428835"}]}""";
        Assert.Equal([HttpMethod.Patch, HttpMethod.Post, HttpMethod.Delete], handler.CapturedRequests.Select(request => request.Method));
        Assert.Equal(
            [
                BaseUrl + "/v1/subscriptions/6446671421/relationships/retentionMessage",
                BaseUrl + "/v1/subscriptions/6446671421/relationships/retentionMessageOffers",
                BaseUrl + "/v1/subscriptions/6446671421/relationships/retentionMessageOffers"
            ],
            handler.CapturedRequests.Select(request => request.RequestUri!.ToString()));
        TestUtilities.AssertJsonEquivalent("""{"data":{"type":"retentionMessages","id":"9137205548"}}""", handler.CapturedRequestBodies[0]);
        TestUtilities.AssertJsonEquivalent(offers, handler.CapturedRequestBodies[1]);
        TestUtilities.AssertJsonEquivalent(offers, handler.CapturedRequestBodies[2]);
    }

    [Fact]
    public async Task ReadsEveryRouteWithItsQuery()
    {
        var query = new AppStoreConnectQuery().Limit(5);

        await AssertList("/v1/apps/1/retentionMessages", (client, token) => client.ListRetentionMessagesForAppAsync("1", query, token));
        await AssertList("/v1/apps/1/relationships/retentionMessages", (client, token) => client.ListRetentionMessageIdsForAppAsync("1", query, token));
        await AssertList("/v1/retentionMessages/1/subscriptions", (client, token) => client.ListSubscriptionsForRetentionMessageAsync("1", query, token));
        await AssertList("/v1/retentionMessages/1/relationships/subscriptions", (client, token) => client.ListSubscriptionIdsForRetentionMessageAsync("1", query, token));
        await AssertList("/v1/retentionMessages/1/versions", (client, token) => client.ListVersionsForRetentionMessageAsync("1", query, token));
        await AssertList("/v1/retentionMessages/1/relationships/versions", (client, token) => client.ListVersionIdsForRetentionMessageAsync("1", query, token));
        await AssertList("/v1/retentionMessageVersions/1/localizations", (client, token) => client.ListLocalizationsForRetentionMessageVersionAsync("1", query, token));
        await AssertList("/v1/retentionMessageVersions/1/relationships/localizations", (client, token) => client.ListLocalizationIdsForRetentionMessageVersionAsync("1", query, token));
        await AssertList("/v1/subscriptions/1/retentionMessageOffers", (client, token) => client.ListRetentionMessageOffersForSubscriptionAsync("1", query, token));
        await AssertList("/v1/subscriptions/1/relationships/retentionMessageOffers", (client, token) => client.ListRetentionMessageOfferIdsForSubscriptionAsync("1", query, token));
        await AssertList("/v1/subscriptions/1/retentionOffers", (client, token) => client.ListRetentionOffersForSubscriptionAsync("1", query, token));
        await AssertList("/v1/subscriptions/1/relationships/retentionOffers", (client, token) => client.ListRetentionOfferIdsForSubscriptionAsync("1", query, token));
        await AssertList("/v1/retentionOffers/1/prices", (client, token) => client.ListPricesForRetentionOfferAsync("1", query, token));
        await AssertList("/v1/retentionOffers/1/relationships/prices", (client, token) => client.ListPriceIdsForRetentionOfferAsync("1", query, token));

        await AssertRead("/v1/retentionMessages/1?limit=5", (client, token) => client.GetRetentionMessageAsync("1", query, token));
        await AssertRead("/v1/retentionMessageVersions/1?limit=5", (client, token) => client.GetRetentionMessageVersionAsync("1", query, token));
        await AssertRead("/v1/retentionMessageLocalizations/1?limit=5", (client, token) => client.GetRetentionMessageLocalizationAsync("1", query, token));
        await AssertRead("/v1/retentionOffers/1?limit=5", (client, token) => client.GetRetentionOfferAsync("1", query, token));
        await AssertRead("/v1/subscriptions/1/retentionMessage?limit=5", (client, token) => client.GetRetentionMessageForSubscriptionAsync("1", query, token));
        await AssertRead("/v1/subscriptions/1/relationships/retentionMessage", (client, token) => client.GetRetentionMessageIdForSubscriptionAsync("1", token));
        await AssertRead("/v1/retentionMessageVersions/1/placement?limit=5", (client, token) => client.GetPlacementForRetentionMessageVersionAsync("1", query, token));
        await AssertRead("/v1/retentionMessageVersions/1/relationships/placement", (client, token) => client.GetPlacementIdForRetentionMessageVersionAsync("1", token));
    }

    [Fact]
    public async Task DeletesWithoutABody()
    {
        await AssertDelete("/v1/retentionMessages/1", (client, token) => client.DeleteRetentionMessageAsync("1", token));
        await AssertDelete("/v1/retentionMessageLocalizations/1", (client, token) => client.DeleteRetentionMessageLocalizationAsync("1", token));
        await AssertDelete("/v1/retentionOffers/1", (client, token) => client.DeleteRetentionOfferAsync("1", token));
    }

    [Fact]
    public async Task DecodesAnUnknownVersionState()
    {
        var (client, _) = TestUtilities.GetClientWithBody(
            """{"data":{"type":"retentionMessageVersions","id":"1","attributes":{"state":"SOMETHING_NEW"}}}""");

        var response = await client.GetRetentionMessageVersionAsync("1", cancellationToken: TestContext.Current.CancellationToken);

        Assert.Equal(RetentionMessageVersionState._Unmapped, response.Data.Attributes!.State);
    }

    private static void AssertSent(TestHttpMessageHandler handler, HttpMethod method, string path, string expectedBody)
    {
        Assert.Equal(method, handler.CapturedRequest!.Method);
        Assert.Equal(BaseUrl + path, handler.CapturedRequest.RequestUri!.ToString());
        TestUtilities.AssertJsonEquivalent(TestUtilities.ReadResourceAsString(expectedBody), handler.CapturedRequestBody);
    }

    private static async Task AssertList<T>(
        string path,
        Func<AppStoreConnectAPIClient, CancellationToken, Task<ResourceListResponse<T>>> call) where T : class
    {
        var (client, handler) = TestUtilities.GetClientWithBody(ListResponse);

        var response = await call(client, TestContext.Current.CancellationToken);

        Assert.Single(response.Data);
        Assert.Equal(HttpMethod.Get, handler.CapturedRequest!.Method);
        Assert.Equal(BaseUrl + path + "?limit=5", handler.CapturedRequest.RequestUri!.ToString());
    }

    private static async Task AssertRead<T>(
        string path,
        Func<AppStoreConnectAPIClient, CancellationToken, Task<ResourceResponse<T>>> call) where T : class
    {
        var (client, handler) = TestUtilities.GetClientWithBody("""{"data":{"type":"things","id":"first"}}""");

        var response = await call(client, TestContext.Current.CancellationToken);

        Assert.NotNull(response.Data);
        Assert.Equal(HttpMethod.Get, handler.CapturedRequest!.Method);
        Assert.Equal(BaseUrl + path, handler.CapturedRequest.RequestUri!.ToString());
    }

    private static async Task AssertDelete(string path, Func<AppStoreConnectAPIClient, CancellationToken, Task> call)
    {
        var (client, handler) = TestUtilities.GetClientWithJson(null, HttpStatusCode.NoContent);

        await call(client, TestContext.Current.CancellationToken);

        Assert.Equal(HttpMethod.Delete, handler.CapturedRequest!.Method);
        Assert.Equal(BaseUrl + path, handler.CapturedRequest.RequestUri!.ToString());
        Assert.Null(handler.CapturedRequestBody);
    }
}
