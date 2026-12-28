using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes of the request body that equalizes price tiers.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/subscriptionpricetierequalizationcreaterequest/data-data.dictionary/attributes-data.dictionary"/>
public sealed class SubscriptionPriceTierEqualizationCreateRequestDataAttributes
{
    /// <summary>
    /// The tiers after the first one, in ascending order of their number of seats.
    /// </summary>
    [JsonPropertyName("additionalPriceTiers")]
    public ProposedSubscriptionPriceTier[]? AdditionalPriceTiers { get; set; }
}
