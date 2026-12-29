using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes that describe an App Store Version Experiment Treatment Localizations resource.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appstoreversionexperimenttreatmentlocalization/attributes-data.dictionary"/>
public sealed class AppStoreVersionExperimentTreatmentLocalizationAttributes
{
    /// <summary>
    /// The locale the localization is for, such as <c>en-US</c>.
    /// </summary>
    [JsonPropertyName("locale")]
    public string? Locale { get; set; }
}
