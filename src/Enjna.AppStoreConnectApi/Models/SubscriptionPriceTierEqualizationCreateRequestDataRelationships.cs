using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The relationships of the request body that equalizes price tiers.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/subscriptionpricetierequalizationcreaterequest/data-data.dictionary/relationships-data.dictionary"/>
public sealed class SubscriptionPriceTierEqualizationCreateRequestDataRelationships
{
    /// <summary>
    /// The subscription, of type <c>subscriptions</c>. This relationship is required.
    /// </summary>
    [JsonPropertyName("subscription")]
    public required RelationshipDeclaration Subscription { get; set; }

    /// <summary>
    /// The price point of the first tier, of type <c>subscriptionPricePoints</c>. Its territory is
    /// the one Apple converts from. This relationship is required.
    /// </summary>
    [JsonPropertyName("basePricePoint")]
    public required RelationshipDeclaration BasePricePoint { get; set; }
}
