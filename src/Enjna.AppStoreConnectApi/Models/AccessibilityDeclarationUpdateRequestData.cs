using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data element of the request body that changes or publishes a draft of an accessibility
/// declaration.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/accessibilitydeclarationupdaterequest/data-data.dictionary"/>
public sealed class AccessibilityDeclarationUpdateRequestData
{
    /// <summary>
    /// The resource type. The value is always <c>accessibilityDeclarations</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "accessibilityDeclarations";

    /// <summary>
    /// The opaque resource ID of the declaration to change. This member is required.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id { get; set; }

    /// <summary>
    /// The attributes to change. This member is required.
    /// </summary>
    [JsonPropertyName("attributes")]
    public required AccessibilityDeclarationUpdateRequestDataAttributes Attributes { get; set; }
}
