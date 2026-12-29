using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The relationships of the request body that turns on a capability of a bundle ID.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/bundleidcapabilitycreaterequest/data-data.dictionary/relationships-data.dictionary"/>
public sealed class BundleIdCapabilityCreateRequestDataRelationships
{
    /// <summary>
    /// The bundle ID to turn it on for, of type <c>bundleIds</c>. This relationship is required.
    /// </summary>
    [JsonPropertyName("bundleId")]
    public required RelationshipDeclaration BundleId { get; set; }
}
