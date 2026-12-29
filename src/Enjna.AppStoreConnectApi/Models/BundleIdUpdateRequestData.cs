using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data element of the request body that renames a bundle ID.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/bundleidupdaterequest/data-data.dictionary"/>
public sealed class BundleIdUpdateRequestData
{
    /// <summary>
    /// The resource type. The value is always <c>bundleIds</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "bundleIds";

    /// <summary>
    /// The opaque resource ID of the bundle ID to rename. This member is required.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id { get; set; }

    /// <summary>
    /// The attributes to change. This member is required.
    /// </summary>
    [JsonPropertyName("attributes")]
    public required BundleIdUpdateRequestDataAttributes Attributes { get; set; }
}
