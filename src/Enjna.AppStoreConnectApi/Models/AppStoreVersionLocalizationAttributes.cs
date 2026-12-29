using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes that describe an App Store Version Localizations resource.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appstoreversionlocalization/attributes-data.dictionary"/>
public sealed class AppStoreVersionLocalizationAttributes
{
    /// <summary>
    /// The locale the localization is written for, such as <c>en-US</c>.
    /// </summary>
    [JsonPropertyName("locale")]
    public string? Locale { get; set; }

    /// <summary>
    /// The description of the app on the App Store, in plain text of up to 4,000 characters.
    /// </summary>
    [JsonPropertyName("description")]
    public string? Description { get; set; }

    /// <summary>
    /// The keywords people can find the app with, separated by commas and up to 100 bytes long.
    /// </summary>
    [JsonPropertyName("keywords")]
    public string? Keywords { get; set; }

    /// <summary>
    /// The web page that tells people more about the app. Give the whole URL.
    /// </summary>
    [JsonPropertyName("marketingUrl")]
    public string? MarketingUrl { get; set; }

    /// <summary>
    /// The text above the description on the App Store, up to 170 characters. You can change it at
    /// any time, without a new version.
    /// </summary>
    [JsonPropertyName("promotionalText")]
    public string? PromotionalText { get; set; }

    /// <summary>
    /// The web page where people get support for the app. Give the whole URL.
    /// </summary>
    [JsonPropertyName("supportUrl")]
    public string? SupportUrl { get; set; }

    /// <summary>
    /// What changed in this version, up to 4,000 characters. The first version of an app can't have
    /// it, and every later one needs it.
    /// </summary>
    [JsonPropertyName("whatsNew")]
    public string? WhatsNew { get; set; }
}
