using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The relationships of the request body that creates a Game Center leaderboard set version.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecenterleaderboardsetversionv2createrequest/data-data.dictionary/relationships-data.dictionary"/>
public sealed class GameCenterLeaderboardSetVersionV2CreateRequestDataRelationships
{
    /// <summary>
    /// The leaderboard set the version belongs to, of type <c>gameCenterLeaderboardSets</c>. This
    /// relationship is required.
    /// </summary>
    [JsonPropertyName("leaderboardSet")]
    public required RelationshipDeclaration LeaderboardSet { get; set; }
}
