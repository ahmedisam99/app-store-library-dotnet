using System.Text.Json.Serialization;

namespace Enjna.AppStoreServerLibrary.Models;

/// <summary>
/// The data your app provides to change a subscription price, in a version 2 request.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/subscriptionpricechangeitem"/>
public sealed class AdvancedCommerceSubscriptionPriceChangeItemV2
{
    /// <summary>
    /// The SKU of the item, which needs to be one that renews. Maximum length: 128 characters.
    /// </summary>
    [JsonPropertyName("SKU")]
    public required string Sku { get; set; }

    /// <summary>
    /// The new price of the item, in milliunits. Provide either this or <see cref="SeatPriceTiers"/>.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("price")]
    public long? Price { get; set; }

    /// <summary>
    /// The new price per seat of a multiseat purchase, in tiers from the most expensive to the least expensive.
    /// They replace all of the existing tiers. Provide either this or <see cref="Price"/>.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("seatPriceTiers")]
    public AdvancedCommerceSeatPriceTier[]? SeatPriceTiers { get; set; }
}
