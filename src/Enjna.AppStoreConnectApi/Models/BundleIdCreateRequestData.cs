using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data element of the request body that registers a bundle ID.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/bundleidcreaterequest/data-data.dictionary"/>
public sealed class BundleIdCreateRequestData
{
    /// <summary>
    /// The resource type. The value is always <c>bundleIds</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "bundleIds";

    /// <summary>
    /// The attributes to set. This member is required.
    /// </summary>
    [JsonPropertyName("attributes")]
    public required BundleIdCreateRequestDataAttributes Attributes { get; set; }
}
