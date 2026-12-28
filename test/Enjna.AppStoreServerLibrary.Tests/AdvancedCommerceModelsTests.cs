using System.Text.Json;
using System.Text.Json.Nodes;
using Enjna.AppStoreServerLibrary.Models;
using Enjna.AppStoreServerLibrary.Models.Enums;
using Xunit;

namespace Enjna.AppStoreServerLibrary.Tests;

public class AdvancedCommerceModelsTests
{
    private static T Deserialize<T>(string resourcePath)
    {
        var json = TestUtilities.ReadResourceAsString(resourcePath);
        var result = JsonSerializer.Deserialize<T>(json);
        Assert.NotNull(result);
        return result;
    }

    [Fact]
    public void DeserializesAdvancedCommerceDescriptors()
    {
        var model = Deserialize<AdvancedCommerceDescriptors>("models.advancedCommerceDescriptors.json");
        Assert.False(string.IsNullOrEmpty(model.Description));
        Assert.False(string.IsNullOrEmpty(model.DisplayName));
    }

    [Fact]
    public void DeserializesAdvancedCommerceOffer()
    {
        var model = Deserialize<AdvancedCommerceOffer>("models.advancedCommerceOffer.json");
        Assert.NotNull(model.Period);
        Assert.NotNull(model.PeriodCount);
        Assert.NotNull(model.Price);
        Assert.NotNull(model.Reason);
    }

    [Fact]
    public void DeserializesOneTimeChargeCreateRequest()
    {
        var model = Deserialize<AdvancedCommerceOneTimeChargeCreateRequest>(
            "models.advancedCommerceOneTimeChargeCreateRequest.json");
        Assert.Equal("USD", model.Currency);
        Assert.Equal("taxCode", model.TaxCode);
        Assert.Equal("USA", model.Storefront);
        Assert.Equal("CREATE", model.Operation);
        Assert.Equal("1.0", model.Version);
        Assert.Equal("550e8400-e29b-41d4-a716-446655440000", model.RequestInfo.RequestReferenceId);
        Assert.Equal("sku", model.Item.Sku);
        Assert.Equal("description", model.Item.Description);
        Assert.Equal("display name", model.Item.DisplayName);
        Assert.Equal(10000L, model.Item.Price);
    }

    [Fact]
    public void DeserializesOneTimeChargeItem()
    {
        var model = Deserialize<AdvancedCommerceOneTimeChargeItem>("models.advancedCommerceOneTimeChargeItem.json");
        Assert.Equal("sku", model.Sku);
        Assert.True(model.Price > 0);
    }

    [Fact]
    public void DeserializesRequestInfo()
    {
        var model = Deserialize<AdvancedCommerceRequestInfo>("models.advancedCommerceRequestInfo.json");
        Assert.False(string.IsNullOrEmpty(model.RequestReferenceId));
    }

    [Fact]
    public void DeserializesRequestRefundItem()
    {
        var model = Deserialize<AdvancedCommerceRequestRefundItem>("models.advancedCommerceRequestRefundItem.json");
        Assert.Equal("sku", model.Sku);
        Assert.NotNull(model.RefundReason);
        Assert.NotNull(model.RefundType);
    }

    [Fact]
    public void DeserializesRequestRefundRequest()
    {
        var model =
            Deserialize<AdvancedCommerceRequestRefundRequest>("models.advancedCommerceRequestRefundRequest.json");
        Assert.Equal("USD", model.Currency);
        Assert.True(model.RefundRiskingPreference);
        Assert.Equal("USA", model.Storefront);
        Assert.Equal(2, model.Items.Length);
        Assert.Equal(AdvancedCommerceRefundReason.Legal, model.Items[0].RefundReason);
        Assert.Equal(AdvancedCommerceRefundType.Full, model.Items[0].RefundType);
        Assert.True(model.Items[0].Revoke);
        Assert.Equal(AdvancedCommerceRefundReason.Other, model.Items[1].RefundReason);
        Assert.Equal(AdvancedCommerceRefundType.Prorated, model.Items[1].RefundType);
        Assert.False(model.Items[1].Revoke);
    }

