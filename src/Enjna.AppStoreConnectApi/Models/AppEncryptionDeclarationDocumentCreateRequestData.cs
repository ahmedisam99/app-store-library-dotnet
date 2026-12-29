using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data element of the request body that reserves an encryption document.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appencryptiondeclarationdocumentcreaterequest/data-data.dictionary"/>
public sealed class AppEncryptionDeclarationDocumentCreateRequestData
{
    /// <summary>
    /// The resource type. The value is always <c>appEncryptionDeclarationDocuments</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "appEncryptionDeclarationDocuments";

    /// <summary>
    /// The attributes that describe the document to reserve. This member is required.
    /// </summary>
    [JsonPropertyName("attributes")]
    public required AppEncryptionDeclarationDocumentCreateRequestDataAttributes Attributes { get; set; }

    /// <summary>
    /// The relationships to other resources that you set with this request. This member is
    /// required.
    /// </summary>
    [JsonPropertyName("relationships")]
    public required AppEncryptionDeclarationDocumentCreateRequestDataRelationships Relationships { get; set; }
}
