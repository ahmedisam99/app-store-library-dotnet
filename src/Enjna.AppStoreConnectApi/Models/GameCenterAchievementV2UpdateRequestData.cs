using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data element of the request body that changes a Game Center achievement.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecenterachievementv2updaterequest/data-data.dictionary"/>
public sealed class GameCenterAchievementV2UpdateRequestData
{
    /// <summary>
    /// The resource type. The value is always <c>gameCenterAchievements</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "gameCenterAchievements";

    /// <summary>
    /// The opaque resource ID of the Game Center achievement to change. This member is required.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id { get; set; }

    /// <summary>
    /// The attributes to change. Leave an attribute unset to keep its current value.
    /// </summary>
    [JsonPropertyName("attributes")]
    public GameCenterAchievementV2UpdateRequestDataAttributes? Attributes { get; set; }
}
