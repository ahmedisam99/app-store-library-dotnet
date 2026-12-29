using System.Text.Json.Serialization;
using Enjna.AppStoreConnectApi.Models.Enums;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes of a localization that you create together with an advanced App Clip experience.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appclipadvancedexperiencelocalizationinlinecreate/attributes-data.dictionary"/>
public sealed class AppClipAdvancedExperienceLocalizationInlineCreateAttributes
{
    /// <summary>
    /// The language to write the text for. This attribute is required.
    /// </summary>
    [JsonPropertyName("language")]
    public required AppClipAdvancedExperienceLanguage Language { get; set; }

    /// <summary>
    /// The title of the App Clip card. Apple asks for no more than 30 characters. This attribute is
    /// required.
    /// </summary>
    [JsonPropertyName("title")]
    public required string Title { get; set; }

    /// <summary>
    /// The text under the title. Apple asks for no more than 56 characters. This attribute is
    /// required.
    /// </summary>
    [JsonPropertyName("subtitle")]
    public required string Subtitle { get; set; }
}