    [Fact]
    public void DeserializesRequestRefundResponse()
    {
        var model = Deserialize<AdvancedCommerceRequestRefundResponse>(
            "models.advancedCommerceRequestRefundResponse.json");
        Assert.Equal("signed_transaction_info_value", model.SignedTransactionInfo);
    }

    [Fact]
    public void DeserializesSubscriptionCancelRequest()
    {
        var model = Deserialize<AdvancedCommerceSubscriptionCancelRequest>(
            "models.advancedCommerceSubscriptionCancelRequest.json");
        Assert.NotNull(model.RequestInfo.RequestReferenceId);
    }

    [Fact]
    public void DeserializesSubscriptionCancelResponse()
    {
        var model = Deserialize<AdvancedCommerceSubscriptionCancelResponse>(
            "models.advancedCommerceSubscriptionCancelResponse.json");
        Assert.Equal("signed_renewal_info", model.SignedRenewalInfo);
        Assert.Equal("signed_transaction_info", model.SignedTransactionInfo);
    }

    [Fact]
    public void DeserializesSubscriptionChangeMetadataRequest()
    {
        var model = Deserialize<AdvancedCommerceSubscriptionChangeMetadataRequest>(
            "models.advancedCommerceSubscriptionChangeMetadataRequest.json");
        Assert.NotNull(model.RequestInfo.RequestReferenceId);
    }

    [Fact]
    public void DeserializesSubscriptionChangeMetadataResponse()
    {
        var model = Deserialize<AdvancedCommerceSubscriptionChangeMetadataResponse>(
            "models.advancedCommerceSubscriptionChangeMetadataResponse.json");
        Assert.NotNull(model.SignedTransactionInfo);
    }

    [Fact]
    public void DeserializesSubscriptionCreateItem()
    {
        var model = Deserialize<AdvancedCommerceSubscriptionCreateItem>(
            "models.advancedCommerceSubscriptionCreateItem.json");
        Assert.Equal("sku", model.Sku);
        Assert.True(model.Price > 0);
    }

    [Fact]
    public void DeserializesSubscriptionCreateRequest()
    {
        var model = Deserialize<AdvancedCommerceSubscriptionCreateRequest>(
            "models.advancedCommerceSubscriptionCreateRequest.json");
        Assert.Equal("USD", model.Currency);
        Assert.Equal("taxCode", model.TaxCode);
        Assert.Equal("USA", model.Storefront);
        Assert.Equal("transactionId", model.PreviousTransactionId);
        Assert.Equal(AdvancedCommercePeriod.P1M, model.Period);
        Assert.Equal(2, model.Items.Length);
        Assert.Equal("description", model.Descriptors.Description);
        Assert.Equal("display name", model.Descriptors.DisplayName);
    }

    [Fact]
    public void DeserializesSubscriptionMigrateRequest()
    {
        var model = Deserialize<AdvancedCommerceSubscriptionMigrateRequest>(
            "models.advancedCommerceSubscriptionMigrateRequest.json");
        Assert.Equal("targetProductId", model.TargetProductId);
        Assert.Equal("taxCode", model.TaxCode);
        Assert.Single(model.Items);
        Assert.Equal("sku", model.Items[0].Sku);
    }

    [Fact]
    public void DeserializesSubscriptionMigrateResponse()
    {
        var model = Deserialize<AdvancedCommerceSubscriptionMigrateResponse>(
            "models.advancedCommerceSubscriptionMigrateResponse.json");
        Assert.NotNull(model.SignedTransactionInfo);
    }

    [Fact]
    public void DeserializesSubscriptionModifyInAppRequest()
    {
        var model = Deserialize<AdvancedCommerceSubscriptionModifyInAppRequest>(
            "models.advancedCommerceSubscriptionModifyInAppRequest.json");
        Assert.Equal("transactionId", model.TransactionId);
        Assert.True(model.RetainBillingCycle);
        Assert.Equal("USD", model.Currency);
        Assert.Equal("taxCode", model.TaxCode);
        Assert.NotNull(model.Descriptors);
        Assert.Equal(AdvancedCommerceEffective.Immediately, model.Descriptors.Effective);
    }

