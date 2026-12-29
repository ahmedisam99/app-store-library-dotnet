using System;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using Enjna.AppStoreConnectApi.Models;
using Enjna.AppStoreConnectApi.Models.Enums;
using Xunit;

namespace Enjna.AppStoreConnectApi.Tests;

public class SubscriptionPricingTests
{
    [Fact]
    public async Task DecodesPricePointAttributes()
    {
        var (client, handler) = TestUtilities.GetClientWithJson("models.subscriptionPricePointsResponse.json");

        var response = await client.ListPricePointsForSubscriptionAsync(
            "6446075067",
            cancellationToken: TestContext.Current.CancellationToken);

        Assert.Equal(HttpMethod.Get, handler.CapturedRequest!.Method);
        Assert.Equal(
            "https://api.appstoreconnect.apple.com/v1/subscriptions/6446075067/pricePoints",
            handler.CapturedRequest.RequestUri!.ToString());

        var pricePoints = response.Data;
        Assert.Equal(2, pricePoints.Length);
        Assert.Equal("subscriptionPricePoints", pricePoints[0].Type);

        var unitedStates = pricePoints[0].Attributes!;
        Assert.Equal("9.99", unitedStates.CustomerPrice);
        Assert.Equal("6.99", unitedStates.Proceeds);
        Assert.Equal("8.49", unitedStates.ProceedsYear2);
        Assert.Equal("USA", pricePoints[0].Relationships!["territory"].ToOne()!.Id);

        var canada = pricePoints[1].Attributes!;
        Assert.Equal("12.99", canada.CustomerPrice);
        Assert.Equal("CAN", pricePoints[1].Relationships!["territory"].ToOne()!.Id);

        Assert.Equal(175, response.Meta!.Paging.Total);
        Assert.Equal(2, response.Meta.Paging.Limit);
    }

    [Fact]
    public async Task DecodesSubscriptionPriceAttributes()
    {
        var (client, handler) = TestUtilities.GetClientWithJson("models.subscriptionPricesResponse.json");

        var response = await client.ListPricesForSubscriptionAsync(
            "6446075067",
            cancellationToken: TestContext.Current.CancellationToken);

        Assert.Equal(
            "https://api.appstoreconnect.apple.com/v1/subscriptions/6446075067/prices",
            handler.CapturedRequest!.RequestUri!.ToString());

        var prices = response.Data;
        var monthly = prices[0].Attributes!;
        Assert.Equal(new DateOnly(2024, 3, 1), monthly.StartDate);
        Assert.False(monthly.Preserved);
        Assert.Equal(SubscriptionPlanType.Monthly, monthly.PlanType);
        Assert.Equal(
            "eyJzIjoiNjQ0NjA3NTA2NyIsInAiOiIxMDAwMSIsInQiOiJVU0EifQ",
            prices[0].Relationships!["subscriptionPricePoint"].ToOne()!.Id);

        var upfront = prices[1].Attributes!;
        Assert.Null(upfront.StartDate);
        Assert.True(upfront.Preserved);
        Assert.Equal(SubscriptionPlanType.Upfront, upfront.PlanType);
    }

    [Fact]
    public async Task SendsCommaJoinedFilterValues()
    {
        var (client, handler) = TestUtilities.GetClientWithJson("models.subscriptionPricesResponse.json");

        var query = new AppStoreConnectQuery()
            .Filter("territory", "USA", "CAN")
            .Filter("planType", "MONTHLY")
            .Limit(200);

        await client.ListPricesForSubscriptionAsync("6446075067", query, TestContext.Current.CancellationToken);

        var url = Uri.UnescapeDataString(handler.CapturedRequest!.RequestUri!.ToString());
        Assert.Contains("filter[territory]=USA,CAN", url);
        Assert.Contains("filter[planType]=MONTHLY", url);
        Assert.Contains("limit=200", url);
    }

    [Fact]
    public async Task SendsPriceCreateUrlAndBody()
    {
        var (client, handler) = TestUtilities.GetClientWithJson(
            "models.subscriptionPriceCreateResponse.json",
            HttpStatusCode.Created);

        var request = new SubscriptionPriceCreateRequest
        {
            Data = new SubscriptionPriceCreateRequestData
            {
                Attributes = new SubscriptionPriceCreateRequestDataAttributes
                {
                    StartDate = new DateOnly(2025, 1, 15),
                    PreserveCurrentPrice = true,
                    PlanType = SubscriptionPlanType.Upfront
                },
                Relationships = new SubscriptionPriceCreateRequestDataRelationships
                {
                    Subscription = RelationshipDeclaration.To("subscriptions", "6446075067"),
                    Territory = RelationshipDeclaration.To("territories", "DEU"),
                    SubscriptionPricePoint = RelationshipDeclaration.To(
                        "subscriptionPricePoints",
                        "eyJzIjoiNjQ0NjA3NTA2NyIsInAiOiIxMDAwMSIsInQiOiJERVUifQ")
                }
            }
        };

        var response = await client.CreateSubscriptionPriceAsync(request, TestContext.Current.CancellationToken);

        Assert.Equal(HttpMethod.Post, handler.CapturedRequest!.Method);
        Assert.Equal(
            "https://api.appstoreconnect.apple.com/v1/subscriptionPrices",
            handler.CapturedRequest.RequestUri!.ToString());

        using var body = JsonDocument.Parse(handler.CapturedRequestBody!);
        var data = body.RootElement.GetProperty("data");
        Assert.Equal("subscriptionPrices", data.GetProperty("type").GetString());

        var attributes = data.GetProperty("attributes");
        Assert.Equal("2025-01-15", attributes.GetProperty("startDate").GetString());
        Assert.True(attributes.GetProperty("preserveCurrentPrice").GetBoolean());
        Assert.Equal("UPFRONT", attributes.GetProperty("planType").GetString());

        var relationships = data.GetProperty("relationships");
        Assert.Equal(
            "6446075067",
            relationships.GetProperty("subscription").GetProperty("data").GetProperty("id").GetString());
        Assert.Equal(
            "territories",
            relationships.GetProperty("territory").GetProperty("data").GetProperty("type").GetString());
        Assert.Equal(
            "eyJzIjoiNjQ0NjA3NTA2NyIsInAiOiIxMDAwMSIsInQiOiJERVUifQ",
            relationships.GetProperty("subscriptionPricePoint").GetProperty("data").GetProperty("id").GetString());

        Assert.Equal(new DateOnly(2025, 1, 15), response.Data.Attributes!.StartDate);
    }

