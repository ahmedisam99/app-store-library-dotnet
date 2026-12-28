using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models.Enums;

/// <summary>
/// A set of devices whose screens take the same assets.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appassetlibrarydisplayclass"/>
[JsonConverter(typeof(JsonEnumMemberConverter<AppAssetLibraryDisplayClass>))]
public enum AppAssetLibraryDisplayClass
{
    /// <summary>
    /// Represents a value not yet supported by this version of the library.
    /// </summary>
    _Unmapped,

    /// <summary>
    /// The default display class.
    /// </summary>
    [EnumMember(Value = "DEFAULT")]
    Default,

    /// <summary>
    /// Apple Watch Ultra.
    /// </summary>
    [EnumMember(Value = "WATCH_ULTRA")]
    WatchUltra,

    /// <summary>
    /// Apple Watch Series 10.
    /// </summary>
    [EnumMember(Value = "WATCH_SERIES_10")]
    WatchSeries10,

    /// <summary>
    /// Apple Watch Series 7.
    /// </summary>
    [EnumMember(Value = "WATCH_SERIES_7")]
    WatchSeries7,

    /// <summary>
    /// Apple Watch Series 4.
    /// </summary>
    [EnumMember(Value = "WATCH_SERIES_4")]
    WatchSeries4,

    /// <summary>
    /// Apple Watch Series 3.
    /// </summary>
    [EnumMember(Value = "WATCH_SERIES_3")]
    WatchSeries3,

    /// <summary>
    /// iPhone Duo.
    /// </summary>
    [EnumMember(Value = "IPHONE_DUO")]
    IphoneDuo,

    /// <summary>
    /// iPhone with the Dynamic Island and a large display.
    /// </summary>
    [EnumMember(Value = "IPHONE_DYNAMIC_ISLAND_LARGE_DISPLAY")]
    IphoneDynamicIslandLargeDisplay,

    /// <summary>
    /// iPhone with the Dynamic Island and a medium display.
    /// </summary>
    [EnumMember(Value = "IPHONE_DYNAMIC_ISLAND_MEDIUM_DISPLAY")]
    IphoneDynamicIslandMediumDisplay,

    /// <summary>
    /// iPhone with Face ID and a large display.
    /// </summary>
    [EnumMember(Value = "IPHONE_FACE_ID_LARGE_DISPLAY")]
    IphoneFaceIdLargeDisplay,

    /// <summary>
    /// iPhone with Face ID and a medium display.
    /// </summary>
    [EnumMember(Value = "IPHONE_FACE_ID_MEDIUM_DISPLAY")]
    IphoneFaceIdMediumDisplay,

    /// <summary>
    /// iPhone with a Home button and a large display.
    /// </summary>
    [EnumMember(Value = "IPHONE_HOME_BUTTON_LARGE_DISPLAY")]
    IphoneHomeButtonLargeDisplay,

    /// <summary>
    /// iPhone with a Home button and a medium display.
    /// </summary>
    [EnumMember(Value = "IPHONE_HOME_BUTTON_MEDIUM_DISPLAY")]
    IphoneHomeButtonMediumDisplay,

    /// <summary>
    /// iPhone with a Home button and a 4-inch display.
    /// </summary>
    [EnumMember(Value = "IPHONE_HOME_BUTTON_40_DISPLAY")]
    IphoneHomeButton40Display,

    /// <summary>
    /// iPhone with a Home button and a 3.5-inch display.
    /// </summary>
    [EnumMember(Value = "IPHONE_HOME_BUTTON_35_DISPLAY")]
    IphoneHomeButton35Display,

    /// <summary>
    /// iPad with a 13-inch display.
    /// </summary>
    [EnumMember(Value = "IPAD_13_DISPLAY")]
    Ipad13Display,

    /// <summary>
    /// iPad with an 11-inch display.
    /// </summary>
    [EnumMember(Value = "IPAD_11_DISPLAY")]
    Ipad11Display,

    /// <summary>
    /// iPad with a 12.9-inch display.
    /// </summary>
    [EnumMember(Value = "IPAD_129_DISPLAY")]
    Ipad129Display,

    /// <summary>
    /// iPad with a 10.5-inch display.
    /// </summary>
    [EnumMember(Value = "IPAD_105_DISPLAY")]
    Ipad105Display,

    /// <summary>
    /// iPad with a 9.7-inch display.
    /// </summary>
    [EnumMember(Value = "IPAD_97_DISPLAY")]
    Ipad97Display
}
