using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models.Enums;

/// <summary>
/// How far the phased release of an App Store version has got.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/phasedreleasestate"/>
[JsonConverter(typeof(JsonEnumMemberConverter<PhasedReleaseState>))]
public enum PhasedReleaseState
{
    /// <summary>
    /// Represents a value not yet supported by this version of the library.
    /// </summary>
    _Unmapped,

    /// <summary>
    /// The phased release hasn't started.
    /// </summary>
    [EnumMember(Value = "INACTIVE")]
    Inactive,

    /// <summary>
    /// The version is released, and reaches more of the people with automatic updates each day.
    /// </summary>
    [EnumMember(Value = "ACTIVE")]
    Active,

    /// <summary>
    /// You paused the phased release.
    /// </summary>
    [EnumMember(Value = "PAUSED")]
    Paused,

    /// <summary>
    /// The version is released to everyone with automatic updates, and the phased release is over.
    /// </summary>
    [EnumMember(Value = "COMPLETE")]
    Complete
}