    [Fact]
    public async Task DeletesSubscriptionPriceWithoutBodyOrResponse()
    {
        var (client, handler) = TestUtilities.GetClientWithJson(null, HttpStatusCode.NoContent);

        await client.DeleteSubscriptionPriceAsync(
            "eyJzIjoiNjQ0NjA3NTA2NyIsInQiOiJERVUifQ",
            TestContext.Current.CancellationToken);

        Assert.Equal(HttpMethod.Delete, handler.CapturedRequest!.Method);
        Assert.Equal(
            "https://api.appstoreconnect.apple.com/v1/subscriptionPrices/eyJzIjoiNjQ0NjA3NTA2NyIsInQiOiJERVUifQ",
            handler.CapturedRequest.RequestUri!.ToString());
        Assert.Null(handler.CapturedRequestBody);
    }

    [Fact]
    public async Task DecodesIntroductoryOfferAttributes()
    {
        var (client, handler) = TestUtilities.GetClientWithJson("models.subscriptionIntroductoryOffersResponse.json");

        var response = await client.ListIntroductoryOffersForSubscriptionAsync(
            "6446075067",
            cancellationToken: TestContext.Current.CancellationToken);

        Assert.Equal(
            "https://api.appstoreconnect.apple.com/v1/subscriptions/6446075067/introductoryOffers",
            handler.CapturedRequest!.RequestUri!.ToString());

        var offers = response.Data;
        Assert.Equal(2, offers.Length);

        var trial = offers[0].Attributes!;
        Assert.Equal(new DateOnly(2024, 6, 1), trial.StartDate);
        Assert.Equal(new DateOnly(2024, 9, 30), trial.EndDate);
        Assert.Equal(SubscriptionOfferDuration.ThreeDays, trial.Duration);
        Assert.Equal(SubscriptionOfferMode.FreeTrial, trial.OfferMode);
        Assert.Equal(1, trial.NumberOfPeriods);
        Assert.Equal(SubscriptionPlanType.Monthly, trial.TargetSubscriptionPlanType);
        Assert.Equal("USA", offers[0].Relationships!["territory"].ToOne()!.Id);

        var payAsYouGo = offers[1].Attributes!;
        Assert.Null(payAsYouGo.EndDate);
        Assert.Equal(SubscriptionOfferDuration.SixMonths, payAsYouGo.Duration);
        Assert.Equal(SubscriptionOfferMode.PayAsYouGo, payAsYouGo.OfferMode);
        Assert.Equal(6, payAsYouGo.NumberOfPeriods);
        Assert.Equal(SubscriptionPlanType.Upfront, payAsYouGo.TargetSubscriptionPlanType);
    }

    [Fact]
    public async Task DecodesPromotionalOfferAttributes()
    {
        var (client, handler) = TestUtilities.GetClientWithJson("models.subscriptionPromotionalOfferResponse.json");

        var response = await client.GetSubscriptionPromotionalOfferAsync(
            "c9d8e7f6-0001",
            cancellationToken: TestContext.Current.CancellationToken);

        Assert.Equal(
            "https://api.appstoreconnect.apple.com/v1/subscriptionPromotionalOffers/c9d8e7f6-0001",
            handler.CapturedRequest!.RequestUri!.ToString());

        var offer = response.Data;
        Assert.Equal("subscriptionPromotionalOffers", offer.Type);
        Assert.Equal("Welcome back", offer.Attributes!.Name);
        Assert.Equal("WELCOMEBACK", offer.Attributes.OfferCode);
        Assert.Equal(SubscriptionOfferDuration.TwoWeeks, offer.Attributes.Duration);
        Assert.Equal(SubscriptionOfferMode.PayUpFront, offer.Attributes.OfferMode);
        Assert.Equal(3, offer.Attributes.NumberOfPeriods);
        Assert.Equal(SubscriptionPlanType.Upfront, offer.Attributes.TargetSubscriptionPlanType);

        var prices = offer.Relationships!["prices"].ToMany();
        Assert.Single(prices);
        Assert.Equal("subscriptionPromotionalOfferPrices", prices[0].Type);
        Assert.Equal("eyJvIjoiYzlkOGU3ZjYtMDAwMSIsInQiOiJVU0EifQ", prices[0].Id);
    }

