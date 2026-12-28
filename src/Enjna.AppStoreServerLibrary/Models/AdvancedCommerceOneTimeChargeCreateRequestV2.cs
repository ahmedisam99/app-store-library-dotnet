using System.Text.Json.Serialization;

namespace Enjna.AppStoreServerLibrary.Models;

/// <summary>
/// The version 2 request data your app provides when a customer purchases one-time-charge products.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/onetimechargecreaterequest"/>
public sealed class AdvancedCommerceOneTimeChargeCreateRequestV2 : AdvancedCommerceInAppRequest
{
    /// <summary>
    /// Creates a request with the operation and version that Apple requires for this type.
    /// </summary>
    public AdvancedCommerceOneTimeChargeCreateRequestV2()
    {
        Operation = "CREATE_ONE_TIME_CHARGE";
        Version = "2";
    }

    /// <summary>
    /// The currency of the prices.
    /// </summary>
    [JsonPropertyName("currency")]
    public required string Currency { get; set; }

    /// <summary>
    /// The details of the products for purchase.
    /// </summary>
    [JsonPropertyName("items")]
    public required AdvancedCommerceOneTimeChargeItemV2[] Items { get; set; }

    /// <summary>
    /// The storefront for the transaction.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("storefront")]
    public string? Storefront { get; set; }

    /// <summary>
    /// The tax code for the products. Provide it here, or in the <see cref="AdvancedCommerceOneTimeChargeItemV2.TaxCode"/> of each item.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("taxCode")]
    public string? TaxCode { get; set; }
}
