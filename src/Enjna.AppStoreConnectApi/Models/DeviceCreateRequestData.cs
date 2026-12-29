using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data element of the request body that registers a device.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/devicecreaterequest/data-data.dictionary"/>
public sealed class DeviceCreateRequestData
{
    /// <summary>
    /// The resource type. The value is always <c>devices</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "devices";

    /// <summary>
    /// The attributes to set. This member is required.
    /// </summary>
    [JsonPropertyName("attributes")]
    public required DeviceCreateRequestDataAttributes Attributes { get; set; }
}
