using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data element of the request body that reserves a Game Center achievement image.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecenterachievementimagev2createrequest/data-data.dictionary"/>
public sealed class GameCenterAchievementImageV2CreateRequestData
{
    /// <summary>
    /// The resource type. The value is always <c>gameCenterAchievementImages</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "gameCenterAchievementImages";

    /// <summary>
    /// The attributes that describe the Game Center achievement image to reserve. This member is
    /// required.
    /// </summary>
    [JsonPropertyName("attributes")]
    public required GameCenterAchievementImageV2CreateRequestDataAttributes Attributes { get; set; }

    /// <summary>
    /// The relationships to other resources that you set with this request. This member is
    /// required.
    /// </summary>
    [JsonPropertyName("relationships")]
    public required GameCenterAchievementImageV2CreateRequestDataRelationships Relationships { get; set; }
}
