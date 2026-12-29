using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes that describe a Game Center Leaderboard Set Localizations resource.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecenterleaderboardsetlocalizationv2/attributes-data.dictionary"/>
public sealed class GameCenterLeaderboardSetLocalizationV2Attributes
{
    /// <summary>
    /// The locale the localization is written for, such as <c>en-US</c>.
    /// </summary>
    [JsonPropertyName("locale")]
    public string? Locale { get; set; }

    /// <summary>
    /// The name players see for the leaderboard set.
    /// </summary>
    [JsonPropertyName("name")]
    public string? Name { get; set; }
}
