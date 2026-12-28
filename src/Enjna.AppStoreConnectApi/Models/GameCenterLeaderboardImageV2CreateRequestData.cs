using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data element of the request body that reserves a Game Center leaderboard image.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecenterleaderboardimagev2createrequest/data-data.dictionary"/>
public sealed class GameCenterLeaderboardImageV2CreateRequestData
{
    /// <summary>
    /// The resource type. The value is always <c>gameCenterLeaderboardImages</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "gameCenterLeaderboardImages";

    /// <summary>
    /// The attributes that describe the Game Center leaderboard image to reserve. This member is
    /// required.
    /// </summary>
    [JsonPropertyName("attributes")]
    public required GameCenterLeaderboardImageV2CreateRequestDataAttributes Attributes { get; set; }

    /// <summary>
    /// The relationships to other resources that you set with this request. This member is
    /// required.
    /// </summary>
    [JsonPropertyName("relationships")]
    public required GameCenterLeaderboardImageV2CreateRequestDataRelationships Relationships { get; set; }
}
