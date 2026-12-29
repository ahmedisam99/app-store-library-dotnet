using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The relationships of the request body that adds an alternative distribution key.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/alternativedistributionkeycreaterequest/data-data.dictionary/relationships-data.dictionary"/>
public sealed class AlternativeDistributionKeyCreateRequestDataRelationships
{
    /// <summary>
    /// The app the key is for, of type <c>apps</c>: your marketplace app, or an app that you
    /// distribute from your website. This relationship is required here, since a key without an app
    /// is for all of them. If you want that, leave out the relationships.
    /// </summary>
    [JsonPropertyName("app")]
    public required RelationshipDeclaration App { get; set; }
}
