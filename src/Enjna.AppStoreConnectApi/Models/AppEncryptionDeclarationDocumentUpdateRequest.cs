using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The request body you use to commit an encryption document once you finish uploading the file.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appencryptiondeclarationdocumentupdaterequest"/>
public sealed class AppEncryptionDeclarationDocumentUpdateRequest
{
    /// <summary>
    /// The resource data. This member is required.
    /// </summary>
    [JsonPropertyName("data")]
    public required AppEncryptionDeclarationDocumentUpdateRequestData Data { get; set; }
}
