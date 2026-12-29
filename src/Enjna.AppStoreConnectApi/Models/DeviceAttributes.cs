using System;
using System.Text.Json.Serialization;
using Enjna.AppStoreConnectApi.Models.Enums;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes that describe a Devices resource.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/device/attributes-data.dictionary"/>
public sealed class DeviceAttributes
{
    /// <summary>
    /// The name of the device in your developer account. It often has the name of a person.
    /// </summary>
    [JsonPropertyName("name")]
    public string? Name { get; set; }

    /// <summary>
    /// The platform of the device.
    /// </summary>
    [JsonPropertyName("platform")]
    public BundleIdPlatform? Platform { get; set; }

    /// <summary>
    /// The unique identifier of the device.
    /// </summary>
    [JsonPropertyName("udid")]
    public string? Udid { get; set; }

    /// <summary>
    /// The kind of device.
    /// </summary>
    [JsonPropertyName("deviceClass")]
    public DeviceClass? DeviceClass { get; set; }

    /// <summary>
    /// Whether new provisioning profiles can have the device. Apple is reported to send
    /// <c>PROCESSING</c> and <c>INELIGIBLE</c> too, which its reference doesn't have, and which
    /// read as <see cref="DeviceStatus._Unmapped"/>. Its help says that processing can take up to
    /// 72 hours for a new or lapsed membership, and that profiles don't get the device until then.
    /// A device can be ineligible for up to 30 days when it was part of a membership that Apple
    /// terminated.
    /// </summary>
    [JsonPropertyName("status")]
    public DeviceStatus? Status { get; set; }

    /// <summary>
    /// The model of the device, such as <c>iPhone 16</c>.
    /// </summary>
    [JsonPropertyName("model")]
    public string? Model { get; set; }

    /// <summary>
    /// When the device was registered.
    /// </summary>
    [JsonPropertyName("addedDate")]
    public DateTimeOffset? AddedDate { get; set; }
}
