using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes of the request body that creates a Game Center achievement.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecenterachievementv2createrequest/data-data.dictionary/attributes-data.dictionary"/>
public sealed class GameCenterAchievementV2CreateRequestDataAttributes
{
    /// <summary>
    /// The name of the achievement in App Store Connect. Players never see it. This attribute is
    /// required.
    /// </summary>
    [JsonPropertyName("referenceName")]
    public required string ReferenceName { get; set; }

    /// <summary>
    /// The identifier your game uses for the achievement, such as <c>PSMT_ACH</c>. This attribute
    /// is required.
    /// </summary>
    [JsonPropertyName("vendorIdentifier")]
    public required string VendorIdentifier { get; set; }

    /// <summary>
    /// The number of points a player gets for earning the achievement. This attribute is required.
    /// </summary>
    [JsonPropertyName("points")]
    public required int Points { get; set; }

    /// <summary>
    /// Whether players see the achievement before they earn it. This attribute is required.
    /// </summary>
    [JsonPropertyName("showBeforeEarned")]
    public required bool ShowBeforeEarned { get; set; }

    /// <summary>
    /// Whether a player can earn the achievement more than once. This attribute is required.
    /// </summary>
    [JsonPropertyName("repeatable")]
    public required bool Repeatable { get; set; }

    /// <summary>
    /// The key-value pairs that go with the achievement when it is associated with an activity.
    /// </summary>
    [JsonPropertyName("activityProperties")]
    public Dictionary<string, string>? ActivityProperties { get; set; }
}
