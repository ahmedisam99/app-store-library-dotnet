using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models.Enums;

/// <summary>
/// An option of a capability setting.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/capabilityoption"/>
[JsonConverter(typeof(JsonEnumMemberConverter<CapabilityOptionKey>))]
public enum CapabilityOptionKey
{
    /// <summary>
    /// Represents a value not yet supported by this version of the library.
    /// </summary>
    _Unmapped,

    /// <summary>
    /// iCloud without CloudKit, compatible with Xcode 5.
    /// </summary>
    [EnumMember(Value = "XCODE_5")]
    Xcode5,

    /// <summary>
    /// iCloud with CloudKit.
    /// </summary>
    [EnumMember(Value = "XCODE_6")]
    Xcode6,

    /// <summary>
    /// Files can be read only while the device is unlocked.
    /// </summary>
    [EnumMember(Value = "COMPLETE_PROTECTION")]
    CompleteProtection,

    /// <summary>
    /// A file that is already open can still be used after the device locks.
    /// </summary>
    [EnumMember(Value = "PROTECTED_UNLESS_OPEN")]
    ProtectedUnlessOpen,

    /// <summary>
    /// Files can be read once the device was unlocked after a restart.
    /// </summary>
    [EnumMember(Value = "PROTECTED_UNTIL_FIRST_USER_AUTH")]
    ProtectedUntilFirstUserAuth,

    /// <summary>
    /// The app is a primary App ID for Sign in with Apple. Only Apple's website can group it with
    /// another one instead.
    /// </summary>
    [EnumMember(Value = "PRIMARY_APP_CONSENT")]
    PrimaryAppConsent
}
