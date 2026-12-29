using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models.Enums;

/// <summary>
/// The operating system that a bundle ID, a device, a certificate or a profile is for.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/bundleidplatform"/>
[JsonConverter(typeof(JsonEnumMemberConverter<BundleIdPlatform>))]
public enum BundleIdPlatform
{
    /// <summary>
    /// Represents a value not yet supported by this version of the library.
    /// </summary>
    _Unmapped,

    /// <summary>
    /// iOS.
    /// </summary>
    [EnumMember(Value = "IOS")]
    Ios,

    /// <summary>
    /// macOS.
    /// </summary>
    [EnumMember(Value = "MAC_OS")]
    MacOs,

    /// <summary>
    /// Every platform. Apple can answer with this for a bundle ID that was registered for
    /// <see cref="Ios"/> or <see cref="MacOs"/>, and is reported to refuse it in the request that
    /// registers one.
    /// </summary>
    [EnumMember(Value = "UNIVERSAL")]
    Universal
}
