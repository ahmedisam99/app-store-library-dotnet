using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes that describe a Game Center Achievements resource.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecenterachievementv2/attributes-data.dictionary"/>
public sealed class GameCenterAchievementV2Attributes
{
    /// <summary>
    /// The name of the achievement in App Store Connect. Players never see it.
    /// </summary>
    [JsonPropertyName("referenceName")]
    public string? ReferenceName { get; set; }

    /// <summary>
    /// The identifier your game uses for the achievement, such as <c>PSMT_ACH</c>.
    /// </summary>
    [JsonPropertyName("vendorIdentifier")]
    public string? VendorIdentifier { get; set; }

    /// <summary>
    /// The number of points a player gets for earning the achievement.
    /// </summary>
    [JsonPropertyName("points")]
    public int? Points { get; set; }

    /// <summary>
    /// Whether players see the achievement before they earn it.
    /// </summary>
    [JsonPropertyName("showBeforeEarned")]
    public bool? ShowBeforeEarned { get; set; }

    /// <summary>
    /// Whether a player can earn the achievement more than once.
    /// </summary>
    [JsonPropertyName("repeatable")]
    public bool? Repeatable { get; set; }

    /// <summary>
    /// Whether the achievement is archived.
    /// </summary>
    [JsonPropertyName("archived")]
    public bool? Archived { get; set; }

    /// <summary>
    /// The key-value pairs that go with the achievement when it is associated with an activity.
    /// </summary>
    [JsonPropertyName("activityProperties")]
    public Dictionary<string, string>? ActivityProperties { get; set; }
}
