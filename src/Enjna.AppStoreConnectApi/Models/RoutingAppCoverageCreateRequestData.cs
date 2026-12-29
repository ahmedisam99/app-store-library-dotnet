using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data element of the request body that reserves a routing app coverage.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/routingappcoveragecreaterequest/data-data.dictionary"/>
public sealed class RoutingAppCoverageCreateRequestData
{
    /// <summary>
    /// The resource type. The value is always <c>routingAppCoverages</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "routingAppCoverages";

    /// <summary>
    /// The attributes that describe the routing app coverage to reserve. This member is required.
    /// </summary>
    [JsonPropertyName("attributes")]
    public required RoutingAppCoverageCreateRequestDataAttributes Attributes { get; set; }

    /// <summary>
    /// The relationships to other resources that you set with this request. This member is
    /// required.
    /// </summary>
    [JsonPropertyName("relationships")]
    public required RoutingAppCoverageCreateRequestDataRelationships Relationships { get; set; }
}
