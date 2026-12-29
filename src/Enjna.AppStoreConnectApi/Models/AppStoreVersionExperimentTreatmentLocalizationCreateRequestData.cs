using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data element of the request body that adds a language to a treatment.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appstoreversionexperimenttreatmentlocalizationcreaterequest/data-data.dictionary"/>
public sealed class AppStoreVersionExperimentTreatmentLocalizationCreateRequestData
{
    /// <summary>
    /// The resource type. The value is always
    /// <c>appStoreVersionExperimentTreatmentLocalizations</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "appStoreVersionExperimentTreatmentLocalizations";

    /// <summary>
    /// The attributes that describe the localization to create. This member is required.
    /// </summary>
    [JsonPropertyName("attributes")]
    public required AppStoreVersionExperimentTreatmentLocalizationCreateRequestDataAttributes Attributes { get; set; }

    /// <summary>
    /// The relationships to other resources that you set with this request. This member is
    /// required.
    /// </summary>
    [JsonPropertyName("relationships")]
    public required AppStoreVersionExperimentTreatmentLocalizationCreateRequestDataRelationships Relationships { get; set; }
}
