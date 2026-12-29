using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models.Enums;

/// <summary>
/// The platform an action builds for. Apple writes these values in another way than those of
/// <see cref="Platform"/>.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/ciaction"/>
[JsonConverter(typeof(JsonEnumMemberConverter<CiActionPlatform>))]
public enum CiActionPlatform
{
    /// <summary>
    /// Represents a value not yet supported by this version of the library.
    /// </summary>
    _Unmapped,

    /// <summary>
    /// macOS.
    /// </summary>
    [EnumMember(Value = "MACOS")]
    MacOs,

    /// <summary>
    /// iOS.
    /// </summary>
    [EnumMember(Value = "IOS")]
    Ios,

    /// <summary>
    /// tvOS.
    /// </summary>
    [EnumMember(Value = "TVOS")]
    TvOs,

    /// <summary>
    /// watchOS.
    /// </summary>
    [EnumMember(Value = "WATCHOS")]
    WatchOs,

    /// <summary>
    /// visionOS.
    /// </summary>
    [EnumMember(Value = "VISIONOS")]
    VisionOs
}
