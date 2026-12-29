using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data element of the request body that sets where an app is available.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appavailabilityv2createrequest/data-data.dictionary"/>
public sealed class AppAvailabilityV2CreateRequestData
{
    /// <summary>
    /// The resource type. The value is always <c>appAvailabilities</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "appAvailabilities";

    /// <summary>
    /// The attributes that describe the availability to create. This member is required.
    /// </summary>
    [JsonPropertyName("attributes")]
    public required AppAvailabilityV2CreateRequestDataAttributes Attributes { get; set; }

    /// <summary>
    /// The relationships to other resources that you set with this request. This member is
    /// required.
    /// </summary>
    [JsonPropertyName("relationships")]
    public required AppAvailabilityV2CreateRequestDataRelationships Relationships { get; set; }
}
