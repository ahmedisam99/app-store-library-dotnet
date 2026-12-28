using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// A sample match request that a rule set put in a match.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecentermatchmakingrulesettest/attributes-data.dictionary/matchmakingresults-data.dictionary"/>
public sealed class GameCenterMatchmakingResult
{
    /// <summary>
    /// The name you gave the match request.
    /// </summary>
    [JsonPropertyName("requestName")]
    public string? RequestName { get; set; }

    /// <summary>
    /// The team of each player, when the rule set has teams.
    /// </summary>
    [JsonPropertyName("teamAssignments")]
    public GameCenterMatchmakingTeamAssignment[]? TeamAssignments { get; set; }
}
