using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data element of the request body that changes a Game Center leaderboard.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecenterleaderboardv2updaterequest/data-data.dictionary"/>
public sealed class GameCenterLeaderboardV2UpdateRequestData
{
    /// <summary>
    /// The resource type. The value is always <c>gameCenterLeaderboards</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "gameCenterLeaderboards";

    /// <summary>
    /// The opaque resource ID of the Game Center leaderboard to change. This member is required.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id { get; set; }

    /// <summary>
    /// The attributes to change. Leave an attribute unset to keep its current value.
    /// </summary>
    [JsonPropertyName("attributes")]
    public GameCenterLeaderboardV2UpdateRequestDataAttributes? Attributes { get; set; }
}
