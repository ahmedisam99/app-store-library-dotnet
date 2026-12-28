using System.Text.Json.Serialization;

namespace Enjna.AppStoreServerLibrary.Models;

/// <summary>
/// The request body you provide to change the metadata of a subscription.
/// </summary>
/// <remarks>
/// This is version 1 of Apple's data type. For version 2, use <see cref="AdvancedCommerceSubscriptionChangeMetadataRequestV2"/>.
/// </remarks>
/// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/subscriptionchangemetadatarequestv1"/>
public sealed class AdvancedCommerceSubscriptionChangeMetadataRequest : AdvancedCommerceRequest
{
    /// <summary>
    /// Updates to the subscription's descriptors.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("descriptors")]
    public AdvancedCommerceSubscriptionChangeMetadataDescriptors? Descriptors { get; set; }

    /// <summary>
    /// Updates to the subscription's items.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("items")]
    public AdvancedCommerceSubscriptionChangeMetadataItem[]? Items { get; set; }

    /// <summary>
    /// The App Store storefront of the subscription.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("storefront")]
    public string? Storefront { get; set; }

    /// <summary>
    /// The tax code for the subscription.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("taxCode")]
    public string? TaxCode { get; set; }
}
