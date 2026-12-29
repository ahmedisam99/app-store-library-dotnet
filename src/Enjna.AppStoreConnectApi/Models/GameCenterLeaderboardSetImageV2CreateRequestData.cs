using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data element of the request body that reserves a Game Center leaderboard set image.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecenterleaderboardsetimagev2createrequest/data-data.dictionary"/>
public sealed class GameCenterLeaderboardSetImageV2CreateRequestData
{
    /// <summary>
    /// The resource type. The value is always <c>gameCenterLeaderboardSetImages</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "gameCenterLeaderboardSetImages";

    /// <summary>
    /// The attributes that describe the Game Center leaderboard set image to reserve. This member
    /// is required.
    /// </summary>
    [JsonPropertyName("attributes")]
    public required GameCenterLeaderboardSetImageV2CreateRequestDataAttributes Attributes { get; set; }

    /// <summary>
    /// The relationships to other resources that you set with this request. This member is
    /// required.
    /// </summary>
    [JsonPropertyName("relationships")]
    public required GameCenterLeaderboardSetImageV2CreateRequestDataRelationships Relationships { get; set; }
}
