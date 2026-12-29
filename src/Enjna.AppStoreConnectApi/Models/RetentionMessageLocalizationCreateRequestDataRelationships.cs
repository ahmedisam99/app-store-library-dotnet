using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The relationships of the request body that adds a retention message's text in one locale.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/retentionmessagelocalizationcreaterequest/data-data.dictionary/relationships-data.dictionary"/>
public sealed class RetentionMessageLocalizationCreateRequestDataRelationships
{
    /// <summary>
    /// The version the text belongs to, of type <c>retentionMessageVersions</c>. You can't add text
    /// to an approved version. This relationship is required.
    /// </summary>
    [JsonPropertyName("retentionMessageVersion")]
    public required RelationshipDeclaration RetentionMessageVersion { get; set; }
}
