using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data element of the request body that adds a treatment to an App Store version experiment.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appstoreversionexperimenttreatmentcreaterequest/data-data.dictionary"/>
public sealed class AppStoreVersionExperimentTreatmentCreateRequestData
{
    /// <summary>
    /// The resource type. The value is always <c>appStoreVersionExperimentTreatments</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "appStoreVersionExperimentTreatments";

    /// <summary>
    /// The attributes that describe the treatment to create. This member is required.
    /// </summary>
    [JsonPropertyName("attributes")]
    public required AppStoreVersionExperimentTreatmentCreateRequestDataAttributes Attributes { get; set; }

    /// <summary>
    /// The relationships to other resources that you set with this request. This member is
    /// required.
    /// </summary>
    [JsonPropertyName("relationships")]
    public required AppStoreVersionExperimentTreatmentCreateRequestDataRelationships Relationships { get; set; }
}
