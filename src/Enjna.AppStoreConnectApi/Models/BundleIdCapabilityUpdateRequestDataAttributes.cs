using System.Text.Json.Serialization;
using Enjna.AppStoreConnectApi.Models.Enums;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes of the request body that changes the settings of a capability.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/bundleidcapabilityupdaterequest/data-data.dictionary/attributes-data.dictionary"/>
public sealed class BundleIdCapabilityUpdateRequestDataAttributes : AttributeChangeSet
{
    /// <summary>
    /// The capability the settings are for.
    /// </summary>
    [JsonPropertyName("capabilityType")]
    public CapabilityType? CapabilityType { get => Get<CapabilityType?>(); set => Set(value); }

    /// <summary>
    /// The new settings of the capability. For each setting, send its
    /// <see cref="CapabilitySetting.Key"/> and its <see cref="CapabilitySetting.Options"/>, and for
    /// each option its <see cref="CapabilityOption.Key"/> and
    /// <see cref="CapabilityOption.Enabled"/>. The other members are what Apple sends you. This
    /// attribute is required.
    /// </summary>
    [JsonPropertyName("settings")]
    public required CapabilitySetting[]? Settings { get => Get<CapabilitySetting[]?>(); set => Set(value); }
}
