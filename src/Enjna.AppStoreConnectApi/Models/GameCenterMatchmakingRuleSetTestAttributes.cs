using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes that describe a Game Center Matchmaking Rule Set Tests resource.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecentermatchmakingrulesettest/attributes-data.dictionary"/>
public sealed class GameCenterMatchmakingRuleSetTestAttributes
{
    /// <summary>
    /// The matches the rule set made, each one a list of the match requests in it.
    /// </summary>
    [JsonPropertyName("matchmakingResults")]
    public GameCenterMatchmakingResult[][]? MatchmakingResults { get; set; }
}
