using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models.Enums;

/// <summary>
/// A kind of certificate.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/certificatetype"/>
[JsonConverter(typeof(JsonEnumMemberConverter<CertificateType>))]
public enum CertificateType
{
    /// <summary>
    /// Represents a value not yet supported by this version of the library.
    /// </summary>
    _Unmapped,

    /// <summary>
    /// Apple Pay Payment Processing: decrypts the payments that Apple sends to a merchant. It
    /// belongs to a merchant ID.
    /// </summary>
    [EnumMember(Value = "APPLE_PAY")]
    ApplePay,

    /// <summary>
    /// Apple Pay Merchant Identity: proves to Apple Pay who a merchant is, for payments on the web.
    /// </summary>
    [EnumMember(Value = "APPLE_PAY_MERCHANT_IDENTITY")]
    ApplePayMerchantIdentity,

    /// <summary>
    /// Apple Pay identity of a payment service provider. Apple doesn't describe it.
    /// </summary>
    [EnumMember(Value = "APPLE_PAY_PSP_IDENTITY")]
    ApplePayPspIdentity,

    /// <summary>
    /// Apple Pay Payment Processing with an RSA key. Apple doesn't describe it, but says that some
    /// regions use RSA instead of elliptic curves.
    /// </summary>
    [EnumMember(Value = "APPLE_PAY_RSA")]
    ApplePayRsa,

    /// <summary>
    /// Developer ID for kernel extensions, from the first Developer ID authority, which expires on
    /// February 1, 2027.
    /// </summary>
    [EnumMember(Value = "DEVELOPER_ID_KEXT")]
    DeveloperIdKext,

    /// <summary>
    /// Developer ID for kernel extensions, from the current Developer ID authority.
    /// </summary>
    [EnumMember(Value = "DEVELOPER_ID_KEXT_G2")]
    DeveloperIdKextG2,

    /// <summary>
    /// Developer ID Application: signs a Mac app for distribution outside the Mac App Store. It
    /// comes from the first Developer ID authority, which expires on February 1, 2027.
    /// </summary>
    [EnumMember(Value = "DEVELOPER_ID_APPLICATION")]
    DeveloperIdApplication,

    /// <summary>
    /// Developer ID Application, from the current Developer ID authority.
    /// </summary>
    [EnumMember(Value = "DEVELOPER_ID_APPLICATION_G2")]
    DeveloperIdApplicationG2,

    /// <summary>
    /// Apple Development: runs an app on registered devices, on any platform.
    /// </summary>
    [EnumMember(Value = "DEVELOPMENT")]
    Development,

    /// <summary>
    /// Apple Distribution: signs an app for the App Store or for registered devices, on any
    /// platform.
    /// </summary>
    [EnumMember(Value = "DISTRIBUTION")]
    Distribution,

    /// <summary>
    /// Identity access. Apple doesn't describe it.
    /// </summary>
    [EnumMember(Value = "IDENTITY_ACCESS")]
    IdentityAccess,

    /// <summary>
    /// iOS Development, for Xcode 11 and earlier. Use <see cref="Development"/> with later
    /// versions.
    /// </summary>
    [EnumMember(Value = "IOS_DEVELOPMENT")]
    IosDevelopment,

    /// <summary>
    /// iOS Distribution, for Xcode 11 and earlier. Use <see cref="Distribution"/> with later
    /// versions.
    /// </summary>
    [EnumMember(Value = "IOS_DISTRIBUTION")]
    IosDistribution,

    /// <summary>
    /// Mac App Distribution: signs an app for the Mac App Store.
    /// </summary>
    [EnumMember(Value = "MAC_APP_DISTRIBUTION")]
    MacAppDistribution,

    /// <summary>
    /// Mac Installer Distribution: signs the installer package that takes an app to the Mac App
    /// Store.
    /// </summary>
    [EnumMember(Value = "MAC_INSTALLER_DISTRIBUTION")]
    MacInstallerDistribution,

    /// <summary>
    /// Mac Development: runs a Mac app with certain services during development.
    /// </summary>
    [EnumMember(Value = "MAC_APP_DEVELOPMENT")]
    MacAppDevelopment,

    /// <summary>
    /// Pass Type ID: signs the passes of a pass type ID for Wallet, and their updates.
    /// </summary>
    [EnumMember(Value = "PASS_TYPE_ID")]
    PassTypeId,

    /// <summary>
    /// Pass Type ID, for passes that also work over NFC.
    /// </summary>
    [EnumMember(Value = "PASS_TYPE_ID_WITH_NFC")]
    PassTypeIdWithNfc
}
