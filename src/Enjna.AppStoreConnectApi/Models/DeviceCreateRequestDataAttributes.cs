using System.Text.Json.Serialization;
using Enjna.AppStoreConnectApi.Models.Enums;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes of the request body that registers a device.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/devicecreaterequest/data-data.dictionary/attributes-data.dictionary"/>
public sealed class DeviceCreateRequestDataAttributes
{
    /// <summary>
    /// The name to give the device in your developer account. This attribute is required.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name { get; set; }

    /// <summary>
    /// The platform of the device. This attribute is required.
    /// </summary>
    [JsonPropertyName("platform")]
    public required BundleIdPlatform Platform { get; set; }

    /// <summary>
    /// The unique identifier of the device. For a Mac with Apple silicon, use its provisioning
    /// UDID. This attribute is required.
    /// </summary>
    [JsonPropertyName("udid")]
    public required string Udid { get; set; }
}
