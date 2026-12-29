using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data element of the request body that creates an App Store version experiment.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appstoreversionexperimentv2createrequest/data-data.dictionary"/>
public sealed class AppStoreVersionExperimentV2CreateRequestData
{
    /// <summary>
    /// The resource type. The value is always <c>appStoreVersionExperiments</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "appStoreVersionExperiments";

    /// <summary>
    /// The attributes that describe the experiment to create. This member is required.
    /// </summary>
    [JsonPropertyName("attributes")]
    public required AppStoreVersionExperimentV2CreateRequestDataAttributes Attributes { get; set; }

    /// <summary>
    /// The relationships to other resources that you set with this request. This member is
    /// required.
    /// </summary>
    [JsonPropertyName("relationships")]
    public required AppStoreVersionExperimentV2CreateRequestDataRelationships Relationships { get; set; }
}
