using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes of the request body that changes what testers read about an app in one language.
/// </summary>
/// <remarks>
/// Once an attribute has a value, Apple lets you change it but not remove it, so assigning
/// <c>null</c> to it can't clear it.
/// </remarks>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/betaapplocalizationupdaterequest/data-data.dictionary/attributes-data.dictionary"/>
public sealed class BetaAppLocalizationUpdateRequestDataAttributes : AttributeChangeSet
{
    /// <summary>
    /// What the app does, and what this beta is about.
    /// </summary>
    [JsonPropertyName("description")]
    public string? Description { get => Get<string?>(); set => Set(value); }

    /// <summary>
    /// The email address testers can send feedback to. The invitation emails have it as their
    /// reply-to address.
    /// </summary>
    [JsonPropertyName("feedbackEmail")]
    public string? FeedbackEmail { get => Get<string?>(); set => Set(value); }

    /// <summary>
    /// The URL of a page about the app, which testers see in TestFlight.
    /// </summary>
    [JsonPropertyName("marketingUrl")]
    public string? MarketingUrl { get => Get<string?>(); set => Set(value); }

    /// <summary>
    /// The URL of your privacy policy. Apple recommends one for every app that collects data about
    /// people or their devices, and the law can require it.
    /// </summary>
    [JsonPropertyName("privacyPolicyUrl")]
    public string? PrivacyPolicyUrl { get => Get<string?>(); set => Set(value); }

    /// <summary>
    /// Your privacy policy itself, for testers on Apple TV.
    /// </summary>
    [JsonPropertyName("tvOsPrivacyPolicy")]
    public string? TvOsPrivacyPolicy { get => Get<string?>(); set => Set(value); }
}
