using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The relationships of the request body that creates a Game Center activity localization.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecenteractivitylocalizationcreaterequest/data-data.dictionary/relationships-data.dictionary"/>
public sealed class GameCenterActivityLocalizationCreateRequestDataRelationships
{
    /// <summary>
    /// The version the localization belongs to, of type <c>gameCenterActivityVersions</c>. This
    /// relationship is required.
    /// </summary>
    [JsonPropertyName("version")]
    public required RelationshipDeclaration Version { get; set; }
}
