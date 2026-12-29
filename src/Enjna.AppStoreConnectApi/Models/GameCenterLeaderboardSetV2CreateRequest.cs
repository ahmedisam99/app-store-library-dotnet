using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The request body you use to create a Game Center leaderboard set, together with its first
/// version.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecenterleaderboardsetv2createrequest"/>
public sealed class GameCenterLeaderboardSetV2CreateRequest
{
    /// <summary>
    /// The resource data. This member is required.
    /// </summary>
    [JsonPropertyName("data")]
    public required GameCenterLeaderboardSetV2CreateRequestData Data { get; set; }

    /// <summary>
    /// The version the <c>versions</c> relationship of this request points at. Create the
    /// leaderboard set and its first version in one request by listing the version here.
    /// </summary>
    [JsonPropertyName("included")]
    public GameCenterLeaderboardSetVersionV2InlineCreate[]? Included { get; set; }
}
