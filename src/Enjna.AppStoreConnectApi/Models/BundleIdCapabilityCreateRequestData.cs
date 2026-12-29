using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data element of the request body that turns on a capability of a bundle ID.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/bundleidcapabilitycreaterequest/data-data.dictionary"/>
public sealed class BundleIdCapabilityCreateRequestData
{
    /// <summary>
    /// The resource type. The value is always <c>bundleIdCapabilities</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "bundleIdCapabilities";

    /// <summary>
    /// The attributes to set. This member is required.
    /// </summary>
    [JsonPropertyName("attributes")]
    public required BundleIdCapabilityCreateRequestDataAttributes Attributes { get; set; }

    /// <summary>
    /// The relationships to other resources that you set with this request. This member is
    /// required.
    /// </summary>
    [JsonPropertyName("relationships")]
    public required BundleIdCapabilityCreateRequestDataRelationships Relationships { get; set; }
}
