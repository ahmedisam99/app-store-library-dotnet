using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data element of the request body that creates a Game Center matchmaking team.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecentermatchmakingteamcreaterequest/data-data.dictionary"/>
public sealed class GameCenterMatchmakingTeamCreateRequestData
{
    /// <summary>
    /// The resource type. The value is always <c>gameCenterMatchmakingTeams</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "gameCenterMatchmakingTeams";

    /// <summary>
    /// The attributes that describe the Game Center matchmaking team to create. This member is
    /// required.
    /// </summary>
    [JsonPropertyName("attributes")]
    public required GameCenterMatchmakingTeamCreateRequestDataAttributes Attributes { get; set; }

    /// <summary>
    /// The relationships to other resources that you set with this request. This member is
    /// required.
    /// </summary>
    [JsonPropertyName("relationships")]
    public required GameCenterMatchmakingTeamCreateRequestDataRelationships Relationships { get; set; }
}
