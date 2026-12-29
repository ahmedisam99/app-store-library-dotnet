using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes that describe an App Info Localizations resource.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appinfolocalization/attributes-data.dictionary"/>
public sealed class AppInfoLocalizationAttributes
{
    /// <summary>
    /// The locale of the localization, such as <c>en-US</c>.
    /// </summary>
    [JsonPropertyName("locale")]
    public string? Locale { get; set; }

    /// <summary>
    /// The name of the app on the App Store, from 2 to 30 characters.
    /// </summary>
    [JsonPropertyName("name")]
    public string? Name { get; set; }

    /// <summary>
    /// The text below the name on the App Store, up to 30 characters.
    /// </summary>
    [JsonPropertyName("subtitle")]
    public string? Subtitle { get; set; }

    /// <summary>
    /// The web page with your privacy policy. iOS and macOS apps need one. Give the whole URL.
    /// </summary>
    [JsonPropertyName("privacyPolicyUrl")]
    public string? PrivacyPolicyUrl { get; set; }

    /// <summary>
    /// The web page where people learn about their privacy choices in the app, and how to manage
    /// them. Give the whole URL.
    /// </summary>
    [JsonPropertyName("privacyChoicesUrl")]
    public string? PrivacyChoicesUrl { get; set; }

    /// <summary>
    /// The text of your privacy policy. Only tvOS apps use it, and they need one.
    /// </summary>
    [JsonPropertyName("privacyPolicyText")]
    public string? PrivacyPolicyText { get; set; }
}
