using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The team a player was assigned to.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecentermatchmakingteamassignment"/>
public sealed class GameCenterMatchmakingTeamAssignment
{
    /// <summary>
    /// The ID of the player.
    /// </summary>
    [JsonPropertyName("playerId")]
    public string? PlayerId { get; set; }

    /// <summary>
    /// The name of the team.
    /// </summary>
    [JsonPropertyName("team")]
    public string? Team { get; set; }
}
