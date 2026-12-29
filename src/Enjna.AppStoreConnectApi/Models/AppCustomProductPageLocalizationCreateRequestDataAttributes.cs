using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes of the request body that adds a language to a custom product page version.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appcustomproductpagelocalizationcreaterequest/data-data.dictionary/attributes-data.dictionary"/>
public sealed class AppCustomProductPageLocalizationCreateRequestDataAttributes
{
    /// <summary>
    /// The locale to write the localization for, such as <c>en-US</c>. This attribute is required.
    /// </summary>
    [JsonPropertyName("locale")]
    public required string Locale { get; set; }

    /// <summary>
    /// The promotional text of the page, which appears above the description.
    /// </summary>
    [JsonPropertyName("promotionalText")]
    public string? PromotionalText { get; set; }
}
