using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models.Enums;

/// <summary>
/// What an icon that came with a build is for.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/iconassettype"/>
[JsonConverter(typeof(JsonEnumMemberConverter<IconAssetType>))]
public enum IconAssetType
{
    /// <summary>
    /// Represents a value not yet supported by this version of the library.
    /// </summary>
    _Unmapped,

    /// <summary>
    /// The icon of the app on the App Store.
    /// </summary>
    [EnumMember(Value = "APP_STORE")]
    AppStore,

    /// <summary>
    /// The icon of an iMessage app on the App Store for iMessage.
    /// </summary>
    [EnumMember(Value = "MESSAGES_APP_STORE")]
    MessagesAppStore,

    /// <summary>
    /// The icon of an Apple Watch app on the App Store.
    /// </summary>
    [EnumMember(Value = "WATCH_APP_STORE")]
    WatchAppStore,

    /// <summary>
    /// The icon of the app on the Home Screen of an Apple TV.
    /// </summary>
    [EnumMember(Value = "TV_OS_HOME_SCREEN")]
    TvOsHomeScreen,

    /// <summary>
    /// The image of the app on the top shelf of an Apple TV.
    /// </summary>
    [EnumMember(Value = "TV_OS_TOP_SHELF")]
    TvOsTopShelf,

    /// <summary>
    /// Another icon that is in the build for a product page experiment.
    /// </summary>
    [EnumMember(Value = "ALTERNATE_EXPERIMENT")]
    AlternateExperiment
}
