using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models.Enums;

/// <summary>
/// A kind of Apple device that you can register.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/device/attributes-data.dictionary"/>
[JsonConverter(typeof(JsonEnumMemberConverter<DeviceClass>))]
public enum DeviceClass
{
    /// <summary>
    /// Represents a value not yet supported by this version of the library.
    /// </summary>
    _Unmapped,

    /// <summary>
    /// Apple Vision Pro.
    /// </summary>
    [EnumMember(Value = "APPLE_VISION_PRO")]
    AppleVisionPro,

    /// <summary>
    /// Apple Watch.
    /// </summary>
    [EnumMember(Value = "APPLE_WATCH")]
    AppleWatch,

    /// <summary>
    /// iPad.
    /// </summary>
    [EnumMember(Value = "IPAD")]
    Ipad,

    /// <summary>
    /// iPhone.
    /// </summary>
    [EnumMember(Value = "IPHONE")]
    Iphone,

    /// <summary>
    /// iPod touch.
    /// </summary>
    [EnumMember(Value = "IPOD")]
    Ipod,

    /// <summary>
    /// Apple TV.
    /// </summary>
    [EnumMember(Value = "APPLE_TV")]
    AppleTv,

    /// <summary>
    /// Mac.
    /// </summary>
    [EnumMember(Value = "MAC")]
    Mac
}
