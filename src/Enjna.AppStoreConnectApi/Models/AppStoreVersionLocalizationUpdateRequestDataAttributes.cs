using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes of the request body that changes an App Store version localization.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appstoreversionlocalizationupdaterequest/data-data.dictionary/attributes-data.dictionary"/>
public sealed class AppStoreVersionLocalizationUpdateRequestDataAttributes : AttributeChangeSet
{
    /// <summary>
    /// The description of the app on the App Store, in plain text of up to 4,000 characters.
    /// </summary>
    [JsonPropertyName("description")]
    public string? Description { get => Get<string?>(); set => Set(value); }

    /// <summary>
    /// The keywords people can find the app with, separated by commas and up to 100 bytes long.
    /// </summary>
    [JsonPropertyName("keywords")]
    public string? Keywords { get => Get<string?>(); set => Set(value); }

    /// <summary>
    /// The web page that tells people more about the app. Give the whole URL.
    /// </summary>
    /// <remarks>
    /// Assigning <c>null</c> sends an explicit <c>null</c>, which asks Apple to clear the stored
    /// value. Leave the property unassigned to keep it.
    /// </remarks>
    [JsonPropertyName("marketingUrl")]
    public string? MarketingUrl { get => Get<string?>(); set => Set(value); }

    /// <summary>
    /// The text above the description on the App Store, up to 170 characters. You can change it at
    /// any time, without a new version.
    /// </summary>
    /// <remarks>
    /// Assigning <c>null</c> sends an explicit <c>null</c>, which asks Apple to clear the stored
    /// value. Leave the property unassigned to keep it.
    /// </remarks>
    [JsonPropertyName("promotionalText")]
    public string? PromotionalText { get => Get<string?>(); set => Set(value); }

    /// <summary>
    /// The web page where people get support for the app. Give the whole URL.
    /// </summary>
    [JsonPropertyName("supportUrl")]
    public string? SupportUrl { get => Get<string?>(); set => Set(value); }

    /// <summary>
    /// What changed in this version, up to 4,000 characters. The first version of an app can't have
    /// it, and every later one needs it.
    /// </summary>
    [JsonPropertyName("whatsNew")]
    public string? WhatsNew { get => Get<string?>(); set => Set(value); }
}
