using System.Text.Json.Serialization;

namespace Enjna.AppStoreServerLibrary.Models;

/// <summary>
/// The display name and description of a subscription product.
/// </summary>
/// <remarks>
/// Requests need both fields. A decoded transaction or renewal can have either one alone.
/// </remarks>
/// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/descriptors"/>
public class AdvancedCommerceDescriptors
{
    /// <summary>
    /// A string you provide that describes a SKU. Maximum length: 45 characters.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; set; }

    /// <summary>
    /// A string with a product name that you can localize and is suitable for display to customers. Maximum length: 30 characters.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("displayName")]
    public string? DisplayName { get; set; }
}
