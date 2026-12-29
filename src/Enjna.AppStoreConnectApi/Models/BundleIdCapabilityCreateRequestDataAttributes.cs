using System.Text.Json.Serialization;
using Enjna.AppStoreConnectApi.Models.Enums;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes of the request body that turns on a capability of a bundle ID.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/bundleidcapabilitycreaterequest/data-data.dictionary/attributes-data.dictionary"/>
public sealed class BundleIdCapabilityCreateRequestDataAttributes
{
    /// <summary>
    /// The capability to turn on. This attribute is required.
    /// </summary>
    [JsonPropertyName("capabilityType")]
    public required CapabilityType CapabilityType { get; set; }

    /// <summary>
    /// The settings of the capability. Only iCloud, Data Protection and Sign in with Apple have
    /// one, which <see cref="CapabilitySettingKey"/> describes. Apple has been seen refusing Sign
    /// in with Apple without it. For each setting, send its <see cref="CapabilitySetting.Key"/> and
    /// its <see cref="CapabilitySetting.Options"/>, and for each option its
    /// <see cref="CapabilityOption.Key"/> and <see cref="CapabilityOption.Enabled"/>. The other
    /// members are what Apple sends you.
    /// </summary>
    [JsonPropertyName("settings")]
    public CapabilitySetting[]? Settings { get; set; }
}
