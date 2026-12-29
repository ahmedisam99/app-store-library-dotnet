using System.Text.Json.Serialization;
using Enjna.AppStoreConnectApi.Models.Enums;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes that describe a Bundle ID Capabilities resource.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/bundleidcapability/attributes-data.dictionary"/>
public sealed class BundleIdCapabilityAttributes
{
    /// <summary>
    /// The capability.
    /// </summary>
    [JsonPropertyName("capabilityType")]
    public CapabilityType? CapabilityType { get; set; }

    /// <summary>
    /// The settings of the capability, for one that has any.
    /// </summary>
    [JsonPropertyName("settings")]
    public CapabilitySetting[]? Settings { get; set; }
}
