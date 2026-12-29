using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data element of the request body that commits a routing app coverage.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/routingappcoverageupdaterequest/data-data.dictionary"/>
public sealed class RoutingAppCoverageUpdateRequestData
{
    /// <summary>
    /// The resource type. The value is always <c>routingAppCoverages</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "routingAppCoverages";

    /// <summary>
    /// The opaque resource ID of the routing app coverage to commit. This member is required.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id { get; set; }

    /// <summary>
    /// The attributes that commit the upload. This member is required.
    /// </summary>
    [JsonPropertyName("attributes")]
    public required RoutingAppCoverageUpdateRequestDataAttributes Attributes { get; set; }
}
