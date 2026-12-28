using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The relationships of the request body that creates a Game Center leaderboard set localization.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecenterleaderboardsetlocalizationv2createrequest/data-data.dictionary/relationships-data.dictionary"/>
public sealed class GameCenterLeaderboardSetLocalizationV2CreateRequestDataRelationships
{
    /// <summary>
    /// The version the localization belongs to, of type <c>gameCenterLeaderboardSetVersions</c>.
    /// This relationship is required.
    /// </summary>
    [JsonPropertyName("version")]
    public required RelationshipDeclaration Version { get; set; }
}
