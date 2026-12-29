using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The relationships of the request body that reserves an encryption document.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appencryptiondeclarationdocumentcreaterequest/data-data.dictionary/relationships-data.dictionary"/>
public sealed class AppEncryptionDeclarationDocumentCreateRequestDataRelationships
{
    /// <summary>
    /// The declaration the document supports, of type <c>appEncryptionDeclarations</c>. This
    /// relationship is required.
    /// </summary>
    [JsonPropertyName("appEncryptionDeclaration")]
    public required RelationshipDeclaration AppEncryptionDeclaration { get; set; }
}
