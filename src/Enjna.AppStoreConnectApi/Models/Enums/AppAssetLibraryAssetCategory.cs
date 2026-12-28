using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models.Enums;

/// <summary>
/// What a library image or video is for, which decides the placement types that accept it.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appassetlibraryassetcategory"/>
[JsonConverter(typeof(JsonEnumMemberConverter<AppAssetLibraryAssetCategory>))]
public enum AppAssetLibraryAssetCategory
{
    /// <summary>
    /// Represents a value not yet supported by this version of the library.
    /// </summary>
    _Unmapped,

    /// <summary>
    /// Other marketing media, such as in-app event artwork and product page headers.
    /// </summary>
    [EnumMember(Value = "CREATIVE_ASSETS")]
    CreativeAssets,

    /// <summary>
    /// Screenshots and app previews for product pages.
    /// </summary>
    [EnumMember(Value = "APP_SCREENSHOTS_AND_PREVIEWS")]
    AppScreenshotsAndPreviews
}
