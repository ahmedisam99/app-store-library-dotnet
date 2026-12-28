using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models.Enums;

/// <summary>
/// Where on an App Store surface a placement shows its asset.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appassetlibraryplacementtype"/>
[JsonConverter(typeof(JsonEnumMemberConverter<AppAssetLibraryPlacementType>))]
public enum AppAssetLibraryPlacementType
{
    /// <summary>
    /// Represents a value not yet supported by this version of the library.
    /// </summary>
    _Unmapped,

    /// <summary>
    /// A screenshot on a product page.
    /// </summary>
    [EnumMember(Value = "APP_SCREENSHOT")]
    AppScreenshot,

    /// <summary>
    /// A screenshot of an iMessage app.
    /// </summary>
    [EnumMember(Value = "IMESSAGE_APP_SCREENSHOT")]
    ImessageAppScreenshot,

    /// <summary>
    /// An app preview, which is a video, on a product page.
    /// </summary>
    [EnumMember(Value = "APP_PREVIEW")]
    AppPreview,

    /// <summary>
    /// The header of a product page.
    /// </summary>
    [EnumMember(Value = "PRODUCT_PAGE_HEADER_ASSET")]
    ProductPageHeaderAsset,

    /// <summary>
    /// The app's entry in App Store search results.
    /// </summary>
    [EnumMember(Value = "APP_STORE_SEARCH_RESULTS_ASSET")]
    AppStoreSearchResultsAsset,

    /// <summary>
    /// An ad in App Store search results.
    /// </summary>
    [EnumMember(Value = "SEARCH_RESULTS_ADS_ASSET")]
    SearchResultsAdsAsset,

    /// <summary>
    /// An ad on the Today tab.
    /// </summary>
    [EnumMember(Value = "TODAY_TAB_ADS_ASSET")]
    TodayTabAdsAsset,

    /// <summary>
    /// The card of an in-app event.
    /// </summary>
    [EnumMember(Value = "EVENT_CARD_ASSET")]
    EventCardAsset,

    /// <summary>
    /// The details page of an in-app event.
    /// </summary>
    [EnumMember(Value = "EVENT_DETAILS_PAGE_ASSET")]
    EventDetailsPageAsset,

    /// <summary>
    /// The image of a retention message.
    /// </summary>
    [EnumMember(Value = "RETENTION_MESSAGE_ASSET")]
    RetentionMessageAsset
}
