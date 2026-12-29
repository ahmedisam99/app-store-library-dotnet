using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data element of the request body that creates a draft of an accessibility declaration.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/accessibilitydeclarationcreaterequest/data-data.dictionary"/>
public sealed class AccessibilityDeclarationCreateRequestData
{
    /// <summary>
    /// The resource type. The value is always <c>accessibilityDeclarations</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "accessibilityDeclarations";

    /// <summary>
    /// The attributes to set. This member is required.
    /// </summary>
    [JsonPropertyName("attributes")]
    public required AccessibilityDeclarationCreateRequestDataAttributes Attributes { get; set; }

    /// <summary>
    /// The relationships to other resources that you set with this request. This member is
    /// required.
    /// </summary>
    [JsonPropertyName("relationships")]
    public required AccessibilityDeclarationCreateRequestDataRelationships Relationships { get; set; }
}