    [Fact]
    public async Task SendsPromotionalOfferIdInPatchBody()
    {
        var (client, handler) = TestUtilities.GetClientWithJson("models.subscriptionPromotionalOfferResponse.json");

        var request = new SubscriptionPromotionalOfferUpdateRequest
        {
            Data = new SubscriptionPromotionalOfferUpdateRequestData
            {
                Id = "c9d8e7f6-0001",
                Relationships = new SubscriptionPromotionalOfferUpdateRequestDataRelationships
                {
                    Prices = RelationshipDeclarationList.To(
                        "subscriptionPromotionalOfferPrices",
                        "price-usa",
                        "price-can")
                }
            }
        };

        await client.UpdateSubscriptionPromotionalOfferAsync(
            "c9d8e7f6-0001",
            request,
            TestContext.Current.CancellationToken);

        Assert.Equal(HttpMethod.Patch, handler.CapturedRequest!.Method);
        Assert.Equal(
            "https://api.appstoreconnect.apple.com/v1/subscriptionPromotionalOffers/c9d8e7f6-0001",
            handler.CapturedRequest.RequestUri!.ToString());

        using var body = JsonDocument.Parse(handler.CapturedRequestBody!);
        var data = body.RootElement.GetProperty("data");
        Assert.Equal("subscriptionPromotionalOffers", data.GetProperty("type").GetString());
        Assert.Equal("c9d8e7f6-0001", data.GetProperty("id").GetString());

        var prices = data.GetProperty("relationships").GetProperty("prices").GetProperty("data");
        Assert.Equal(2, prices.GetArrayLength());
        Assert.Equal("subscriptionPromotionalOfferPrices", prices[0].GetProperty("type").GetString());
        Assert.Equal("price-can", prices[1].GetProperty("id").GetString());
    }

    [Fact]
    public async Task DecodesWinBackOfferAttributes()
    {
        var (client, handler) = TestUtilities.GetClientWithJson("models.subscriptionWinBackOfferResponse.json");

        var response = await client.GetWinBackOfferAsync(
            "e1f2a3b4-0001",
            cancellationToken: TestContext.Current.CancellationToken);

        Assert.Equal(
            "https://api.appstoreconnect.apple.com/v1/winBackOffers/e1f2a3b4-0001",
            handler.CapturedRequest!.RequestUri!.ToString());

        var offer = response.Data.Attributes!;
        Assert.Equal("Lapsed annual win-back", offer.ReferenceName);
        Assert.Equal("winback_annual_2025", offer.OfferId);
        Assert.Equal(SubscriptionOfferDuration.OneMonth, offer.Duration);
        Assert.Equal(SubscriptionOfferMode.PayAsYouGo, offer.OfferMode);
        Assert.Equal(3, offer.PeriodCount);
        Assert.Equal(6, offer.CustomerEligibilityPaidSubscriptionDurationInMonths);
        Assert.Equal(2, offer.CustomerEligibilityTimeSinceLastSubscribedInMonths!.Minimum);
        Assert.Equal(12, offer.CustomerEligibilityTimeSinceLastSubscribedInMonths.Maximum);
        Assert.Equal(1, offer.CustomerEligibilityWaitBetweenOffersInMonths);
        Assert.Equal(new DateOnly(2025, 2, 1), offer.StartDate);
        Assert.Equal(new DateOnly(2025, 12, 31), offer.EndDate);
        Assert.Equal(WinBackOfferPriority.High, offer.Priority);
        Assert.Equal(WinBackOfferPromotionIntent.UseAutoGeneratedAssets, offer.PromotionIntent);
        Assert.Equal(SubscriptionPlanType.Monthly, offer.TargetSubscriptionPlanType);
    }

    [Fact]
    public async Task FallsBackToUnmappedForUnknownOfferEnumValues()
    {
        var (client, _) = TestUtilities.GetClientWithJson("models.subscriptionUnknownOfferEnumsResponse.json");

        var response = await client.GetSubscriptionPromotionalOfferAsync(
            "c9d8e7f6-9999",
            cancellationToken: TestContext.Current.CancellationToken);

        var offer = response.Data.Attributes!;

        Assert.Equal(SubscriptionOfferDuration._Unmapped, offer.Duration);
        Assert.Equal(SubscriptionOfferMode._Unmapped, offer.OfferMode);
        Assert.Equal(SubscriptionPlanType._Unmapped, offer.TargetSubscriptionPlanType);

        Assert.Equal("Offer from a newer API", offer.Name);
        Assert.Equal("FUTURE", offer.OfferCode);
    }

#pragma warning disable CS0618 // Apple deprecated subscription availabilities in 4.4; the library still supports them.
    [Fact]
    public async Task DecodesAvailabilityWithIncludedTerritories()
    {
        var (client, handler) = TestUtilities.GetClientWithJson("models.subscriptionAvailabilityResponse.json");

        var query = new AppStoreConnectQuery().Include("availableTerritories");

        var response = await client.GetSubscriptionAvailabilityAsync(
            "f0e9d8c7-0001",
            query,
            TestContext.Current.CancellationToken);

        var url = Uri.UnescapeDataString(handler.CapturedRequest!.RequestUri!.ToString());
        Assert.StartsWith(
            "https://api.appstoreconnect.apple.com/v1/subscriptionAvailabilities/f0e9d8c7-0001?",
            url);
        Assert.Contains("include=availableTerritories", url);

        Assert.True(response.Data.Attributes!.AvailableInNewTerritories);

        var territories = response.Data.Relationships!["availableTerritories"].ToMany();
        Assert.Equal(2, territories.Length);
        Assert.Equal("USA", territories[0].Id);
        Assert.Equal("JPN", territories[1].Id);

        Assert.True(response.TryGetIncluded<Territory>("territories", "JPN", out var japan));
        Assert.Equal("JPY", japan.Attributes!.Currency);
        Assert.False(response.TryGetIncluded<Territory>("territories", "DEU", out _));
    }
#pragma warning restore CS0618

