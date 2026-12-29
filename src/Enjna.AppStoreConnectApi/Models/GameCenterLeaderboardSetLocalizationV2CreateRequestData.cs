using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data element of the request body that creates a Game Center leaderboard set localization.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecenterleaderboardsetlocalizationv2createrequest/data-data.dictionary"/>
public sealed class GameCenterLeaderboardSetLocalizationV2CreateRequestData
{
    /// <summary>
    /// The resource type. The value is always <c>gameCenterLeaderboardSetLocalizations</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "gameCenterLeaderboardSetLocalizations";

    /// <summary>
    /// The attributes that describe the Game Center leaderboard set localization to create. This
    /// member is required.
    /// </summary>
    [JsonPropertyName("attributes")]
    public required GameCenterLeaderboardSetLocalizationV2CreateRequestDataAttributes Attributes { get; set; }

    /// <summary>
    /// The relationships to other resources that you set with this request. This member is
    /// required.
    /// </summary>
    [JsonPropertyName("relationships")]
    public required GameCenterLeaderboardSetLocalizationV2CreateRequestDataRelationships Relationships { get; set; }
}
