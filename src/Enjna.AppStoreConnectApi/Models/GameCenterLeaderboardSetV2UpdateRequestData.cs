using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data element of the request body that renames a Game Center leaderboard set.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecenterleaderboardsetv2updaterequest/data-data.dictionary"/>
public sealed class GameCenterLeaderboardSetV2UpdateRequestData
{
    /// <summary>
    /// The resource type. The value is always <c>gameCenterLeaderboardSets</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "gameCenterLeaderboardSets";

    /// <summary>
    /// The opaque resource ID of the Game Center leaderboard set to rename. This member is
    /// required.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id { get; set; }

    /// <summary>
    /// The attributes to change.
    /// </summary>
    [JsonPropertyName("attributes")]
    public GameCenterLeaderboardSetV2UpdateRequestDataAttributes? Attributes { get; set; }
}
