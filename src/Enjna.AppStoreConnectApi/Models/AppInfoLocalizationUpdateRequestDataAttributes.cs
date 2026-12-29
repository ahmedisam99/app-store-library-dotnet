using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes of the request body that changes app information in one language.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appinfolocalizationupdaterequest/data-data.dictionary/attributes-data.dictionary"/>
public sealed class AppInfoLocalizationUpdateRequestDataAttributes : AttributeChangeSet
{
    /// <summary>
    /// The name of the app on the App Store, from 2 to 30 characters.
    /// </summary>
    [JsonPropertyName("name")]
    public string? Name { get => Get<string?>(); set => Set(value); }

    /// <summary>
    /// The text below the name on the App Store, up to 30 characters.
    /// </summary>
    /// <remarks>
    /// Assigning <c>null</c> sends an explicit <c>null</c>, which asks Apple to clear the stored
    /// value. Leave the property unassigned to keep it.
    /// </remarks>
    [JsonPropertyName("subtitle")]
    public string? Subtitle { get => Get<string?>(); set => Set(value); }

    /// <summary>
    /// The web page with your privacy policy. iOS and macOS apps need one. Give the whole URL.
    /// </summary>
    [JsonPropertyName("privacyPolicyUrl")]
    public string? PrivacyPolicyUrl { get => Get<string?>(); set => Set(value); }

    /// <summary>
    /// The web page where people learn about their privacy choices in the app, and how to manage
    /// them. Give the whole URL.
    /// </summary>
    /// <remarks>
    /// Assigning <c>null</c> sends an explicit <c>null</c>, which asks Apple to clear the stored
    /// value. Leave the property unassigned to keep it.
    /// </remarks>
    [JsonPropertyName("privacyChoicesUrl")]
    public string? PrivacyChoicesUrl { get => Get<string?>(); set => Set(value); }

    /// <summary>
    /// The text of your privacy policy. Only tvOS apps use it, and they need one.
    /// </summary>
    /// <remarks>
    /// Assigning <c>null</c> sends an explicit <c>null</c>, which asks Apple to clear the stored
    /// value. Leave the property unassigned to keep it.
    /// </remarks>
    [JsonPropertyName("privacyPolicyText")]
    public string? PrivacyPolicyText { get => Get<string?>(); set => Set(value); }
}
