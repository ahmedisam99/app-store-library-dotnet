using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes that describe a Game Center Achievement Localizations resource.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecenterachievementlocalizationv2/attributes-data.dictionary"/>
public sealed class GameCenterAchievementLocalizationV2Attributes
{
    /// <summary>
    /// The locale the localization is written for, such as <c>en-US</c>.
    /// </summary>
    [JsonPropertyName("locale")]
    public string? Locale { get; set; }

    /// <summary>
    /// The name players see for the achievement.
    /// </summary>
    [JsonPropertyName("name")]
    public string? Name { get; set; }

    /// <summary>
    /// The description players see before they earn the achievement.
    /// </summary>
    [JsonPropertyName("beforeEarnedDescription")]
    public string? BeforeEarnedDescription { get; set; }

    /// <summary>
    /// The description players see after they earn the achievement.
    /// </summary>
    [JsonPropertyName("afterEarnedDescription")]
    public string? AfterEarnedDescription { get; set; }
}
