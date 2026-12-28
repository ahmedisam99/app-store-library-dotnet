using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models.Enums;

/// <summary>
/// A kind of Apple device.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/devicefamily"/>
[JsonConverter(typeof(JsonEnumMemberConverter<DeviceFamily>))]
public enum DeviceFamily
{
    /// <summary>
    /// Represents a value not yet supported by this version of the library.
    /// </summary>
    _Unmapped,

    /// <summary>
    /// iPhone.
    /// </summary>
    [EnumMember(Value = "IPHONE")]
    Iphone,

    /// <summary>
    /// iPad.
    /// </summary>
    [EnumMember(Value = "IPAD")]
    Ipad,

    /// <summary>
    /// Apple TV.
    /// </summary>
    [EnumMember(Value = "APPLE_TV")]
    AppleTv,

    /// <summary>
    /// Apple Watch.
    /// </summary>
    [EnumMember(Value = "APPLE_WATCH")]
    AppleWatch,

    /// <summary>
    /// Mac.
    /// </summary>
    [EnumMember(Value = "MAC")]
    Mac,

    /// <summary>
    /// Apple Vision Pro.
    /// </summary>
    [EnumMember(Value = "VISION")]
    Vision
}