    [Fact]
    public async Task DecodesPlanAvailabilityWithIncludedTerritories()
    {
        var (client, handler) = TestUtilities.GetClientWithJson("models.subscriptionPlanAvailabilityResponse.json");

        var query = new AppStoreConnectQuery().Include("availableTerritories");

        var response = await client.GetSubscriptionPlanAvailabilityAsync(
            "a1b2c3d4-0001",
            query,
            TestContext.Current.CancellationToken);

        var url = Uri.UnescapeDataString(handler.CapturedRequest!.RequestUri!.ToString());
        Assert.StartsWith(
            "https://api.appstoreconnect.apple.com/v1/subscriptionPlanAvailabilities/a1b2c3d4-0001?",
            url);
        Assert.Contains("include=availableTerritories", url);

        var planAvailability = response.Data;
        Assert.Equal("subscriptionPlanAvailabilities", planAvailability.Type);
        Assert.True(planAvailability.Attributes!.AvailableInNewTerritories);
        Assert.Equal(SubscriptionPlanType.Monthly, planAvailability.Attributes.PlanType);

        var territories = planAvailability.Relationships!["availableTerritories"].ToMany();
        Assert.Equal(2, territories.Length);
        Assert.Equal("USA", territories[0].Id);
        Assert.Equal("JPN", territories[1].Id);

        Assert.True(response.TryGetIncluded<Territory>("territories", "USA", out var unitedStates));
        Assert.Equal("USD", unitedStates.Attributes!.Currency);
    }

    [Fact]
    public async Task SendsPlanAvailabilityCreateUrlAndBody()
    {
        var (client, handler) = TestUtilities.GetClientWithJson(
            "models.subscriptionPlanAvailabilityResponse.json",
            HttpStatusCode.Created);

        var request = new SubscriptionPlanAvailabilityCreateRequest
        {
            Data = new SubscriptionPlanAvailabilityCreateRequestData
            {
                Attributes = new SubscriptionPlanAvailabilityCreateRequestDataAttributes
                {
                    AvailableInNewTerritories = true,
                    PlanType = SubscriptionPlanType.Monthly
                },
                Relationships = new SubscriptionPlanAvailabilityCreateRequestDataRelationships
                {
                    Subscription = RelationshipDeclaration.To("subscriptions", "6446075067"),
                    AvailableTerritories = RelationshipDeclarationList.To("territories", "USA", "JPN")
                }
            }
        };

        var response = await client.CreateSubscriptionPlanAvailabilityAsync(
            request,
            TestContext.Current.CancellationToken);

        Assert.Equal(HttpMethod.Post, handler.CapturedRequest!.Method);
        Assert.Equal(
            "https://api.appstoreconnect.apple.com/v1/subscriptionPlanAvailabilities",
            handler.CapturedRequest.RequestUri!.ToString());

        using var body = JsonDocument.Parse(handler.CapturedRequestBody!);
        var data = body.RootElement.GetProperty("data");
        Assert.Equal("subscriptionPlanAvailabilities", data.GetProperty("type").GetString());

        var attributes = data.GetProperty("attributes");
        Assert.True(attributes.GetProperty("availableInNewTerritories").GetBoolean());
        Assert.Equal("MONTHLY", attributes.GetProperty("planType").GetString());

        var relationships = data.GetProperty("relationships");
        Assert.Equal(
            "6446075067",
            relationships.GetProperty("subscription").GetProperty("data").GetProperty("id").GetString());

        var territories = relationships.GetProperty("availableTerritories").GetProperty("data");
        Assert.Equal(2, territories.GetArrayLength());
        Assert.Equal("territories", territories[0].GetProperty("type").GetString());
        Assert.Equal("USA", territories[0].GetProperty("id").GetString());
        Assert.Equal("JPN", territories[1].GetProperty("id").GetString());

        Assert.Equal(SubscriptionPlanType.Monthly, response.Data.Attributes!.PlanType);
    }

    [Fact]
    public async Task SendsAvailableTerritoriesLinkagesPatch()
    {
        var (client, handler) = TestUtilities.GetClientWithJson(null, HttpStatusCode.NoContent);

        await client.ReplaceAvailableTerritoriesForSubscriptionPlanAvailabilityAsync(
            "a1b2c3d4-0001",
            ["USA", "JPN", "DEU"],
            TestContext.Current.CancellationToken);

        Assert.Equal(HttpMethod.Patch, handler.CapturedRequest!.Method);
        Assert.Equal(
            "https://api.appstoreconnect.apple.com/v1/subscriptionPlanAvailabilities/a1b2c3d4-0001/relationships/availableTerritories",
            handler.CapturedRequest.RequestUri!.ToString());

        using var body = JsonDocument.Parse(handler.CapturedRequestBody!);
        var data = body.RootElement.GetProperty("data");
        Assert.Equal(3, data.GetArrayLength());
        Assert.Equal("territories", data[0].GetProperty("type").GetString());
        Assert.Equal("USA", data[0].GetProperty("id").GetString());
        Assert.Equal("DEU", data[2].GetProperty("id").GetString());
    }

