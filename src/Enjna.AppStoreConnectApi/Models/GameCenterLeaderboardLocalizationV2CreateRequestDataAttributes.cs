using System.Text.Json.Serialization;
using Enjna.AppStoreConnectApi.Models.Enums;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes of the request body that creates a Game Center leaderboard localization.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecenterleaderboardlocalizationv2createrequest/data-data.dictionary/attributes-data.dictionary"/>
public sealed class GameCenterLeaderboardLocalizationV2CreateRequestDataAttributes
{
    /// <summary>
    /// The locale to write the localization for, such as <c>en-US</c>. This attribute is required.
    /// </summary>
    [JsonPropertyName("locale")]
    public required string Locale { get; set; }

    /// <summary>
    /// The name players see for the leaderboard. This attribute is required.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name { get; set; }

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
