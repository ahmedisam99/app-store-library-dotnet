using System.Text.Json.Serialization;

namespace Enjna.AppStoreServerLibrary.Models;

/// <summary>
/// A price per seat, for some of the seats in a multiseat purchase.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/seatpricetier"/>
public sealed class AdvancedCommerceSeatPriceTier
{
    /// <summary>
    /// The number of seats in the tier. Leave it out for the last tier, which has no upper limit.
    /// It counts the seats in this tier only, not the position of the tier's last seat.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("maximumSeatQuantity")]
    public int? MaximumSeatQuantity { get; set; }

    /// <summary>
    /// The price per seat for the tier, in milliunits of the currency. Apple requires this field in requests.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("price")]
    public long? Price { get; set; }
}
