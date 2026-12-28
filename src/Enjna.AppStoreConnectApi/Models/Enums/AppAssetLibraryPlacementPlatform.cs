using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models.Enums;

/// <summary>
/// The App Store a placement group is for.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appassetlibraryplacementplatform"/>
[JsonConverter(typeof(JsonEnumMemberConverter<AppAssetLibraryPlacementPlatform>))]
public enum AppAssetLibraryPlacementPlatform
{
    /// <summary>
    /// Represents a value not yet supported by this version of the library.
    /// </summary>
    _Unmapped,

    /// <summary>
    /// The App Store on iPhone.
    /// </summary>
    [EnumMember(Value = "IPHONE_APP_STORE")]
    IphoneAppStore,

    /// <summary>
    /// The App Store on iPad.
    /// </summary>
    [EnumMember(Value = "IPAD_APP_STORE")]
    IpadAppStore,

    /// <summary>
    /// The App Store on Apple Watch.
    /// </summary>
    [EnumMember(Value = "WATCH_APP_STORE")]
    WatchAppStore,

    /// <summary>
    /// The App Store for iMessage.
    /// </summary>
    [EnumMember(Value = "IMESSAGE_APP_STORE")]
    ImessageAppStore,

    /// <summary>
    /// The App Store on Apple Vision Pro.
    /// </summary>
    [EnumMember(Value = "VISION_PRO_APP_STORE")]
    VisionProAppStore,

    /// <summary>
    /// The Mac App Store.
    /// </summary>
    [EnumMember(Value = "MAC_APP_STORE")]
    MacAppStore,

    /// <summary>
    /// The App Store on Apple TV.
    /// </summary>
    [EnumMember(Value = "TV_APP_STORE")]
    TvAppStore,

    /// <summary>
    /// Any App Store.
    /// </summary>
    [EnumMember(Value = "ANY")]
    Any
}
