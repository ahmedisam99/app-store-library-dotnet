using System.Text.Json.Serialization;
using Enjna.AppStoreConnectApi.Models.Enums;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes that describe an Advanced App Clip Experience Localizations resource.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appclipadvancedexperiencelocalization/attributes-data.dictionary"/>
public sealed class AppClipAdvancedExperienceLocalizationAttributes
{
    /// <summary>
    /// The language of the text.
    /// </summary>
    [JsonPropertyName("language")]
    public AppClipAdvancedExperienceLanguage? Language { get; set; }

    /// <summary>
    /// The title of the App Clip card.
    /// </summary>
    [JsonPropertyName("title")]
    public string? Title { get; set; }

    /// <summary>
    /// The text under the title.
    /// </summary>
    [JsonPropertyName("subtitle")]
    public string? Subtitle { get; set; }
}
