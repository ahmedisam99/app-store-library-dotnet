using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The request body you use to change a draft of an accessibility declaration, or to publish it.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/accessibilitydeclarationupdaterequest"/>
public sealed class AccessibilityDeclarationUpdateRequest
{
    /// <summary>
    /// The resource data. This member is required.
    /// </summary>
    [JsonPropertyName("data")]
    public required AccessibilityDeclarationUpdateRequestData Data { get; set; }
}
