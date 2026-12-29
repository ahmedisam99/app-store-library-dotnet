using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models.Enums;

/// <summary>
/// How a tester's device was connected to the internet when they sent feedback.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/deviceconnectiontype"/>
[JsonConverter(typeof(JsonEnumMemberConverter<DeviceConnectionType>))]
public enum DeviceConnectionType
{
    /// <summary>
    /// Represents a value not yet supported by this version of the library.
    /// </summary>
    _Unmapped,

    /// <summary>
    /// Over Wi-Fi.
    /// </summary>
    [EnumMember(Value = "WIFI")]
    Wifi,

    /// <summary>
    /// Over a mobile network.
    /// </summary>
    [EnumMember(Value = "MOBILE_DATA")]
    MobileData,

    /// <summary>
    /// Over a cable.
    /// </summary>
    [EnumMember(Value = "WIRE")]
    Wire,

    /// <summary>
    /// App Store Connect doesn't know.
    /// </summary>
    [EnumMember(Value = "UNKNOWN")]
    Unknown,

    /// <summary>
    /// The device was offline.
    /// </summary>
    [EnumMember(Value = "NONE")]
    None
}
