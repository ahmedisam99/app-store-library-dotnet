using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The request body you use to commit a routing app coverage once you finish uploading the file.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/routingappcoverageupdaterequest"/>
public sealed class RoutingAppCoverageUpdateRequest
{
    /// <summary>
    /// The resource data. This member is required.
    /// </summary>
    [JsonPropertyName("data")]
    public required RoutingAppCoverageUpdateRequestData Data { get; set; }
}
