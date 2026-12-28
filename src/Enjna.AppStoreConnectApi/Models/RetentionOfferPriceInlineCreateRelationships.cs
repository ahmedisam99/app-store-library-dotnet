using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The relationships of a retention offer price sent in the <c>included</c> array of a request.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/setting-up-retention-messaging"/>
public sealed class RetentionOfferPriceInlineCreateRelationships
{
    /// <summary>
    /// The related Subscription Price Points resource that sets the amount. A price point belongs
    /// to one territory, so you don't set the territory yourself.
    /// </summary>
    [JsonPropertyName("subscriptionPricePoint")]
    public RelationshipDeclaration? SubscriptionPricePoint { get; set; }
}
