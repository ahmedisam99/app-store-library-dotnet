using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The request body you use to register a device.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/devicecreaterequest"/>
public sealed class DeviceCreateRequest
{
    /// <summary>
    /// The resource data. This member is required.
    /// </summary>
    [JsonPropertyName("data")]
    public required DeviceCreateRequestData Data { get; set; }
}
