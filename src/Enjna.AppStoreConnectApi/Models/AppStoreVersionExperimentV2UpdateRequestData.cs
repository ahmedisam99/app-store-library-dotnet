using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data element of the request body that changes an App Store version experiment.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appstoreversionexperimentv2updaterequest/data-data.dictionary"/>
public sealed class AppStoreVersionExperimentV2UpdateRequestData
{
    /// <summary>
    /// The resource type. The value is always <c>appStoreVersionExperiments</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "appStoreVersionExperiments";

    /// <summary>
    /// The opaque resource ID of the experiment to change. This member is required.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id { get; set; }

    /// <summary>
    /// The attributes to change. Leave an attribute unset to keep its current value.
    /// </summary>
    [JsonPropertyName("attributes")]
    public AppStoreVersionExperimentV2UpdateRequestDataAttributes? Attributes { get; set; }
}