    [Fact]
    public async Task ListsAdjustedEqualizationsForAPricePoint()
    {
        const string sourcePricePointId = "eyJzIjoiNjQ0NzQ5NzgzMiIsInQiOiJVU0EiLCJwIjoiMTAxMjcifQ";

        var (client, handler) = TestUtilities.GetClientWithJson("models.subscriptionAdjustedEqualizationsResponse.json");

        var query = new AppStoreConnectQuery()
            .Include("territory")
            .Fields("subscriptionPricePoints", "customerPrice", "territory")
            .Filter("planType", "MONTHLY")
            .Limit(200);

        var response = await client.ListAdjustedEqualizationsForSubscriptionPricePointAsync(
            sourcePricePointId,
            query,
            TestContext.Current.CancellationToken);

        Assert.Equal(HttpMethod.Get, handler.CapturedRequest!.Method);

        var url = Uri.UnescapeDataString(handler.CapturedRequest.RequestUri!.ToString());

        Assert.StartsWith(
            $"https://api.appstoreconnect.apple.com/v1/subscriptionPricePoints/{sourcePricePointId}/adjustedEqualizations?",
            url);
        Assert.Contains("include=territory", url);
        Assert.Contains("fields[subscriptionPricePoints]=customerPrice,territory", url);
        Assert.Contains("filter[planType]=MONTHLY", url);
        Assert.Contains("limit=200", url);

        Assert.Equal(2, response.Data.Length);
        Assert.Equal("subscriptionPricePoints", response.Data[0].Type);
        Assert.Equal("12.99", response.Data[0].Attributes!.CustomerPrice);
        Assert.Equal("9.09", response.Data[0].Attributes!.Proceeds);

        var japan = response.Data[1];
        var territory = japan.Relationships!["territory"].ToOne()!;

        Assert.Equal("1500", japan.Attributes!.CustomerPrice);
        Assert.True(response.TryGetIncluded<Territory>(territory.Type, territory.Id, out var included));
        Assert.Equal("JPY", included.Attributes!.Currency);

        Assert.Equal(174, response.Meta!.Paging.Total);
        Assert.NotNull(response.Links.Next);
    }

    [Fact]
    public async Task SendsThePlanTypeThatAdjustedEqualizationsRequire()
    {
        var (client, handler) = TestUtilities.GetClientWithJson("models.subscriptionAdjustedEqualizationsResponse.json");
        var query = new AppStoreConnectQuery().Filter("territory", "CAN");

        await client.ListAdjustedEqualizationsForSubscriptionPricePointAsync(
            "price-point",
            SubscriptionPlanType.Monthly,
            query,
            TestContext.Current.CancellationToken);

        var url = Uri.UnescapeDataString(handler.CapturedRequest!.RequestUri!.ToString());
        Assert.StartsWith("https://api.appstoreconnect.apple.com/v1/subscriptionPricePoints/price-point/adjustedEqualizations?", url);
        Assert.Contains("filter[planType]=MONTHLY", url);
        Assert.Contains("filter[territory]=CAN", url);
        Assert.Equal(["filter[territory]"], query.ToQueryParameters().Keys);
    }

    [Fact]
    public async Task RejectsAQueryThatSetsADifferentPlanType()
    {
        var (client, handler) = TestUtilities.GetClientWithJson("models.subscriptionAdjustedEqualizationsResponse.json");

        await Assert.ThrowsAsync<ArgumentException>(() => client.ListAdjustedEqualizationsForSubscriptionPricePointAsync(
            "price-point",
            SubscriptionPlanType.Monthly,
            new AppStoreConnectQuery().Filter("planType", "UPFRONT"),
            TestContext.Current.CancellationToken));

        Assert.Null(handler.CapturedRequest);
    }

