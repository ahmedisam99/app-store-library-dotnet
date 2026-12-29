using System.Text.Json.Serialization;
using Enjna.AppStoreConnectApi.Models.Enums;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes of the request body that changes the name or the status of a device.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/deviceupdaterequest/data-data.dictionary/attributes-data.dictionary"/>
public sealed class DeviceUpdateRequestDataAttributes : AttributeChangeSet
{
    /// <summary>
    /// The new name of the device in your developer account.
    /// </summary>
    [JsonPropertyName("name")]
    public string? Name { get => Get<string?>(); set => Set(value); }

    /// <summary>
    /// Whether the device is enabled. <see cref="DeviceStatus.Disabled"/> makes every provisioning
    /// profile that has the device invalid, and doesn't make room for another device.
    /// </summary>
    [JsonPropertyName("status")]
    public DeviceStatus? Status { get => Get<DeviceStatus?>(); set => Set(value); }
}
