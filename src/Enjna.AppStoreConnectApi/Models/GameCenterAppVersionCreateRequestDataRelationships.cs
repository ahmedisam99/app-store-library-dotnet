using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The relationships of the request body that creates a Game Center app version.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecenterappversioncreaterequest/data-data.dictionary/relationships-data.dictionary"/>
public sealed class GameCenterAppVersionCreateRequestDataRelationships
{
    /// <summary>
    /// The version of the game to add to Game Center, of type <c>appStoreVersions</c>. This
    /// relationship is required.
    /// </summary>
    [JsonPropertyName("appStoreVersion")]
    public required RelationshipDeclaration AppStoreVersion { get; set; }
}
