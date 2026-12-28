using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// A price tier sent in the <c>included</c> array of a request, so that the
/// <c>additionalPriceTiers</c> relationship of a price in the same request body can point at it.
/// Give it an ID of your own, such as <c>${tier-2}</c>, and reference that ID from the
/// relationship.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/subscriptionpricetierinlinecreate"/>
public sealed class SubscriptionPriceTierInlineCreate : ISubscriptionUpdateRequestIncludedResource
{
    /// <summary>
    /// The resource type. The value is always <c>subscriptionPriceTiers</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "subscriptionPriceTiers";

    /// <summary>
    /// The ID that the <c>additionalPriceTiers</c> relationship uses to refer to this tier.
    /// </summary>
    [JsonPropertyName("id")]
    public string? Id { get; set; }

    /// <summary>
    /// The number of seats the tier starts at.
    /// </summary>
    [JsonPropertyName("attributes")]
    public SubscriptionPriceTierInlineCreateAttributes? Attributes { get; set; }

    /// <summary>
    /// The price point that sets the price per seat.
    /// </summary>
    [JsonPropertyName("relationships")]
    public SubscriptionPriceTierInlineCreateRelationships? Relationships { get; set; }
}
