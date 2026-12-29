using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes of the request body that adds a language to a default App Clip experience.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appclipdefaultexperiencelocalizationcreaterequest/data-data.dictionary/attributes-data.dictionary"/>
public sealed class AppClipDefaultExperienceLocalizationCreateRequestDataAttributes
{
    /// <summary>
    /// The locale to write the text for, such as <c>en-US</c>. This attribute is required.
    /// </summary>
    [JsonPropertyName("locale")]
    public required string Locale { get; set; }

    /// <summary>
    /// The text under the title of the App Clip card. Apple asks for no more than 56 characters.
    /// The localization needs one before you submit the version to App Review.
    /// </summary>
    [JsonPropertyName("subtitle")]
    public string? Subtitle { get; set; }
}
