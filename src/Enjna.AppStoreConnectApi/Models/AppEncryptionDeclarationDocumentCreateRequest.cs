using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The request body you use to reserve an encryption document before you upload the file.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appencryptiondeclarationdocumentcreaterequest"/>
public sealed class AppEncryptionDeclarationDocumentCreateRequest
{
    /// <summary>
    /// The resource data. This member is required.
    /// </summary>
    [JsonPropertyName("data")]
    public required AppEncryptionDeclarationDocumentCreateRequestData Data { get; set; }
}
