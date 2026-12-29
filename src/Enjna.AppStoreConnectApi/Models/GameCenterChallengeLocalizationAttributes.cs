using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes that describe a Game Center Challenge Localizations resource.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecenterchallengelocalization/attributes-data.dictionary"/>
public sealed class GameCenterChallengeLocalizationAttributes
{
    /// <summary>
    /// The locale the localization is written for, such as <c>en-US</c>.
    /// </summary>
    [JsonPropertyName("locale")]
    public string? Locale { get; set; }

    /// <summary>
    /// The name players see for the challenge.
    /// </summary>
    [JsonPropertyName("name")]
    public string? Name { get; set; }

    /// <summary>
    /// The description players see for the challenge.
    /// </summary>
    [JsonPropertyName("description")]
    public string? Description { get; set; }
}
