using System.Text.Json.Serialization;
using Enjna.AppStoreConnectApi.Models.Enums;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes that describe a Game Center Leaderboard Localizations resource.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecenterleaderboardlocalizationv2/attributes-data.dictionary"/>
public sealed class GameCenterLeaderboardLocalizationV2Attributes
{
    /// <summary>
    /// The locale the localization is written for, such as <c>en-US</c>.
    /// </summary>
    [JsonPropertyName("locale")]
    public string? Locale { get; set; }

    /// <summary>
    /// The name players see for the leaderboard.
    /// </summary>
    [JsonPropertyName("name")]
    public string? Name { get; set; }

    /// <summary>
    /// The format scores appear in for this locale, in place of the leaderboard's
    /// <c>defaultFormatter</c>.
    /// </summary>
    [JsonPropertyName("formatterOverride")]
    public GameCenterLeaderboardFormatter? FormatterOverride { get; set; }

    /// <summary>
    /// The unit players see after a score, such as <c>points</c>.
    /// </summary>
    [JsonPropertyName("formatterSuffix")]
    public string? FormatterSuffix { get; set; }

    /// <summary>
    /// The unit players see after a score of one, such as <c>point</c>.
    /// </summary>
    [JsonPropertyName("formatterSuffixSingular")]
    public string? FormatterSuffixSingular { get; set; }

    /// <summary>
    /// The description players see for the leaderboard.
    /// </summary>
    [JsonPropertyName("description")]
    public string? Description { get; set; }
}
