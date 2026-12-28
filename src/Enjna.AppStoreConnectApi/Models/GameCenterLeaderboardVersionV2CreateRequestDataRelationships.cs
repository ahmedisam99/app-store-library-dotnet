using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The relationships of the request body that creates a Game Center leaderboard version.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecenterleaderboardversionv2createrequest/data-data.dictionary/relationships-data.dictionary"/>
public sealed class GameCenterLeaderboardVersionV2CreateRequestDataRelationships
{
    /// <summary>
    /// The leaderboard the version belongs to, of type <c>gameCenterLeaderboards</c>. This
    /// relationship is required.
    /// </summary>
    [JsonPropertyName("leaderboard")]
    public required RelationshipDeclaration Leaderboard { get; set; }
}
