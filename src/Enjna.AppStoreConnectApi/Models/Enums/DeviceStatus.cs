using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models.Enums;

/// <summary>
/// Whether new provisioning profiles can have a registered device.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/device/attributes-data.dictionary"/>
[JsonConverter(typeof(JsonEnumMemberConverter<DeviceStatus>))]
public enum DeviceStatus
{
    /// <summary>
    /// Represents a value not yet supported by this version of the library.
    /// </summary>
    _Unmapped,

    /// <summary>
    /// They can.
    /// </summary>
    [EnumMember(Value = "ENABLED")]
    Enabled,

    /// <summary>
    /// They can't, and the profiles that had the device are invalid.
    /// </summary>
    [EnumMember(Value = "DISABLED")]
    Disabled
}