    [Fact]
    public void DeserializesSubscriptionModifyChangeItem()
    {
        var model = Deserialize<AdvancedCommerceSubscriptionModifyChangeItem>(
            "models.advancedCommerceSubscriptionModifyChangeItem.json");
        Assert.Equal("sku", model.Sku);
        Assert.True(model.Price > 0);
    }

    [Fact]
    public void DeserializesSubscriptionPriceChangeRequest()
    {
        var model = Deserialize<AdvancedCommerceSubscriptionPriceChangeRequest>(
            "models.advancedCommerceSubscriptionPriceChangeRequest.json");
        Assert.Equal("USD", model.Currency);
        Assert.Single(model.Items);
        Assert.Equal("sku123", model.Items[0].Sku);
        Assert.Equal(15000L, model.Items[0].Price);
    }

    [Fact]
    public void DeserializesSubscriptionPriceChangeResponse()
    {
        var model = Deserialize<AdvancedCommerceSubscriptionPriceChangeResponse>(
            "models.advancedCommerceSubscriptionPriceChangeResponse.json");
        Assert.NotNull(model.SignedTransactionInfo);
    }

    [Fact]
    public void DeserializesSubscriptionReactivateInAppRequest()
    {
        var model = Deserialize<AdvancedCommerceSubscriptionReactivateInAppRequest>(
            "models.advancedCommerceSubscriptionReactivateInAppRequest.json");
        Assert.Equal("transactionId", model.TransactionId);
        Assert.NotNull(model.Items);
        Assert.Single(model.Items);
        Assert.Equal("sku", model.Items[0].Sku);
    }

    [Fact]
    public void DeserializesSubscriptionRevokeRequest()
    {
        var model = Deserialize<AdvancedCommerceSubscriptionRevokeRequest>(
            "models.advancedCommerceSubscriptionRevokeRequest.json");
        Assert.True(model.RefundRiskingPreference);
        Assert.Equal(AdvancedCommerceRefundReason.Legal, model.RefundReason);
        Assert.Equal(AdvancedCommerceRefundType.Full, model.RefundType);
        Assert.Equal("USA", model.Storefront);
    }

    [Fact]
    public void DeserializesSubscriptionRevokeResponse()
    {
        var model = Deserialize<AdvancedCommerceSubscriptionRevokeResponse>(
            "models.advancedCommerceSubscriptionRevokeResponse.json");
        Assert.NotNull(model.SignedTransactionInfo);
    }

    [Fact]
    public void DeserializesPerformanceTestResponse()
    {
        var model = Deserialize<PerformanceTestResponse>("models.performanceTestResponse.json");
        Assert.Equal("c4b87a1d-2e3f-4a5b-9c6d-7e8f9a0b1c2d", model.RequestId);
        Assert.NotNull(model.Config);
        Assert.Equal(10L, model.Config.MaxConcurrentRequests);
        Assert.Equal(100L, model.Config.TotalRequests);
        Assert.Equal(60000L, model.Config.TotalDuration);
        Assert.Equal(500L, model.Config.ResponseTimeThreshold);
        Assert.Equal(95L, model.Config.SuccessRateThreshold);
    }

    [Fact]
    public void DeserializesPerformanceTestResultResponse()
    {
        var model = Deserialize<PerformanceTestResultResponse>("models.performanceTestResultResponse.json");
        Assert.Equal("https://example.com/retention", model.Target);
        Assert.Equal(PerformanceTestStatus.Pass, model.Result);
        Assert.Equal(98L, model.SuccessRate);
        Assert.Equal(0L, model.NumPending);
        Assert.NotNull(model.ResponseTimes);
        Assert.Equal(120L, model.ResponseTimes.Average);
        Assert.Equal(100L, model.ResponseTimes.P50);
        Assert.Equal(200L, model.ResponseTimes.P90);
        Assert.Equal(250L, model.ResponseTimes.P95);
        Assert.Equal(400L, model.ResponseTimes.P99);
        Assert.NotNull(model.Failures);
        Assert.Equal(1L, model.Failures["TIMED_OUT"]);
        Assert.Equal(1L, model.Failures["NO_RESPONSE"]);
    }

