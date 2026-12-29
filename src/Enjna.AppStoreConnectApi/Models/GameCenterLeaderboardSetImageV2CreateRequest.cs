using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The request body you use to reserve a Game Center leaderboard set image before you upload the
/// file.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecenterleaderboardsetimagev2createrequest"/>
public sealed class GameCenterLeaderboardSetImageV2CreateRequest
{
    /// <summary>
    /// The resource data. This member is required.
    /// </summary>
    [JsonPropertyName("data")]
    public required GameCenterLeaderboardSetImageV2CreateRequestData Data { get; set; }
}
