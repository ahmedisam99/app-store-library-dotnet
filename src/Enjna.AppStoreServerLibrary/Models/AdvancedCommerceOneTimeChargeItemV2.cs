using System.Text.Json.Serialization;

namespace Enjna.AppStoreServerLibrary.Models;

/// <summary>
/// The details of a one-time charge product, in a version 2 request.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/onetimechargeitem"/>
public sealed class AdvancedCommerceOneTimeChargeItemV2
{
    /// <summary>
    /// The product identifier of an in-app purchase product you manage in your own system. Maximum length: 128 characters.
    /// </summary>
    [JsonPropertyName("SKU")]
    public required string Sku { get; set; }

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
    /// The price, in milliunits of the currency, of the one-time charge product.
    /// </summary>
    [JsonPropertyName("price")]
    public required long Price { get; set; }

    /// <summary>
    /// The tax code for the item. It takes precedence over the <see cref="AdvancedCommerceOneTimeChargeCreateRequestV2.TaxCode"/> of the request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("taxCode")]
    public string? TaxCode { get; set; }

    /// <summary>
    /// The mini app partners to associate with the item.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("partners")]
    public AdvancedCommercePartner[]? Partners { get; set; }
}
