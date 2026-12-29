using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes of the request body that adds a language to app information.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appinfolocalizationcreaterequest/data-data.dictionary/attributes-data.dictionary"/>
public sealed class AppInfoLocalizationCreateRequestDataAttributes
{
    /// <summary>
    /// The locale to write the localization for, such as <c>en-US</c>. This attribute is required.
    /// </summary>
    [JsonPropertyName("locale")]
    public required string Locale { get; set; }

    /// <summary>
    /// The name of the app on the App Store, from 2 to 30 characters. This attribute is required.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name { get; set; }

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
