using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes of a localization that you create together with a custom product page.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appcustomproductpagelocalizationinlinecreate/attributes-data.dictionary"/>
public sealed class AppCustomProductPageLocalizationInlineCreateAttributes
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
