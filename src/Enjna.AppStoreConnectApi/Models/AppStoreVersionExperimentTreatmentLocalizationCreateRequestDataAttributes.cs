using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes of the request body that adds a language to a treatment.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appstoreversionexperimenttreatmentlocalizationcreaterequest/data-data.dictionary/attributes-data.dictionary"/>
public sealed class AppStoreVersionExperimentTreatmentLocalizationCreateRequestDataAttributes
{
    /// <summary>
    /// The locale to test, such as <c>en-US</c>. The app needs it too. This attribute is required.
    /// </summary>
    [JsonPropertyName("locale")]
    public required string Locale { get; set; }
}
