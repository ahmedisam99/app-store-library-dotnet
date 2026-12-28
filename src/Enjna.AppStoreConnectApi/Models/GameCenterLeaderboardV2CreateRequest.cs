using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The request body you use to create a Game Center leaderboard, together with its first version.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecenterleaderboardv2createrequest"/>
public sealed class GameCenterLeaderboardV2CreateRequest
{
    /// <summary>
    /// The resource data. This member is required.
    /// </summary>
    [JsonPropertyName("data")]
    public required GameCenterLeaderboardV2CreateRequestData Data { get; set; }

    /// <summary>
    /// The version the <c>versions</c> relationship of this request points at. Create the
    /// leaderboard and its first version in one request by listing the version here.
    /// </summary>
    [JsonPropertyName("included")]
    public GameCenterLeaderboardVersionV2InlineCreate[]? Included { get; set; }
}
