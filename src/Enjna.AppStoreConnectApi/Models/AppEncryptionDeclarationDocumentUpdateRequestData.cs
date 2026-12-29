using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data element of the request body that commits an encryption document.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appencryptiondeclarationdocumentupdaterequest/data-data.dictionary"/>
public sealed class AppEncryptionDeclarationDocumentUpdateRequestData
{
    /// <summary>
    /// The resource type. The value is always <c>appEncryptionDeclarationDocuments</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "appEncryptionDeclarationDocuments";

    /// <summary>
    /// The opaque resource ID of the document to commit. This member is required.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id { get; set; }

    /// <summary>
    /// The attributes that commit the upload. This member is required.
    /// </summary>
    [JsonPropertyName("attributes")]
    public required AppEncryptionDeclarationDocumentUpdateRequestDataAttributes Attributes { get; set; }
}