    // The request bodies below are the ones in Apple's article on volume pricing.
    [Fact]
    public async Task CreatesAPriceWithItsTiers()
    {
        var (client, handler) = TestUtilities.GetClientWithJson("models.subscriptionPriceCreateResponse.json", HttpStatusCode.Created);

        await client.CreateSubscriptionPriceAsync(
            new SubscriptionPriceCreateRequest
            {
                Data = new SubscriptionPriceCreateRequestData
                {
                    Attributes = new SubscriptionPriceCreateRequestDataAttributes
                    {
                        StartDate = new DateOnly(2027, 3, 1),
                        PlanType = SubscriptionPlanType.Upfront,
                        PreserveCurrentPrice = false
                    },
                    Relationships = new SubscriptionPriceCreateRequestDataRelationships
                    {
                        Subscription = RelationshipDeclaration.To("subscriptions", "6447497832"),
                        SubscriptionPricePoint = RelationshipDeclaration.To(
                            "subscriptionPricePoints",
                            "eyJzIjoiNjQ0NzQ5NzgzMiIsInQiOiJVU0EiLCJwIjoiMTAxMjcifQ"),
                        AdditionalPriceTiers = RelationshipDeclarationList.To(
                            "subscriptionPriceTiers",
                            "${tier-2}",
                            "${tier-10}",
                            "${tier-50}")
                    }
                },
                Included =
                [
                    new SubscriptionPriceTierInlineCreate
                    {
                        Id = "${tier-2}",
                        Attributes = new SubscriptionPriceTierInlineCreateAttributes { MinQuantity = 2 },
                        Relationships = new SubscriptionPriceTierInlineCreateRelationships
                        {
                            SubscriptionPricePoint = RelationshipDeclaration.To("subscriptionPricePoints", "eyJzIjoiNjQ0NzQ5NzgzMiIsInQiOiJVU0EiLCJwIjoiMTAxMTUifQ")
                        }
                    },
                    new SubscriptionPriceTierInlineCreate
                    {
                        Id = "${tier-10}",
                        Attributes = new SubscriptionPriceTierInlineCreateAttributes { MinQuantity = 10 },
                        Relationships = new SubscriptionPriceTierInlineCreateRelationships
                        {
                            SubscriptionPricePoint = RelationshipDeclaration.To("subscriptionPricePoints", "eyJzIjoiNjQ0NzQ5NzgzMiIsInQiOiJVU0EiLCJwIjoiMTAxMDMifQ")
                        }
                    },
                    new SubscriptionPriceTierInlineCreate
                    {
                        Id = "${tier-50}",
                        Attributes = new SubscriptionPriceTierInlineCreateAttributes { MinQuantity = 50 },
                        Relationships = new SubscriptionPriceTierInlineCreateRelationships
                        {
                            SubscriptionPricePoint = RelationshipDeclaration.To("subscriptionPricePoints", "eyJzIjoiNjQ0NzQ5NzgzMiIsInQiOiJVU0EiLCJwIjoiMTAwOTEifQ")
                        }
                    }
                ]
            },
            TestContext.Current.CancellationToken);

        TestUtilities.AssertJsonEquivalent(
            TestUtilities.ReadResourceAsString("models.subscriptionPriceWithTiersCreateRequest.json"),
            handler.CapturedRequestBody);
    }

    [Fact]
    public async Task EqualizesTiersAcrossTerritories()
    {
        var (client, handler) = TestUtilities.GetClientWithJson(
            "models.subscriptionPriceTierEqualizationResponse.json",
            HttpStatusCode.Created);

        var response = await client.CreateSubscriptionPriceTierEqualizationAsync(
            new SubscriptionPriceTierEqualizationCreateRequest
            {
                Data = new SubscriptionPriceTierEqualizationCreateRequestData
                {
                    Attributes = new SubscriptionPriceTierEqualizationCreateRequestDataAttributes
                    {
                        AdditionalPriceTiers =
                        [
                            new ProposedSubscriptionPriceTier { MinQuantity = 2, SubscriptionPricePointId = "eyJzIjoiNjQ0NzQ5NzgzMiIsInQiOiJVU0EiLCJwIjoiMTAxMTUifQ" },
                            new ProposedSubscriptionPriceTier { MinQuantity = 10, SubscriptionPricePointId = "eyJzIjoiNjQ0NzQ5NzgzMiIsInQiOiJVU0EiLCJwIjoiMTAxMDMifQ" },
                            new ProposedSubscriptionPriceTier { MinQuantity = 50, SubscriptionPricePointId = "eyJzIjoiNjQ0NzQ5NzgzMiIsInQiOiJVU0EiLCJwIjoiMTAwOTEifQ" }
                        ]
                    },
                    Relationships = new SubscriptionPriceTierEqualizationCreateRequestDataRelationships
                    {
                        Subscription = RelationshipDeclaration.To("subscriptions", "6447497832"),
                        BasePricePoint = RelationshipDeclaration.To(
                            "subscriptionPricePoints",
                            "eyJzIjoiNjQ0NzQ5NzgzMiIsInQiOiJVU0EiLCJwIjoiMTAxMjcifQ")
                    }
                }
            },
            new AppStoreConnectQuery().Include("priceTierPricePoints"),
            TestContext.Current.CancellationToken);

        Assert.Equal(HttpMethod.Post, handler.CapturedRequest!.Method);
        Assert.Equal(
            "https://api.appstoreconnect.apple.com/v1/subscriptionPriceTierEqualizations?include=priceTierPricePoints",
            handler.CapturedRequest.RequestUri!.ToString());
        TestUtilities.AssertJsonEquivalent(
            TestUtilities.ReadResourceAsString("models.subscriptionPriceTierEqualizationCreateRequest.json"),
            handler.CapturedRequestBody);

        var canada = Assert.Single(response.Data.Attributes!.EqualizedPrices!);
        Assert.Equal("CAN", canada.TerritoryId);
        Assert.Equal("eyJzIjoiNjQ0NzQ5NzgzMiIsInQiOiJDQU4iLCJwIjoiMTAxNDIifQ", canada.BasePricePointId);
        Assert.Equal([2, 10, 50], canada.AdditionalPriceTiers!.Select(tier => tier.MinQuantity));
        Assert.All(canada.AdditionalPriceTiers!, tier => Assert.StartsWith("price-point-", tier.SubscriptionPricePointId));
        Assert.True(response.TryGetIncluded<SubscriptionPricePoint>("subscriptionPricePoints", canada.BasePricePointId!, out var pricePoint));
        Assert.Equal("12.99", pricePoint.Attributes!.CustomerPrice);
    }

