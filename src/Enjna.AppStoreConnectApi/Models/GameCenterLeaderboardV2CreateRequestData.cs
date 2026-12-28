using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data element of the request body that creates a Game Center leaderboard.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecenterleaderboardv2createrequest/data-data.dictionary"/>
public sealed class GameCenterLeaderboardV2CreateRequestData
{
    /// <summary>
    /// The resource type. The value is always <c>gameCenterLeaderboards</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "gameCenterLeaderboards";

    /// <summary>
    /// The attributes that describe the Game Center leaderboard to create. This member is required.
    /// </summary>
    [JsonPropertyName("attributes")]
    public required GameCenterLeaderboardV2CreateRequestDataAttributes Attributes { get; set; }

    /// <summary>
    /// The relationships to other resources that you set with this request. This member is
    /// required.
    /// </summary>
    [JsonPropertyName("relationships")]
    public required GameCenterLeaderboardV2CreateRequestDataRelationships Relationships { get; set; }
}
