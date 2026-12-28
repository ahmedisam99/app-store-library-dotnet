using System.Text.Json.Serialization;
using Enjna.AppStoreServerLibrary.Models.Enums;

namespace Enjna.AppStoreServerLibrary.Models;

/// <summary>
/// The data your app provides to change an item of an auto-renewable subscription, in a version 2 request.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/subscriptionmodifychangeitem"/>
public sealed class AdvancedCommerceSubscriptionModifyChangeItemV2
{
    /// <summary>
    /// The current SKU of the item. Maximum length: 128 characters.
    /// </summary>
    [JsonPropertyName("currentSKU")]
    public required string CurrentSku { get; set; }

    /// <summary>
    /// A new SKU for the item, which needs to differ from <see cref="CurrentSku"/>. Leave it out to keep the current SKU,
    /// for example when you add seats. Maximum length: 128 characters.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SKU")]
    public string? Sku { get; set; }

    /// <summary>
    /// The subscriptions in the bundle after the change. Adding one needs to go into effect immediately,
    /// and removing one needs to go into effect at the next billing cycle. Only the sandbox environment supports bundles.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("bundleItems")]
    public AdvancedCommerceModifyBundleItem[]? BundleItems { get; set; }

    /// <summary>
    /// A description of the product that customers don't see. Maximum length: 45 characters.
    /// </summary>
    [JsonPropertyName("description")]
    public required string Description { get; set; }

    /// <summary>
    /// The product name that customers see. Maximum length: 30 characters.
    /// </summary>
    [JsonPropertyName("displayName")]
    public required string DisplayName { get; set; }

    /// <summary>
    /// The total number of seats after the change, not the number of seats to add. It can't be lower than the current number.
    /// Provide it together with <see cref="SeatPriceTiers"/>.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("finalQuantity")]
    public int? FinalQuantity { get; set; }

    /// <summary>
    /// A discount offer for the subscription item.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("offer")]
    public AdvancedCommerceOfferV2? Offer { get; set; }

    /// <summary>
    /// The mini app partners to associate with the item.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("partners")]
    public AdvancedCommercePartner[]? Partners { get; set; }

    /// <summary>
    /// The renewal period of the item.
    /// </summary>
    [JsonPropertyName("period")]
    public required AdvancedCommercePeriod Period { get; set; }

    /// <summary>
    /// The price of the item, in milliunits. Provide either this or <see cref="SeatPriceTiers"/>.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("price")]
    public long? Price { get; set; }

    /// <summary>
    /// The price per seat of a multiseat purchase, in tiers from the most expensive to the least expensive.
    /// Provide either this or <see cref="Price"/>.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("seatPriceTiers")]
    public AdvancedCommerceSeatPriceTier[]? SeatPriceTiers { get; set; }

    /// <summary>
    /// The tax code for the item.
    /// </summary>
    [JsonPropertyName("taxCode")]
    public required string TaxCode { get; set; }

    /// <summary>
    /// The transaction identifier of the subscription to change. If you provide it, it needs to match the
    /// <see cref="AdvancedCommerceSubscriptionModifyInAppRequestV2.TransactionId"/> of the request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("transactionId")]
    public string? TransactionId { get; set; }
}
