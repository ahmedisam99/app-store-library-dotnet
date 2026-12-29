using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models.Enums;

/// <summary>
/// A setting of a capability.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/capabilitysetting"/>
[JsonConverter(typeof(JsonEnumMemberConverter<CapabilitySettingKey>))]
public enum CapabilitySettingKey
{
    /// <summary>
    /// Represents a value not yet supported by this version of the library.
    /// </summary>
    _Unmapped,

    /// <summary>
    /// The kind of iCloud support, for <see cref="CapabilityType.Icloud"/>. Its options are
    /// <see cref="CapabilityOptionKey.Xcode5"/> and <see cref="CapabilityOptionKey.Xcode6"/>.
    /// </summary>
    [EnumMember(Value = "ICLOUD_VERSION")]
    IcloudVersion,

    /// <summary>
    /// When the files of the app can be read, for <see cref="CapabilityType.DataProtection"/>. Its
    /// options are <see cref="CapabilityOptionKey.CompleteProtection"/>,
    /// <see cref="CapabilityOptionKey.ProtectedUnlessOpen"/> and
    /// <see cref="CapabilityOptionKey.ProtectedUntilFirstUserAuth"/>.
    /// </summary>
    [EnumMember(Value = "DATA_PROTECTION_PERMISSION_LEVEL")]
    DataProtectionPermissionLevel,

    /// <summary>
    /// How the app asks for consent, for <see cref="CapabilityType.AppleIdAuth"/>. Its option is
    /// <see cref="CapabilityOptionKey.PrimaryAppConsent"/>.
    /// </summary>
    [EnumMember(Value = "APPLE_ID_AUTH_APP_CONSENT")]
    AppleIdAuthAppConsent
}
