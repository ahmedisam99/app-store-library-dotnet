using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes of the request body that changes a retention offer.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/retentionofferupdaterequest/data-data.dictionary/attributes-data.dictionary"/>
public sealed class RetentionOfferUpdateRequestDataAttributes : AttributeChangeSet
{
    /// <summary>
    /// The number of months a customer must have paid for the subscription to qualify for the
    /// offer. Apple accepts 1 to 24, 36, 48, and 60.
    /// </summary>
    /// <remarks>
    /// Assigning <c>null</c> sends an explicit <c>null</c>, which asks Apple to clear the stored
    /// value. Leave the property unassigned to keep it.
    /// </remarks>
    [JsonPropertyName("customerEligibilityPaidSubscriptionDurationInMonths")]
    public int? CustomerEligibilityPaidSubscriptionDurationInMonths { get => Get<int?>(); set => Set(value); }

    /// <summary>
    /// The number of months that must pass before a customer who redeemed a retention offer can
    /// redeem another one for the same subscription. Apple accepts 2 to 24.
    /// </summary>
    /// <remarks>
    /// Assigning <c>null</c> sends an explicit <c>null</c>, which asks Apple to clear the stored
    /// value. Leave the property unassigned to keep it.
    /// </remarks>
    [JsonPropertyName("customerEligibilityWaitBetweenOffersInMonths")]
    public int? CustomerEligibilityWaitBetweenOffersInMonths { get => Get<int?>(); set => Set(value); }
}
