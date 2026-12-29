using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes that describe an App Custom Product Page Localizations resource.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appcustomproductpagelocalization/attributes-data.dictionary"/>
public sealed class AppCustomProductPageLocalizationAttributes
{
    /// <summary>
    /// The locale the localization is written for, such as <c>en-US</c>.
    /// </summary>
    [JsonPropertyName("locale")]
    public string? Locale { get; set; }

    /// <summary>
    /// The promotional text of the page, which appears above the description.
    /// </summary>
    [JsonPropertyName("promotionalText")]
    public string? PromotionalText { get; set; }
}
