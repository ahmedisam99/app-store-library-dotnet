using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes that describe a Game Center Matchmaking Teams resource.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecentermatchmakingteam/attributes-data.dictionary"/>
public sealed class GameCenterMatchmakingTeamAttributes
{
    /// <summary>
    /// The name of the team, unique within its rule set.
    /// </summary>
    [JsonPropertyName("referenceName")]
    public string? ReferenceName { get; set; }

    /// <summary>
    /// The smallest number of players on the team.
    /// </summary>
    [JsonPropertyName("minPlayers")]
    public int? MinPlayers { get; set; }

    /// <summary>
    /// The largest number of players on the team.
    /// </summary>
    [JsonPropertyName("maxPlayers")]
    public int? MaxPlayers { get; set; }
}
