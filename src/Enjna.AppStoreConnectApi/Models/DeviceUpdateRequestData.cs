using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data element of the request body that changes the name or the status of a device.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/deviceupdaterequest/data-data.dictionary"/>
public sealed class DeviceUpdateRequestData
{
    /// <summary>
    /// The resource type. The value is always <c>devices</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "devices";

    /// <summary>
    /// The opaque resource ID of the device to change. This member is required.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id { get; set; }

    /// <summary>
    /// The attributes to change. This member is required.
    /// </summary>
    [JsonPropertyName("attributes")]
    public required DeviceUpdateRequestDataAttributes Attributes { get; set; }
}
