using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The request body you use to rename a Game Center leaderboard set.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecenterleaderboardsetv2updaterequest"/>
public sealed class GameCenterLeaderboardSetV2UpdateRequest
{
    /// <summary>
    /// The resource data. This member is required.
    /// </summary>
    [JsonPropertyName("data")]
    public required GameCenterLeaderboardSetV2UpdateRequestData Data { get; set; }
}