    [Fact]
    public void DeserializesGetDefaultMessageResponse()
    {
        var model = Deserialize<DefaultConfigurationResponse>("models.getDefaultMessageResponse.json");
        Assert.Equal("a1b2c3d4-e5f6-7890-a1b2-c3d4e5f67890", model.MessageIdentifier);
    }

    [Fact]
    public void DeserializesGetRealtimeUrlResponse()
    {
        var model = Deserialize<RealtimeUrlResponse>("models.getRealtimeUrlResponse.json");
        Assert.Equal("https://example.com/realtime", model.RealtimeUrl);
    }

    [Fact]
    public void DeserializesGetImageListResponseWithImageSize()
    {
        var model = Deserialize<GetImageListResponse>("models.getImageListResponse.json");
        Assert.NotNull(model.ImageIdentifiers);
        Assert.Equal(2, model.ImageIdentifiers.Length);
        Assert.Equal(ImageSize.FullSize, model.ImageIdentifiers[0].ImageSize);
    }

    [Fact]
    public void DeserializesSubscriptionMigrateDescriptors()
    {
        var model = Deserialize<AdvancedCommerceSubscriptionMigrateDescriptors>(
            "models.advancedCommerceSubscriptionMigrateDescriptors.json");
        Assert.Equal("description", model.Description);
        Assert.Equal("displayName", model.DisplayName);
    }

    [Fact]
    public void DeserializesSubscriptionMigrateItem()
    {
        var model = Deserialize<AdvancedCommerceSubscriptionMigrateItem>(
            "models.advancedCommerceSubscriptionMigrateItem.json");
        Assert.Equal("sku", model.Sku);
        Assert.Equal("description", model.Description);
        Assert.Equal("displayName", model.DisplayName);
    }

    [Fact]
    public void DeserializesSubscriptionMigrateRenewalItem()
    {
        var model = Deserialize<AdvancedCommerceSubscriptionMigrateRenewalItem>(
            "models.advancedCommerceSubscriptionMigrateRenewalItem.json");
        Assert.Equal("sku", model.Sku);
        Assert.Equal("description", model.Description);
        Assert.Equal("displayName", model.DisplayName);
    }

    [Fact]
    public void DeserializesSubscriptionModifyAddItem()
    {
        var model = Deserialize<AdvancedCommerceSubscriptionModifyAddItem>(
            "models.advancedCommerceSubscriptionModifyAddItem.json");
        Assert.Equal("sku", model.Sku);
        Assert.Equal("description", model.Description);
        Assert.Equal("displayName", model.DisplayName);
        Assert.Equal(12000L, model.Price);
    }

    [Fact]
    public void DeserializesSubscriptionModifyDescriptors()
    {
        var model = Deserialize<AdvancedCommerceSubscriptionModifyDescriptors>(
            "models.advancedCommerceSubscriptionModifyDescriptors.json");
        Assert.Equal("description", model.Description);
        Assert.Equal("displayName", model.DisplayName);
        Assert.Equal(AdvancedCommerceEffective.Immediately, model.Effective);
    }

    [Fact]
    public void DeserializesSubscriptionModifyPeriodChange()
    {
        var model = Deserialize<AdvancedCommerceSubscriptionModifyPeriodChange>(
            "models.advancedCommerceSubscriptionModifyPeriodChange.json");
        Assert.Equal(AdvancedCommercePeriod.P3M, model.Period);
        Assert.Equal(AdvancedCommerceEffective.Immediately, model.Effective);
    }

    [Fact]
    public void DeserializesSubscriptionModifyRemoveItem()
    {
        var model = Deserialize<AdvancedCommerceSubscriptionModifyRemoveItem>(
            "models.advancedCommerceSubscriptionModifyRemoveItem.json");
        Assert.Equal("sku", model.Sku);
    }

