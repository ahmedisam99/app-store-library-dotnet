using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes of the request body that changes a custom product page localization.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appcustomproductpagelocalizationupdaterequest/data-data.dictionary/attributes-data.dictionary"/>
public sealed class AppCustomProductPageLocalizationUpdateRequestDataAttributes : AttributeChangeSet
{
    /// <summary>
    /// The promotional text of the page, which appears above the description.
    /// </summary>
    /// <remarks>
    /// Assigning <c>null</c> sends an explicit <c>null</c>, which asks Apple to clear the stored
    /// value. Leave the property unassigned to keep it.
    /// </remarks>
    [JsonPropertyName("promotionalText")]
    public string? PromotionalText { get => Get<string?>(); set => Set(value); }
}
