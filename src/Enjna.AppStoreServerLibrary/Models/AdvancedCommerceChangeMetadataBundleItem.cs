using System.Text.Json.Serialization;

namespace Enjna.AppStoreServerLibrary.Models;

/// <summary>
/// The metadata to change for an item of a bundle.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/changemetadatabundleitem"/>
public sealed class AdvancedCommerceChangeMetadataBundleItem
{
    /// <summary>
    /// The current SKU of the item. Maximum length: 128 characters.
    /// </summary>
    [JsonPropertyName("currentSKU")]
    public required string CurrentSku { get; set; }

    /// <summary>
    /// The new SKU of the item. Maximum length: 128 characters.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SKU")]
    public string? Sku { get; set; }

    /// <summary>
    /// The new description of the item. Maximum length: 45 characters.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; set; }

    /// <summary>
    /// The new display name of the item. Maximum length: 30 characters.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("displayName")]
    public string? DisplayName { get; set; }
}