    [Fact]
    public async Task PreviewsAPriceChange()
    {
        var (client, handler) = TestUtilities.GetClientWithBody(
            """
            {"data":{"type":"subscriptionPriceChangePreviews","id":"1","attributes":{"changeResults":[
            {"territoryId":"CAN","changeType":"INCREASE_PRESERVABLE"},{"territoryId":"USA","changeType":"DECREASE_NOT_PRESERVABLE"},
            {"territoryId":"DEU","changeType":"MIXED_NOT_PRESERVABLE"},{"territoryId":"JPN","changeType":"NO_CHANGE"}]}}}
            """,
            HttpStatusCode.Created);

        var expected = JsonDocument.Parse(TestUtilities.ReadResourceAsString("models.subscriptionPriceChangePreviewCreateRequest.json"));
        var tierIds = expected.RootElement.GetProperty("data").GetProperty("attributes").GetProperty("proposedChanges")[0]
            .GetProperty("additionalPriceTiers").EnumerateArray()
            .Select(tier => tier.GetProperty("subscriptionPricePointId").GetString()!)
            .ToArray();

        var response = await client.CreateSubscriptionPriceChangePreviewAsync(
            new SubscriptionPriceChangePreviewCreateRequest
            {
                Data = new SubscriptionPriceChangePreviewCreateRequestData
                {
                    Attributes = new SubscriptionPriceChangePreviewCreateRequestDataAttributes
                    {
                        ProposedChanges =
                        [
                            new SubscriptionPriceChangePreviewCreateRequestDataAttributesProposedChanges
                            {
                                TerritoryId = "CAN",
                                StartDate = new DateOnly(2027, 3, 1),
                                BasePricePointId = "eyJzIjoiNjQ0NzQ5NzgzMiIsInQiOiJDQU4iLCJwIjoiMTAxNDIifQ",
                                AdditionalPriceTiers =
                                [
                                    new ProposedSubscriptionPriceTier { MinQuantity = 2, SubscriptionPricePointId = tierIds[0] },
                                    new ProposedSubscriptionPriceTier { MinQuantity = 10, SubscriptionPricePointId = tierIds[1] },
                                    new ProposedSubscriptionPriceTier { MinQuantity = 50, SubscriptionPricePointId = tierIds[2] }
                                ]
                            }
                        ]
                    },
                    Relationships = new SubscriptionPriceChangePreviewCreateRequestDataRelationships
                    {
                        Subscription = RelationshipDeclaration.To("subscriptions", "6447497832")
                    }
                }
            },
            TestContext.Current.CancellationToken);

        Assert.Equal(HttpMethod.Post, handler.CapturedRequest!.Method);
        Assert.Equal(
            "https://api.appstoreconnect.apple.com/v1/subscriptionPriceChangePreviews",
            handler.CapturedRequest.RequestUri!.ToString());
        TestUtilities.AssertJsonEquivalent(expected.RootElement.GetRawText(), handler.CapturedRequestBody);

        Assert.Equal(["CAN", "USA", "DEU", "JPN"], response.Data.Attributes!.ChangeResults!.Select(result => result.TerritoryId));
        Assert.Equal(
            [
                SubscriptionPriceChangeType.IncreasePreservable,
                SubscriptionPriceChangeType.DecreaseNotPreservable,
                SubscriptionPriceChangeType.MixedNotPreservable,
                SubscriptionPriceChangeType.NoChange
            ],
            response.Data.Attributes.ChangeResults!.Select(result => result.ChangeType!.Value));
    }

    [Fact]
    public async Task ListsTheTiersOfASubscription()
    {
        var (client, handler) = TestUtilities.GetClientWithJson("models.subscriptionPriceTiersResponse.json");

        var response = await client.ListSubscriptionPriceTiersAsync(
            "6447497832",
            new AppStoreConnectQuery().Filter("territory", "USA").Include("subscriptionPricePoint"),
            TestContext.Current.CancellationToken);

        Assert.Equal(HttpMethod.Get, handler.CapturedRequest!.Method);
        var url = Uri.UnescapeDataString(handler.CapturedRequest.RequestUri!.ToString());
        Assert.StartsWith("https://api.appstoreconnect.apple.com/v1/subscriptionPriceTiers?", url);
        Assert.Contains("filter[subscription]=6447497832", url);
        Assert.Contains("filter[territory]=USA", url);
        Assert.Contains("include=subscriptionPricePoint", url);

        var tier = Assert.Single(response.Data);
        Assert.Equal(2, tier.Attributes!.MinQuantity);
        Assert.Equal("eyJzIjoiNjQ0NzQ5NzgzMiIsInQiOiJVU0EiLCJwIjoiMTAxMTUifQ", tier.Relationships!["subscriptionPricePoint"].ToOne()!.Id);
    }

    [Fact]
    public async Task ListsTheTiersOfOnePrice()
    {
        var body = TestUtilities.ReadResourceAsString("models.subscriptionPriceTiersResponse.json");
        var handler = new TestHttpMessageHandler().EnqueueJson(body).EnqueueJson(body);
        var client = TestUtilities.CreateClient(handler);

        await client.ListAdditionalPriceTiersForSubscriptionPriceAsync("price-1", cancellationToken: TestContext.Current.CancellationToken);
        var ids = await client.ListAdditionalPriceTierIdsForSubscriptionPriceAsync(
            "price-1",
            cancellationToken: TestContext.Current.CancellationToken);

        Assert.Equal(
            [
                "https://api.appstoreconnect.apple.com/v1/subscriptionPrices/price-1/additionalPriceTiers",
                "https://api.appstoreconnect.apple.com/v1/subscriptionPrices/price-1/relationships/additionalPriceTiers"
            ],
            handler.CapturedRequests.Select(request => request.RequestUri!.ToString()));
        Assert.All(handler.CapturedRequests, request => Assert.Equal(HttpMethod.Get, request.Method));
        Assert.Equal("subscriptionPriceTiers", Assert.Single(ids.Data).Type);
    }

