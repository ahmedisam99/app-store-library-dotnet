using System.Text.Json.Serialization;
using Enjna.AppStoreConnectApi.Models.Enums;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes of the request body that creates a retention offer.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/retentionoffercreaterequest/data-data.dictionary/attributes-data.dictionary"/>
public sealed class RetentionOfferCreateRequestDataAttributes
{
    /// <summary>
    /// The name of the offer in App Store Connect. This attribute is required.
    /// </summary>
    [JsonPropertyName("referenceName")]
    public required string ReferenceName { get; set; }

    /// <summary>
    /// The identifier your app and StoreKit use to refer to this offer. It can contain only
    /// alphanumeric characters, underscores, and periods. This attribute is required.
    /// </summary>
    [JsonPropertyName("offerId")]
    public required string OfferId { get; set; }

    /// <summary>
    /// The length of one period of the offer. This attribute is required.
    /// </summary>
    [JsonPropertyName("duration")]
    public required SubscriptionOfferDuration Duration { get; set; }

    /// <summary>
    /// How the offer bills the customer: as a free trial, up front, or period by period. This
    /// attribute is required.
    /// </summary>
    [JsonPropertyName("offerMode")]
    public required SubscriptionOfferMode OfferMode { get; set; }

    /// <summary>
    /// The number of periods the offer lasts. This attribute is required.
    /// </summary>
    [JsonPropertyName("periodCount")]
    public required int PeriodCount { get; set; }

    /// <summary>
    /// The number of months a customer must have paid for the subscription to qualify for the
    /// offer. Apple accepts 1 to 24, 36, 48, and 60. This attribute is required.
    /// </summary>
    [JsonPropertyName("customerEligibilityPaidSubscriptionDurationInMonths")]
    public required int CustomerEligibilityPaidSubscriptionDurationInMonths { get; set; }

    /// <summary>
    /// The number of months that must pass before a customer who redeemed a retention offer can
    /// redeem another one for the same subscription. Apple accepts 2 to 24.
    /// </summary>
    [JsonPropertyName("customerEligibilityWaitBetweenOffersInMonths")]
    public int? CustomerEligibilityWaitBetweenOffersInMonths { get; set; }

    /// <summary>
    /// The billing plan the customer moves to after the offer ends. A subscription can have up to
    /// 10 active retention offers for each plan.
    /// </summary>
    [JsonPropertyName("targetSubscriptionPlanType")]
    public SubscriptionPlanType? TargetSubscriptionPlanType { get; set; }
}
