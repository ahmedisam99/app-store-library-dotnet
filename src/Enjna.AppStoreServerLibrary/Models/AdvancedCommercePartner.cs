using System.Text.Json.Serialization;

namespace Enjna.AppStoreServerLibrary.Models;

/// <summary>
/// The identifier and name of a mini app partner associated with a purchase.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/partner"/>
public sealed class AdvancedCommercePartner
{
    /// <summary>
    /// The unique identifier you set for the mini app partner. Apple requires this field in requests.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("id")]
    public string? Id { get; set; }

    /// <summary>
    /// The name of the mini app partner. Apple requires this field in requests.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; set; }
}