    [Fact]
    public void DeserializesSubscriptionPriceChangeItem()
    {
        var model = Deserialize<AdvancedCommerceSubscriptionPriceChangeItem>(
            "models.advancedCommerceSubscriptionPriceChangeItem.json");
        Assert.Equal("sku", model.Sku);
        Assert.Equal(16000L, model.Price);
        Assert.NotNull(model.DependentSkus);
        Assert.Equal("dependentSKU", model.DependentSkus[0]);
    }

    [Fact]
    public void DeserializesSubscriptionReactivateItem()
    {
        var model = Deserialize<AdvancedCommerceSubscriptionReactivateItem>(
            "models.advancedCommerceSubscriptionReactivateItem.json");
        Assert.Equal("sku", model.Sku);
    }

    [Fact]
    public void DeserializesSubscriptionChangeMetadataDescriptors()
    {
        var model = Deserialize<AdvancedCommerceSubscriptionChangeMetadataDescriptors>(
            "models.advancedCommerceSubscriptionChangeMetadataDescriptors.json");
        Assert.Equal("description", model.Description);
        Assert.Equal("displayName", model.DisplayName);
        Assert.Equal(AdvancedCommerceEffective.Immediately, model.Effective);
    }

    [Fact]
    public void DeserializesSubscriptionChangeMetadataItem()
    {
        var model = Deserialize<AdvancedCommerceSubscriptionChangeMetadataItem>(
            "models.advancedCommerceSubscriptionChangeMetadataItem.json");
        Assert.Equal("sku", model.Sku);
        Assert.Equal("currentSku", model.CurrentSku);
        Assert.Equal("description", model.Description);
        Assert.Equal("displayName", model.DisplayName);
        Assert.Equal(AdvancedCommerceEffective.NextBillCycle, model.Effective);
    }

    // The request of Apple's "Create a group subscription" example.
    [Fact]
    public void SerializesSubscriptionCreateRequestV2()
    {
        var request = new AdvancedCommerceSubscriptionCreateRequestV2
        {
            RequestInfo = new AdvancedCommerceRequestInfo { RequestReferenceId = "9a4d7e2b-1c3f-4e8a-b5d6-0f2e7c9a1b34" },
            Currency = "USD",
            TaxCode = "C003-00-1",
            Storefront = "USA",
            Items =
            [
                new AdvancedCommerceSubscriptionCreateItemV2
                {
                    Sku = "GROUP_PRO_1M",
                    DisplayName = "Group Pro",
                    Description = "Shared access for your group",
                    Period = AdvancedCommercePeriod.P1M,
                    SeatPriceTiers =
                    [
                        new AdvancedCommerceSeatPriceTier { MaximumSeatQuantity = 5, Price = 9990 },
                        new AdvancedCommerceSeatPriceTier { MaximumSeatQuantity = 5, Price = 7990 },
                        new AdvancedCommerceSeatPriceTier { Price = 5990 }
                    ],
                    FinalQuantity = 8
                }
            ]
        };

        AssertJson("models.advancedCommerceSubscriptionCreateRequestV2.json", request);
    }

    // The request of Apple's "Add seats to a group subscription" example.
    [Fact]
    public void SerializesSubscriptionModifyInAppRequestV2()
    {
        var request = new AdvancedCommerceSubscriptionModifyInAppRequestV2
        {
            RequestInfo = new AdvancedCommerceRequestInfo { RequestReferenceId = "c7e1f4a2-8b3d-4f6e-a9c1-5d2b8e0f7a36" },
            TransactionId = "12345",
            Currency = "USD",
            Storefront = "USA",
            Effective = AdvancedCommerceEffective.Immediately,
            ChangeItems =
            [
                new AdvancedCommerceSubscriptionModifyChangeItemV2
                {
                    CurrentSku = "GROUP_PRO_1M",
                    DisplayName = "Group Pro",
                    Description = "Shared access for your group",
                    Period = AdvancedCommercePeriod.P1M,
                    SeatPriceTiers =
                    [
                        new AdvancedCommerceSeatPriceTier { MaximumSeatQuantity = 5, Price = 9990 },
                        new AdvancedCommerceSeatPriceTier { MaximumSeatQuantity = 5, Price = 7990 },
                        new AdvancedCommerceSeatPriceTier { Price = 5990 }
                    ],
                    FinalQuantity = 12,
                    TransactionId = "12345",
                    TaxCode = "C003-00-1"
                }
            ]
        };

        AssertJson("models.advancedCommerceSubscriptionModifyInAppRequestV2.json", request);
    }