    // A tier has to serialize by its own type in the update request's mixed array too.
    [Fact]
    public async Task UpdatesASubscriptionWithTiersAndMultiSeatSettings()
    {
        var (client, handler) = TestUtilities.GetClientWithJson("models.subscriptionResponse.json");

        await client.UpdateSubscriptionAsync(
            "6446671421",
            new SubscriptionUpdateRequest
            {
                Data = new SubscriptionUpdateRequestData
                {
                    Id = "6446671421",
                    Attributes = new SubscriptionUpdateRequestDataAttributes
                    {
                        MarketSettings = [SubscriptionMarket.AppStore, SubscriptionMarket.AppleBusiness, SubscriptionMarket.AppleSchool],
                        MultiSeatStatus = SubscriptionMultiSeatStatus.Enabled
                    },
                    Relationships = new SubscriptionUpdateRequestDataRelationships
                    {
                        RetentionMessage = RelationshipDeclaration.To("retentionMessages", "9137205548"),
                        RetentionMessageOffers = RelationshipDeclarationList.To("retentionOffers", "7710428835")
                    }
                },
                Included =
                [
                    new SubscriptionPriceInlineCreate
                    {
                        Id = "${price}",
                        Relationships = new SubscriptionPriceInlineCreateRelationships
                        {
                            AdditionalPriceTiers = RelationshipDeclarationList.To("subscriptionPriceTiers", "${tier-2}")
                        }
                    },
                    new SubscriptionPriceTierInlineCreate
                    {
                        Id = "${tier-2}",
                        Attributes = new SubscriptionPriceTierInlineCreateAttributes { MinQuantity = 2 },
                        Relationships = new SubscriptionPriceTierInlineCreateRelationships
                        {
                            SubscriptionPricePoint = RelationshipDeclaration.To("subscriptionPricePoints", "eyJzIjoiNjQ0NzQ5NzgzMiIsInQiOiJVU0EiLCJwIjoiMTAxMTUifQ")
                        }
                    }
                ]
            },
            TestContext.Current.CancellationToken);

        TestUtilities.AssertJsonEquivalent(
            """
            {
              "data": {
                "type": "subscriptions",
                "id": "6446671421",
                "attributes": { "marketSettings": ["APP_STORE", "APPLE_BUSINESS", "APPLE_SCHOOL"], "multiSeatStatus": "ENABLED" },
                "relationships": {
                  "retentionMessage": { "data": { "type": "retentionMessages", "id": "9137205548" } },
                  "retentionMessageOffers": { "data": [{ "type": "retentionOffers", "id": "7710428835" }] }
                }
              },
              "included": [
                {
                  "type": "subscriptionPrices",
                  "id": "${price}",
                  "relationships": { "additionalPriceTiers": { "data": [{ "type": "subscriptionPriceTiers", "id": "${tier-2}" }] } }
                },
                {
                  "type": "subscriptionPriceTiers",
                  "id": "${tier-2}",
                  "attributes": { "minQuantity": 2 },
                  "relationships": {
                    "subscriptionPricePoint": {
                      "data": { "type": "subscriptionPricePoints", "id": "eyJzIjoiNjQ0NzQ5NzgzMiIsInQiOiJVU0EiLCJwIjoiMTAxMTUifQ" }
                    }
                  }
                }
              ]
            }
            """,
            handler.CapturedRequestBody);
    }

    [Fact]
    public async Task DecodesMultiSeatSettings()
    {
        var (client, _) = TestUtilities.GetClientWithBody(
            """{"data":{"type":"subscriptions","id":"1","attributes":{"multiSeatStatus":"DISABLED","marketSettings":["APP_STORE","SOMETHING_NEW"]}}}""");

        var response = await client.GetSubscriptionAsync("1", cancellationToken: TestContext.Current.CancellationToken);

        Assert.Equal(SubscriptionMultiSeatStatus.Disabled, response.Data.Attributes!.MultiSeatStatus);
        Assert.Equal([SubscriptionMarket.AppStore, SubscriptionMarket._Unmapped], response.Data.Attributes.MarketSettings!);
    }

    [Fact]
    public async Task CancelsScheduledPrices()
    {
        await TestUtilities.AssertLinkage(
            HttpMethod.Delete,
            "/v1/subscriptions/1/relationships/prices",
            """{"data":[{"type":"subscriptionPrices","id":"price-1"},{"type":"subscriptionPrices","id":"price-2"}]}""",
            (client, token) => client.RemovePricesFromSubscriptionAsync("1", ["price-1", "price-2"], token));
    }

    [Fact]
    public async Task DeletesIntroductoryOffersOfASubscription()
    {
        await TestUtilities.AssertLinkage(
            HttpMethod.Delete,
            "/v1/subscriptions/1/relationships/introductoryOffers",
            """{"data":[{"type":"subscriptionIntroductoryOffers","id":"offer-1"},{"type":"subscriptionIntroductoryOffers","id":"offer-2"}]}""",
            (client, token) => client.RemoveIntroductoryOffersFromSubscriptionAsync("1", ["offer-1", "offer-2"], token));
    }
}
