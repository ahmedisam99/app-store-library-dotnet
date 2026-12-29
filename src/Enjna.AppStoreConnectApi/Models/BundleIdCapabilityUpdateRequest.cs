using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The request body you use to change the settings of a capability.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/bundleidcapabilityupdaterequest"/>
public sealed class BundleIdCapabilityUpdateRequest
{
    /// <summary>
    /// The resource data. This member is required.
    /// </summary>
    [JsonPropertyName("data")]
    public required BundleIdCapabilityUpdateRequestData Data { get; set; }
}
