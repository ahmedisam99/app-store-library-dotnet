using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models.Enums;

/// <summary>
/// A capability that an app can use, such as push notifications.
/// </summary>
/// <remarks>
/// Apple's website has more of them than its API. One that you turned on there reads as
/// <see cref="_Unmapped"/>, and you can only change it there.
/// </remarks>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/capabilitytype"/>
[JsonConverter(typeof(JsonEnumMemberConverter<CapabilityType>))]
public enum CapabilityType
{
    /// <summary>
    /// Represents a value not yet supported by this version of the library.
    /// </summary>
    _Unmapped,

    /// <summary>
    /// iCloud, with CloudKit, documents and key-value storage. It has a setting,
    /// <see cref="CapabilitySettingKey.IcloudVersion"/>.
    /// </summary>
    [EnumMember(Value = "ICLOUD")]
    Icloud,

    /// <summary>
    /// In-App Purchase. A new bundle ID has it from the start, unless it is a wildcard.
    /// </summary>
    [EnumMember(Value = "IN_APP_PURCHASE")]
    InAppPurchase,

    /// <summary>
    /// Game Center.
    /// </summary>
    [EnumMember(Value = "GAME_CENTER")]
    GameCenter,

    /// <summary>
    /// Push notifications.
    /// </summary>
    [EnumMember(Value = "PUSH_NOTIFICATIONS")]
    PushNotifications,

    /// <summary>
    /// Wallet, to read and add the passes of your pass type IDs.
    /// </summary>
    [EnumMember(Value = "WALLET")]
    Wallet,

    /// <summary>
    /// Inter-App Audio.
    /// </summary>
    [EnumMember(Value = "INTER_APP_AUDIO")]
    InterAppAudio,

    /// <summary>
    /// Maps, for an app that gives directions.
    /// </summary>
    [EnumMember(Value = "MAPS")]
    Maps,

    /// <summary>
    /// Associated domains, such as for universal links.
    /// </summary>
    [EnumMember(Value = "ASSOCIATED_DOMAINS")]
    AssociatedDomains,

    /// <summary>
    /// Personal VPN.
    /// </summary>
    [EnumMember(Value = "PERSONAL_VPN")]
    PersonalVpn,

    /// <summary>
    /// App groups, which let your apps and extensions share data.
    /// </summary>
    [EnumMember(Value = "APP_GROUPS")]
    AppGroups,

    /// <summary>
    /// HealthKit.
    /// </summary>
    [EnumMember(Value = "HEALTHKIT")]
    HealthKit,

    /// <summary>
    /// HomeKit.
    /// </summary>
    [EnumMember(Value = "HOMEKIT")]
    HomeKit,

    /// <summary>
    /// Wireless Accessory Configuration.
    /// </summary>
    [EnumMember(Value = "WIRELESS_ACCESSORY_CONFIGURATION")]
    WirelessAccessoryConfiguration,

    /// <summary>
    /// Apple Pay.
    /// </summary>
    [EnumMember(Value = "APPLE_PAY")]
    ApplePay,

    /// <summary>
    /// Data Protection. It has a setting,
    /// <see cref="CapabilitySettingKey.DataProtectionPermissionLevel"/>.
    /// </summary>
    [EnumMember(Value = "DATA_PROTECTION")]
    DataProtection,

    /// <summary>
    /// Siri.
    /// </summary>
    [EnumMember(Value = "SIRIKIT")]
    SiriKit,

    /// <summary>
    /// Network extensions.
    /// </summary>
    [EnumMember(Value = "NETWORK_EXTENSIONS")]
    NetworkExtensions,

    /// <summary>
    /// Multipath.
    /// </summary>
    [EnumMember(Value = "MULTIPATH")]
    Multipath,

    /// <summary>
    /// Hotspot.
    /// </summary>
    [EnumMember(Value = "HOT_SPOT")]
    HotSpot,

    /// <summary>
    /// NFC tag reading.
    /// </summary>
    [EnumMember(Value = "NFC_TAG_READING")]
    NfcTagReading,

    /// <summary>
    /// ClassKit.
    /// </summary>
    [EnumMember(Value = "CLASSKIT")]
    ClassKit,

    /// <summary>
    /// AutoFill credential provider.
    /// </summary>
    [EnumMember(Value = "AUTOFILL_CREDENTIAL_PROVIDER")]
    AutofillCredentialProvider,

    /// <summary>
    /// Access Wi-Fi information.
    /// </summary>
    [EnumMember(Value = "ACCESS_WIFI_INFORMATION")]
    AccessWifiInformation,

    /// <summary>
    /// Custom network protocols.
    /// </summary>
    [EnumMember(Value = "NETWORK_CUSTOM_PROTOCOL")]
    NetworkCustomProtocol,

    /// <summary>
    /// Low-latency HLS.
    /// </summary>
    [EnumMember(Value = "COREMEDIA_HLS_LOW_LATENCY")]
    CoreMediaHlsLowLatency,

    /// <summary>
    /// Installing system extensions, on the Mac.
    /// </summary>
    [EnumMember(Value = "SYSTEM_EXTENSION_INSTALL")]
    SystemExtensionInstall,

    /// <summary>
    /// User management.
    /// </summary>
    [EnumMember(Value = "USER_MANAGEMENT")]
    UserManagement,

    /// <summary>
    /// Sign in with Apple. It has a setting,
    /// <see cref="CapabilitySettingKey.AppleIdAuthAppConsent"/>.
    /// </summary>
    [EnumMember(Value = "APPLE_ID_AUTH")]
    AppleIdAuth
}
