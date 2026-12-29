using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The relationships of the request body that creates a version of a retention message.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/retentionmessageversioncreaterequest/data-data.dictionary/relationships-data.dictionary"/>
public sealed class RetentionMessageVersionCreateRequestDataRelationships
{
    /// <summary>
    /// The message the version belongs to, of type <c>retentionMessages</c>. This relationship is
    /// required.
    /// </summary>
    [JsonPropertyName("retentionMessage")]
    public required RelationshipDeclaration RetentionMessage { get; set; }

    /// <summary>
    /// The image to show with the message, of type <c>appAssetLibraryPlacements</c>. Leave it out
    /// for a text-only message.
    /// </summary>
    [JsonPropertyName("placement")]
    public RelationshipDeclaration? Placement { get; set; }
}
