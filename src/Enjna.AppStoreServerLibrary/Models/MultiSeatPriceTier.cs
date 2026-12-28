using System.Text.Json.Serialization;

namespace Enjna.AppStoreServerLibrary.Models;

/// <summary>
/// A price per seat, and the number of seats at that price, in a multiseat purchase.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreserverapi/multiseatpricetier"/>
public sealed class MultiSeatPriceTier
{
    /// <summary>
    /// The price per seat for this tier, in milliunits of the currency.
    /// Don't use it for revenue reconciliation or recognition.
    /// </summary>
    [JsonPropertyName("price")]
    public long? Price { get; set; }

    /// <summary>
    /// The number of seats at this tier's price.
    /// </summary>
    [JsonPropertyName("quantity")]
    public int? Quantity { get; set; }
}
