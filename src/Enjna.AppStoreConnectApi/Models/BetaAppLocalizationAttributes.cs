using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes that describe a Beta App Localizations resource.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/betaapplocalization/attributes-data.dictionary"/>
public sealed class BetaAppLocalizationAttributes
{
    /// <summary>
    /// The language of the text, such as <c>en-US</c>.
    /// </summary>
    [JsonPropertyName("locale")]
    public string? Locale { get; set; }

    /// <summary>
    /// What the app does, and what this beta is about.
    /// </summary>
    [JsonPropertyName("description")]
    public string? Description { get; set; }

    /// <summary>
    /// The email address testers can send feedback to. The invitation emails have it as their
    /// reply-to address.
    /// </summary>
    [JsonPropertyName("feedbackEmail")]
    public string? FeedbackEmail { get; set; }

    /// <summary>
    /// The URL of a page about the app, which testers see in TestFlight.
    /// </summary>
    [JsonPropertyName("marketingUrl")]
    public string? MarketingUrl { get; set; }

    /// <summary>
    /// The URL of your privacy policy. Apple recommends one for every app that collects data about
    /// people or their devices, and the law can require it.
    /// </summary>
    [JsonPropertyName("privacyPolicyUrl")]
    public string? PrivacyPolicyUrl { get; set; }

    /// <summary>
    /// Your privacy policy itself, for testers on Apple TV.
    /// </summary>
    [JsonPropertyName("tvOsPrivacyPolicy")]
    public string? TvOsPrivacyPolicy { get; set; }
}
