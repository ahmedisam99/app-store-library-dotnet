using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The request body you use to create a draft of an accessibility declaration.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/accessibilitydeclarationcreaterequest"/>
public sealed class AccessibilityDeclarationCreateRequest
{
    /// <summary>
    /// The resource data. This member is required.
    /// </summary>
    [JsonPropertyName("data")]
    public required AccessibilityDeclarationCreateRequestData Data { get; set; }
}
