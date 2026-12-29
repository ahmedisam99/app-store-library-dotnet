using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data element of the request body that changes a treatment of an App Store version
/// experiment.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appstoreversionexperimenttreatmentupdaterequest/data-data.dictionary"/>
public sealed class AppStoreVersionExperimentTreatmentUpdateRequestData
{
    /// <summary>
    /// The resource type. The value is always <c>appStoreVersionExperimentTreatments</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "appStoreVersionExperimentTreatments";

    /// <summary>
    /// The opaque resource ID of the treatment to change. This member is required.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id { get; set; }

    /// <summary>
    /// The attributes to change. Leave an attribute unset to keep its current value.
    /// </summary>
    [JsonPropertyName("attributes")]
    public AppStoreVersionExperimentTreatmentUpdateRequestDataAttributes? Attributes { get; set; }
}
