using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data element of the request body that changes the settings of a capability.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/bundleidcapabilityupdaterequest/data-data.dictionary"/>
public sealed class BundleIdCapabilityUpdateRequestData
{
    /// <summary>
    /// The resource type. The value is always <c>bundleIdCapabilities</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "bundleIdCapabilities";

    /// <summary>
    /// The opaque resource ID of the capability to change. This member is required.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id { get; set; }

    /// <summary>
    /// The attributes to change. This member is required.
    /// </summary>
    [JsonPropertyName("attributes")]
    public required BundleIdCapabilityUpdateRequestDataAttributes Attributes { get; set; }
}
