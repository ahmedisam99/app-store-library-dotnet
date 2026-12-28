using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The relationships of the request body that creates a Game Center challenge localization.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecenterchallengelocalizationcreaterequest/data-data.dictionary/relationships-data.dictionary"/>
public sealed class GameCenterChallengeLocalizationCreateRequestDataRelationships
{
    /// <summary>
    /// The version the localization belongs to, of type <c>gameCenterChallengeVersions</c>. This
    /// relationship is required.
    /// </summary>
    [JsonPropertyName("version")]
    public required RelationshipDeclaration Version { get; set; }
}
