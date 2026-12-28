using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The relationships of the request body that creates a Game Center leaderboard localization.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecenterleaderboardlocalizationv2createrequest/data-data.dictionary/relationships-data.dictionary"/>
public sealed class GameCenterLeaderboardLocalizationV2CreateRequestDataRelationships
{
    /// <summary>
    /// The version the localization belongs to, of type <c>gameCenterLeaderboardVersions</c>. This
    /// relationship is required.
    /// </summary>
    [JsonPropertyName("version")]
    public required RelationshipDeclaration Version { get; set; }
}
