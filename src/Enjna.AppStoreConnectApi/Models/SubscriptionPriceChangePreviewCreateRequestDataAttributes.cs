using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes of the request body that previews a price change.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/subscriptionpricechangepreviewcreaterequest/data-data.dictionary/attributes-data.dictionary"/>
public sealed class SubscriptionPriceChangePreviewCreateRequestDataAttributes
{
    /// <summary>
    /// The price changes to preview, one for each territory.
    /// </summary>
    [JsonPropertyName("proposedChanges")]
    public SubscriptionPriceChangePreviewCreateRequestDataAttributesProposedChanges[]? ProposedChanges { get; set; }
}
