using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models.Enums;

/// <summary>
/// An App Store feature that shows library assets.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appassetlibraryfeature"/>
[JsonConverter(typeof(JsonEnumMemberConverter<AppAssetLibraryFeature>))]
public enum AppAssetLibraryFeature
{
    /// <summary>
    /// Represents a value not yet supported by this version of the library.
    /// </summary>
    _Unmapped,

    /// <summary>
    /// App Store versions.
    /// </summary>
    [EnumMember(Value = "APP_STORE_VERSIONS")]
    AppStoreVersions,

    /// <summary>
    /// Custom product pages.
    /// </summary>
    [EnumMember(Value = "CUSTOM_PRODUCT_PAGES")]
    CustomProductPages,

    /// <summary>
    /// Product page optimization, which Apple also calls App Store version experiments.
    /// </summary>
    [EnumMember(Value = "PRODUCT_PAGE_OPTIMIZATIONS")]
    ProductPageOptimizations,

    /// <summary>
    /// In-app events.
    /// </summary>
    [EnumMember(Value = "IN_APP_EVENTS")]
    InAppEvents,

    /// <summary>
    /// In-app purchases.
    /// </summary>
    [EnumMember(Value = "IN_APP_PURCHASES")]
    InAppPurchases,

    /// <summary>
    /// Auto-renewable subscriptions.
    /// </summary>
    [EnumMember(Value = "SUBSCRIPTIONS")]
    Subscriptions,

    /// <summary>
    /// Retention messages.
    /// </summary>
    [EnumMember(Value = "RETENTION_MESSAGING")]
    RetentionMessaging,

    /// <summary>
    /// Game Center.
    /// </summary>
    [EnumMember(Value = "GAME_CENTER")]
    GameCenter,

    /// <summary>
    /// App Clips.
    /// </summary>
    [EnumMember(Value = "APP_CLIPS")]
    AppClips,

    /// <summary>
    /// Apple Ads.
    /// </summary>
    [EnumMember(Value = "APPLE_ADS")]
    AppleAds
}
