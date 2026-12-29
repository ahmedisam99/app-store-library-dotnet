using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes that describe a Default App Clip Experience Localizations resource.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appclipdefaultexperiencelocalization/attributes-data.dictionary"/>
public sealed class AppClipDefaultExperienceLocalizationAttributes
{
    /// <summary>
    /// The locale of the text, such as <c>en-US</c>.
    /// </summary>
    [JsonPropertyName("locale")]
    public string? Locale { get; set; }

    /// <summary>
    /// The text under the title of the App Clip card.
    /// </summary>
    [JsonPropertyName("subtitle")]
    public string? Subtitle { get; set; }
}
