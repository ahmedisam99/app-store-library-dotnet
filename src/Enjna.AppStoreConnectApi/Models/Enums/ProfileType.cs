using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models.Enums;

/// <summary>
/// What a provisioning profile is for: a platform, and a way to distribute an app.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/profile/attributes-data.dictionary"/>
[JsonConverter(typeof(JsonEnumMemberConverter<ProfileType>))]
public enum ProfileType
{
    /// <summary>
    /// Represents a value not yet supported by this version of the library.
    /// </summary>
    _Unmapped,

    /// <summary>
    /// An iOS app on registered devices during development.
    /// </summary>
    [EnumMember(Value = "IOS_APP_DEVELOPMENT")]
    IosAppDevelopment,

    /// <summary>
    /// An iOS app for the App Store and TestFlight.
    /// </summary>
    [EnumMember(Value = "IOS_APP_STORE")]
    IosAppStore,

    /// <summary>
    /// An iOS app on registered devices, without Xcode.
    /// </summary>
    [EnumMember(Value = "IOS_APP_ADHOC")]
    IosAppAdHoc,

    /// <summary>
    /// An iOS app for the people of an organization in the Apple Developer Enterprise Program.
    /// </summary>
    [EnumMember(Value = "IOS_APP_INHOUSE")]
    IosAppInHouse,

    /// <summary>
    /// A Mac app on registered devices during development.
    /// </summary>
    [EnumMember(Value = "MAC_APP_DEVELOPMENT")]
    MacAppDevelopment,

    /// <summary>
    /// A Mac app for the Mac App Store and TestFlight.
    /// </summary>
    [EnumMember(Value = "MAC_APP_STORE")]
    MacAppStore,

    /// <summary>
    /// A Mac app outside the Mac App Store, with a Developer ID.
    /// </summary>
    [EnumMember(Value = "MAC_APP_DIRECT")]
    MacAppDirect,

    /// <summary>
    /// A tvOS app on registered devices during development.
    /// </summary>
    [EnumMember(Value = "TVOS_APP_DEVELOPMENT")]
    TvOsAppDevelopment,

    /// <summary>
    /// A tvOS app for the App Store and TestFlight.
    /// </summary>
    [EnumMember(Value = "TVOS_APP_STORE")]
    TvOsAppStore,

    /// <summary>
    /// A tvOS app on registered devices, without Xcode.
    /// </summary>
    [EnumMember(Value = "TVOS_APP_ADHOC")]
    TvOsAppAdHoc,

    /// <summary>
    /// A tvOS app for the people of an organization in the Apple Developer Enterprise Program.
    /// </summary>
    [EnumMember(Value = "TVOS_APP_INHOUSE")]
    TvOsAppInHouse,

    /// <summary>
    /// A Mac Catalyst app on registered devices during development.
    /// </summary>
    [EnumMember(Value = "MAC_CATALYST_APP_DEVELOPMENT")]
    MacCatalystAppDevelopment,

    /// <summary>
    /// A Mac Catalyst app for the Mac App Store and TestFlight.
    /// </summary>
    [EnumMember(Value = "MAC_CATALYST_APP_STORE")]
    MacCatalystAppStore,

    /// <summary>
    /// A Mac Catalyst app outside the Mac App Store, with a Developer ID.
    /// </summary>
    [EnumMember(Value = "MAC_CATALYST_APP_DIRECT")]
    MacCatalystAppDirect
}
