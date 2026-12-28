using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The relationships of the request body that reserves a Game Center challenge image.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecenterchallengeimagecreaterequest/data-data.dictionary/relationships-data.dictionary"/>
public sealed class GameCenterChallengeImageCreateRequestDataRelationships
{
    /// <summary>
    /// The localization to show the image in, of type <c>gameCenterChallengeLocalizations</c>. Set
    /// this or <see cref="Version"/>.
    /// </summary>
    [JsonPropertyName("localization")]
    public RelationshipDeclaration? Localization { get; set; }

    /// <summary>
    /// The version to make the image the default of, of type <c>gameCenterChallengeVersions</c>.
    /// Set this or <see cref="Localization"/>.
    /// </summary>
    [JsonPropertyName("version")]
    public RelationshipDeclaration? Version { get; set; }
}
