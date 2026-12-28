using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data element of the request body that creates a Game Center leaderboard set.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecenterleaderboardsetv2createrequest/data-data.dictionary"/>
public sealed class GameCenterLeaderboardSetV2CreateRequestData
{
    /// <summary>
    /// The resource type. The value is always <c>gameCenterLeaderboardSets</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "gameCenterLeaderboardSets";

    /// <summary>
    /// The attributes that describe the Game Center leaderboard set to create. This member is
    /// required.
    /// </summary>
    [JsonPropertyName("attributes")]
    public required GameCenterLeaderboardSetV2CreateRequestDataAttributes Attributes { get; set; }

    /// <summary>
    /// The relationships to other resources that you set with this request. This member is
    /// required.
    /// </summary>
    [JsonPropertyName("relationships")]
    public required GameCenterLeaderboardSetV2CreateRequestDataRelationships Relationships { get; set; }
}
