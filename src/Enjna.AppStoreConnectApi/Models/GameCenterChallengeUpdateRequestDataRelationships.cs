using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The relationships of the request body that changes a Game Center challenge.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecenterchallengeupdaterequest/data-data.dictionary/relationships-data.dictionary"/>
public sealed class GameCenterChallengeUpdateRequestDataRelationships
{
    /// <summary>
    /// The leaderboard the challenge is built on, of type <c>gameCenterLeaderboards</c>.
    /// </summary>
    [JsonPropertyName("leaderboardV2")]
    public RelationshipDeclaration? LeaderboardV2 { get; set; }
}
