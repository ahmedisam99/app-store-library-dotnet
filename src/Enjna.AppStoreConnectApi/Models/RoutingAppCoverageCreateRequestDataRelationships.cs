using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The relationships of the request body that reserves a routing app coverage.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/routingappcoveragecreaterequest/data-data.dictionary/relationships-data.dictionary"/>
public sealed class RoutingAppCoverageCreateRequestDataRelationships
{
    /// <summary>
    /// The App Store version the coverage file is for, of type <c>appStoreVersions</c>. This
    /// relationship is required.
    /// </summary>
    [JsonPropertyName("appStoreVersion")]
    public required RelationshipDeclaration AppStoreVersion { get; set; }
}