    [Fact]
    public void SerializesOneTimeChargeCreateRequestV2()
    {
        var request = new AdvancedCommerceOneTimeChargeCreateRequestV2
        {
            RequestInfo = new AdvancedCommerceRequestInfo { RequestReferenceId = "9a4d7e2b-1c3f-4e8a-b5d6-0f2e7c9a1b34" },
            Currency = "USD",
            Items =
            [
                new AdvancedCommerceOneTimeChargeItemV2
                {
                    Sku = "COINS_100",
                    DisplayName = "100 coins",
                    Description = "A pack of coins",
                    Price = 990,
                    TaxCode = "C003-00-1",
                    Partners = [new AdvancedCommercePartner { Id = "partner-1", Name = "Partner" }]
                }
            ]
        };

        AssertJsonText("""
                       {
                         "operation": "CREATE_ONE_TIME_CHARGE",
                         "version": "2",
                         "requestInfo": { "requestReferenceId": "9a4d7e2b-1c3f-4e8a-b5d6-0f2e7c9a1b34" },
                         "currency": "USD",
                         "items": [
                           {
                             "SKU": "COINS_100",
                             "displayName": "100 coins",
                             "description": "A pack of coins",
                             "price": 990,
                             "taxCode": "C003-00-1",
                             "partners": [{ "id": "partner-1", "name": "Partner" }]
                           }
                         ]
                       }
                       """, request);
    }

    [Fact]
    public void SerializesSubscriptionReactivateInAppRequestV2()
    {
        var request = new AdvancedCommerceSubscriptionReactivateInAppRequestV2
        {
            RequestInfo = new AdvancedCommerceRequestInfo { RequestReferenceId = "9a4d7e2b-1c3f-4e8a-b5d6-0f2e7c9a1b34" },
            TransactionId = "12345"
        };

        AssertJsonText("""
                       {
                         "operation": "REACTIVATE_SUBSCRIPTION",
                         "version": "2",
                         "requestInfo": { "requestReferenceId": "9a4d7e2b-1c3f-4e8a-b5d6-0f2e7c9a1b34" },
                         "transactionId": "12345"
                       }
                       """, request);
    }

    [Fact]
    public void SerializesBundle()
    {
        var item = new AdvancedCommerceSubscriptionCreateItemV2
        {
            Sku = "BUNDLE_1M",
            DisplayName = "Bundle",
            Description = "Music and video",
            Price = 9990,
            IsUnbundleable = true,
            Offer = new AdvancedCommerceOfferV2 { Period = AdvancedCommerceOfferPeriod.P1M, PeriodCount = 1, Price = 0 },
            BundleItems =
            [
                new AdvancedCommerceCreateBundleItem
                {
                    Sku = "MUSIC_1M",
                    AppAppleId = 41234,
                    AppleProductId = "com.example.music",
                    DisplayName = "Music",
                    Description = "Music streaming",
                    PreviousTransactionId = "12345",
                    Price = 4990
                }
            ]
        };

        AssertJsonText("""
                       {
                         "SKU": "BUNDLE_1M",
                         "displayName": "Bundle",
                         "description": "Music and video",
                         "price": 9990,
                         "isUnbundleable": true,
                         "offer": { "period": "P1M", "periodCount": 1, "price": 0 },
                         "bundleItems": [
                           {
                             "SKU": "MUSIC_1M",
                             "appAppleId": 41234,
                             "appleProductId": "com.example.music",
                             "displayName": "Music",
                             "description": "Music streaming",
                             "previousTransactionId": "12345",
                             "price": 4990
                           }
                         ]
                       }
                       """, item);
    }

