using System.Text.Json.Serialization;
using Enjna.AppStoreServerLibrary.Models.Enums;

namespace Enjna.AppStoreServerLibrary.Models;

/// <summary>
/// The data that describes a subscription item, in a version 2 request.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/subscriptioncreateitem"/>
public sealed class AdvancedCommerceSubscriptionCreateItemV2
{
    /// <summary>
    /// The product identifier of an in-app purchase product you manage in your own system. Maximum length: 128 characters.
    /// </summary>
    [JsonPropertyName("SKU")]
    public required string Sku { get; set; }

    /// <summary>
    /// The subscriptions in the bundle, from 2 to 15 of them. Only the sandbox environment supports bundles.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("bundleItems")]
    public AdvancedCommerceCreateBundleItem[]? BundleItems { get; set; }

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
    /// The number of seats the customer buys in a multiseat purchase. Provide it together with <see cref="SeatPriceTiers"/>.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("finalQuantity")]
    public int? FinalQuantity { get; set; }

    /// <summary>
    /// Whether the items of the bundle can become standalone subscriptions.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("isUnbundleable")]
    public bool? IsUnbundleable { get; set; }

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
    /// The renewal period of the item. It takes precedence over the <see cref="AdvancedCommerceSubscriptionCreateRequestV2.Period"/> of the request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("period")]
    public AdvancedCommercePeriod? Period { get; set; }

    /// <summary>
    /// The transaction identifier of the customer's previous subscription to the item.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("previousTransactionId")]
    public string? PreviousTransactionId { get; set; }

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
    /// The tax code for the item. It takes precedence over the <see cref="AdvancedCommerceSubscriptionCreateRequestV2.TaxCode"/> of the request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("taxCode")]
    public string? TaxCode { get; set; }
}
