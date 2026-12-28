using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data element of the request body that submits a player's progress on an achievement.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecenterplayerachievementsubmissioncreaterequest/data-data.dictionary"/>
public sealed class GameCenterPlayerAchievementSubmissionCreateRequestData
{
    /// <summary>
    /// The resource type. The value is always <c>gameCenterPlayerAchievementSubmissions</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "gameCenterPlayerAchievementSubmissions";

    /// <summary>
    /// The attributes that describe the player's progress on an achievement to submit. This member
    /// is required.
    /// </summary>
    [JsonPropertyName("attributes")]
    public required GameCenterPlayerAchievementSubmissionCreateRequestDataAttributes Attributes { get; set; }
}
