using System.Text.Json.Serialization;

namespace Enjna.AppStoreServerLibrary.Models;

/// <summary>
/// Information about the seats in the next renewal of a multiseat purchase.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreserverapi/renewalmultiseatinfo"/>
public sealed class RenewalMultiSeatInfo
{
    /// <summary>
    /// The number of seats that renew at each price.
    /// </summary>
    [JsonPropertyName("renewalPriceTiers")]
    public MultiSeatPriceTier[]? RenewalPriceTiers { get; set; }
}
