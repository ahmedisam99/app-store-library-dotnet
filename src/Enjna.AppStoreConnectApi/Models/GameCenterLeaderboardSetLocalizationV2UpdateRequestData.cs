using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data element of the request body that changes a Game Center leaderboard set localization.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecenterleaderboardsetlocalizationv2updaterequest/data-data.dictionary"/>
public sealed class GameCenterLeaderboardSetLocalizationV2UpdateRequestData
{
    /// <summary>
    /// The resource type. The value is always <c>gameCenterLeaderboardSetLocalizations</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "gameCenterLeaderboardSetLocalizations";

    /// <summary>
    /// The opaque resource ID of the Game Center leaderboard set localization to change. This
    /// member is required.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id { get; set; }

    /// <summary>
    /// The attributes to change.
    /// </summary>
    [JsonPropertyName("attributes")]
    public GameCenterLeaderboardSetLocalizationV2UpdateRequestDataAttributes? Attributes { get; set; }
}