    // Callers who already sign version 1 requests must not start sending a field they never set.
    [Fact]
    public void LeavesUnsetPartnersOutOfVersion1Items()
    {
        var item = new AdvancedCommerceSubscriptionCreateItem
        {
            Sku = "sku",
            DisplayName = "display name",
            Description = "description",
            Price = 9990
        };

        Assert.DoesNotContain("partners", JsonSerializer.Serialize(item));
    }

    [Fact]
    public void DeserializesMultiSeatTransaction()
    {
        var model = Deserialize<JWSTransactionDecodedPayload>("models.multiSeatTransaction.json");

        Assert.Equal(8, model.Quantity);
        Assert.Null(model.AdditionalTransactionReason);
        Assert.NotNull(model.MultiSeatInfo);
        Assert.Equal(InvitationManagement.Apple, model.MultiSeatInfo.InvitationManagement);
        Assert.NotNull(model.MultiSeatInfo.PriceTiers);
        Assert.Equal(2, model.MultiSeatInfo.PriceTiers.Length);
        Assert.Equal(7990L, model.MultiSeatInfo.PriceTiers[1].Price);
        Assert.Equal(3, model.MultiSeatInfo.PriceTiers[1].Quantity);

        var tiers = Assert.Single(model.AdvancedCommerceInfo!.Items!).SeatPriceTiers;
        Assert.NotNull(tiers);
        Assert.Equal(3, tiers.Length);
        Assert.Equal(5, tiers[0].MaximumSeatQuantity);
        Assert.Equal(9990L, tiers[0].Price);
        Assert.Null(tiers[2].MaximumSeatQuantity);
        Assert.Equal(5990L, tiers[2].Price);
    }

    [Fact]
    public void DeserializesAddedSeatsTransaction()
    {
        var model = Deserialize<JWSTransactionDecodedPayload>("models.multiSeatAddedSeatsTransaction.json");

        Assert.Equal(AdditionalTransactionReason.SeatAddition, model.AdditionalTransactionReason);
        Assert.Equal(4, model.Quantity);
    }

    [Fact]
    public void DeserializesMultiSeatRenewalInfo()
    {
        var model = Deserialize<JWSRenewalInfoDecodedPayload>("models.multiSeatRenewalInfo.json");

        Assert.Equal(12, model.RenewalQuantity);
        Assert.NotNull(model.MultiSeatInfo?.RenewalPriceTiers);
        Assert.Equal(3, model.MultiSeatInfo.RenewalPriceTiers.Length);
        Assert.Equal(5990L, model.MultiSeatInfo.RenewalPriceTiers[2].Price);
        Assert.Equal(2, model.MultiSeatInfo.RenewalPriceTiers[2].Quantity);

        var tiers = Assert.Single(model.AdvancedCommerceInfo!.Items!).SeatRenewalPriceTiers;
        Assert.NotNull(tiers);
        Assert.Equal(3, tiers.Length);
    }

