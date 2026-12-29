using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The request body you use to declare the encryption in an app.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appencryptiondeclarationcreaterequest"/>
public sealed class AppEncryptionDeclarationCreateRequest
{
    /// <summary>
    /// The resource data. This member is required.
    /// </summary>
    [JsonPropertyName("data")]
    public required AppEncryptionDeclarationCreateRequestData Data { get; set; }
}
