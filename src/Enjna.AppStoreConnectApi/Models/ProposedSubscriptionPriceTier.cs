using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// A price tier that you propose for a territory, or that Apple calculated for one.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/proposedsubscriptionpricetier"/>
public sealed class ProposedSubscriptionPriceTier
{
    /// <summary>
    /// The lowest number of seats the tier applies to. This member is required.
    /// </summary>
    [JsonPropertyName("minQuantity")]
    public required int MinQuantity { get; set; }

    /// <summary>
    /// The resource ID of the price point that sets the price per seat. This member is required.
    /// </summary>
    [JsonPropertyName("subscriptionPricePointId")]
    public required string SubscriptionPricePointId { get; set; }
}
