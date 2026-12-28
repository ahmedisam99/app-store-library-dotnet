using System.Text.Json.Serialization;
using Enjna.AppStoreConnectApi.Models.Enums;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes that describe a Retention Offers resource.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/retentionoffer/attributes-data.dictionary"/>
public sealed class RetentionOfferAttributes
{
    /// <summary>
    /// The name of the offer in App Store Connect.
    /// </summary>
    [JsonPropertyName("referenceName")]
    public string? ReferenceName { get; set; }

    /// <summary>
    /// The identifier your app and StoreKit use to refer to this offer.
    /// </summary>
    [JsonPropertyName("offerId")]
    public string? OfferId { get; set; }

    /// <summary>
    /// The length of one period of the offer.
    /// </summary>
    [JsonPropertyName("duration")]
    public SubscriptionOfferDuration? Duration { get; set; }

    /// <summary>
    /// How the offer bills the customer: as a free trial, up front, or period by period.
    /// </summary>
    [JsonPropertyName("offerMode")]
    public SubscriptionOfferMode? OfferMode { get; set; }

    /// <summary>
    /// The number of periods the offer lasts.
    /// </summary>
    [JsonPropertyName("periodCount")]
    public int? PeriodCount { get; set; }

    /// <summary>
    /// The number of months a customer must have paid for the subscription to qualify for the
    /// offer. Apple accepts 1 to 24, 36, 48, and 60.
    /// </summary>
    [JsonPropertyName("customerEligibilityPaidSubscriptionDurationInMonths")]
    public int? CustomerEligibilityPaidSubscriptionDurationInMonths { get; set; }

    /// <summary>
    /// The number of months that must pass before a customer who redeemed a retention offer can
    /// redeem another one for the same subscription. Apple accepts 2 to 24.
    /// </summary>
    [JsonPropertyName("customerEligibilityWaitBetweenOffersInMonths")]
    public int? CustomerEligibilityWaitBetweenOffersInMonths { get; set; }

    /// <summary>
    /// The billing plan the customer moves to after the offer ends.
    /// </summary>
    [JsonPropertyName("targetSubscriptionPlanType")]
    public SubscriptionPlanType? TargetSubscriptionPlanType { get; set; }
}
