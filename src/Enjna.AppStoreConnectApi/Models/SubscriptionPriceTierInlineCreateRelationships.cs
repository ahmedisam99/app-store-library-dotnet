using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The relationships of a price tier sent in the <c>included</c> array of a request.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/subscriptionpricetierinlinecreate/relationships-data.dictionary"/>
public sealed class SubscriptionPriceTierInlineCreateRelationships
{
    /// <summary>
    /// The related Subscription Price Points resource that sets the price per seat. It needs to be
    /// lower than the price of the tier before it.
    /// </summary>
    [JsonPropertyName("subscriptionPricePoint")]
    public RelationshipDeclaration? SubscriptionPricePoint { get; set; }
}
