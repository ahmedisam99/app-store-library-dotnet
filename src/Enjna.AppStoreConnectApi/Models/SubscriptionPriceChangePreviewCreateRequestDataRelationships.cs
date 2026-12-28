using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The relationships of the request body that previews a price change.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/subscriptionpricechangepreviewcreaterequest/data-data.dictionary/relationships-data.dictionary"/>
public sealed class SubscriptionPriceChangePreviewCreateRequestDataRelationships
{
    /// <summary>
    /// The subscription, of type <c>subscriptions</c>. This relationship is required.
    /// </summary>
    [JsonPropertyName("subscription")]
    public required RelationshipDeclaration Subscription { get; set; }
}
