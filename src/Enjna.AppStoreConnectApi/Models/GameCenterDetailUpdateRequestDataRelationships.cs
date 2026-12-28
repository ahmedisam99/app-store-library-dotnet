using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The relationships of the request body that changes a Game Center detail.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecenterdetailupdaterequest/data-data.dictionary/relationships-data.dictionary"/>
public sealed class GameCenterDetailUpdateRequestDataRelationships
{
    /// <summary>
    /// The group of games to share Game Center content with, of type <c>gameCenterGroups</c>.
    /// </summary>
    [JsonPropertyName("gameCenterGroup")]
    public RelationshipDeclaration? GameCenterGroup { get; set; }

    /// <summary>
    /// The leaderboard of the game that Game Center shows by default, of type
    /// <c>gameCenterLeaderboards</c>.
    /// </summary>
    [JsonPropertyName("defaultLeaderboardV2")]
    public RelationshipDeclaration? DefaultLeaderboardV2 { get; set; }

    /// <summary>
    /// The leaderboard of the group that Game Center shows by default, of type
    /// <c>gameCenterLeaderboards</c>.
    /// </summary>
    [JsonPropertyName("defaultGroupLeaderboardV2")]
    public RelationshipDeclaration? DefaultGroupLeaderboardV2 { get; set; }
}
