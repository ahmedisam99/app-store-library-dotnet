using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The request body you use to create a Game Center leaderboard set localization.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecenterleaderboardsetlocalizationv2createrequest"/>
public sealed class GameCenterLeaderboardSetLocalizationV2CreateRequest
{
    /// <summary>
    /// The resource data. This member is required.
    /// </summary>
    [JsonPropertyName("data")]
    public required GameCenterLeaderboardSetLocalizationV2CreateRequestData Data { get; set; }
}
