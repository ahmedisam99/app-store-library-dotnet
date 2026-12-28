using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data element of the request body that creates a Game Center leaderboard localization.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecenterleaderboardlocalizationv2createrequest/data-data.dictionary"/>
public sealed class GameCenterLeaderboardLocalizationV2CreateRequestData
{
    /// <summary>
    /// The resource type. The value is always <c>gameCenterLeaderboardLocalizations</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "gameCenterLeaderboardLocalizations";

    /// <summary>
    /// The attributes that describe the Game Center leaderboard localization to create. This member
    /// is required.
    /// </summary>
    [JsonPropertyName("attributes")]
    public required GameCenterLeaderboardLocalizationV2CreateRequestDataAttributes Attributes { get; set; }

    /// <summary>
    /// The relationships to other resources that you set with this request. This member is
    /// required.
    /// </summary>
    [JsonPropertyName("relationships")]
    public required GameCenterLeaderboardLocalizationV2CreateRequestDataRelationships Relationships { get; set; }
}
