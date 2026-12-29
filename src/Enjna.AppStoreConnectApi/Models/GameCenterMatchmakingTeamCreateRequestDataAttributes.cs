using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes of the request body that creates a Game Center matchmaking team.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecentermatchmakingteamcreaterequest/data-data.dictionary/attributes-data.dictionary"/>
public sealed class GameCenterMatchmakingTeamCreateRequestDataAttributes
{
    /// <summary>
    /// The name of the team, unique within its rule set. This attribute is required.
    /// </summary>
    [JsonPropertyName("referenceName")]
    public required string ReferenceName { get; set; }

    /// <summary>
    /// The smallest number of players on the team. This attribute is required.
    /// </summary>
    [JsonPropertyName("minPlayers")]
    public required int MinPlayers { get; set; }

    /// <summary>
    /// The largest number of players on the team. This attribute is required.
    /// </summary>
    [JsonPropertyName("maxPlayers")]
    public required int MaxPlayers { get; set; }
}