    // Apple publishes no example of these fields, so the values are made up.
    [Fact]
    public void DeserializesBundleFields()
    {
        const string bundle = """
                              "bundleOriginalTransactionId": "1", "bundleTransactionId": "2",
                              "bundleProductId": "com.example.bundle", "bundleSubscriptionGroupIdentifier": "3"
                              """;
        const string item = """
                            "bundleItem": { "SKU": "MUSIC_1M", "description": "Music streaming", "displayName": "Music", "price": 4990, "taxCode": "C003-00-1" },
                            "partners": [{ "id": "partner-1", "name": "Partner" }]
                            """;

        var transaction = JsonSerializer.Deserialize<JWSTransactionDecodedPayload>(
            $$"""{ {{bundle}}, "revocationReason": 2, "offerType": 5, "advancedCommerceInfo": { "items": [{ {{item}}, "refunds": [{ "revokedSeatQuantity": 2 }] }] } }""")!;
        var renewal = JsonSerializer.Deserialize<JWSRenewalInfoDecodedPayload>(
            $$"""{ {{bundle}}, "willUnbundle": true, "expirationIntent": 6, "advancedCommerceInfo": { "items": [{ {{item}} }] } }""")!;

        Assert.Equal("1", transaction.BundleOriginalTransactionId);
        Assert.Equal("2", transaction.BundleTransactionId);
        Assert.Equal("com.example.bundle", transaction.BundleProductId);
        Assert.Equal("3", transaction.BundleSubscriptionGroupIdentifier);
        Assert.Equal(RevocationReason.UpgradedToBundle, transaction.RevocationReason);
        Assert.Equal(OfferType.RetentionOffer, transaction.OfferType);
        var transactionItem = Assert.Single(transaction.AdvancedCommerceInfo!.Items!);
        Assert.Equal("MUSIC_1M", transactionItem.BundleItem!.Sku);
        Assert.Equal("Music streaming", transactionItem.BundleItem.Description);
        Assert.Equal("Music", transactionItem.BundleItem.DisplayName);
        Assert.Equal(4990L, transactionItem.BundleItem.Price);
        Assert.Equal("C003-00-1", transactionItem.BundleItem.TaxCode);
        Assert.Equal("partner-1", Assert.Single(transactionItem.Partners!).Id);
        Assert.Equal(2, Assert.Single(transactionItem.Refunds!).RevokedSeatQuantity);

        Assert.Equal("1", renewal.BundleOriginalTransactionId);
        Assert.Equal("2", renewal.BundleTransactionId);
        Assert.Equal("com.example.bundle", renewal.BundleProductId);
        Assert.Equal("3", renewal.BundleSubscriptionGroupIdentifier);
        Assert.True(renewal.WillUnbundle);
        Assert.Equal(ExpirationIntent.CustomerUnbundled, renewal.ExpirationIntent);
        var renewalItem = Assert.Single(renewal.AdvancedCommerceInfo!.Items!);
        Assert.Equal("MUSIC_1M", renewalItem.BundleItem!.Sku);
        Assert.Equal("Partner", Assert.Single(renewalItem.Partners!).Name);
    }

    // Version 2 of the create request sends a display name without a description, and Apple's page for
    // the decoded descriptors requires neither.
    [Fact]
    public void DeserializesDescriptorsWithoutDescription()
    {
        const string descriptors = """{"advancedCommerceInfo":{"descriptors":{"displayName":"Premium"}}}""";

        var transaction = JsonSerializer.Deserialize<JWSTransactionDecodedPayload>(descriptors)!;
        var renewal = JsonSerializer.Deserialize<JWSRenewalInfoDecodedPayload>(descriptors)!;

        Assert.Equal("Premium", transaction.AdvancedCommerceInfo!.Descriptors!.DisplayName);
        Assert.Null(transaction.AdvancedCommerceInfo.Descriptors.Description);
        Assert.Equal("Premium", renewal.AdvancedCommerceInfo!.Descriptors!.DisplayName);
        Assert.Null(renewal.AdvancedCommerceInfo.Descriptors.Description);
    }

    [Fact]
    public void DeserializesStoreType()
    {
        Assert.Equal(StoreType.Consumer, JsonSerializer.Deserialize<AppTransaction>("""{"storeType":"CONSUMER"}""")!.StoreType);
        Assert.Equal(StoreType._Unmapped, JsonSerializer.Deserialize<AppTransaction>("""{"storeType":"SOMETHING_NEW"}""")!.StoreType);
    }

    private static void AssertJson(string resourcePath, object request) =>
        AssertJsonText(TestUtilities.ReadResourceAsString(resourcePath), request);

    private static void AssertJsonText(string expected, object request)
    {
        var actual = JsonSerializer.Serialize(request, request.GetType());

        Assert.True(JsonNode.DeepEquals(JsonNode.Parse(expected), JsonNode.Parse(actual)), $"Expected {expected}, but got {actual}");
    }
}
