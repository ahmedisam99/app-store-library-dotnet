using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The request body you use to change the name or the status of a device.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/deviceupdaterequest"/>
public sealed class DeviceUpdateRequest
{
    /// <summary>
    /// The resource data. This member is required.
    /// </summary>
    [JsonPropertyName("data")]
    public required DeviceUpdateRequestData Data { get; set; }
}
