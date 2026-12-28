using System.Text.Json.Serialization;
using Enjna.AppStoreConnectApi.Models.Enums;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes of the request body that reserves an App Asset Library Images resource before you
/// upload the image file.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appassetlibraryimagecreaterequest/data-data.dictionary/attributes-data.dictionary"/>
public sealed class AppAssetLibraryImageCreateRequestDataAttributes
{
    /// <summary>
    /// The name of the image file you are about to upload, including its extension. This attribute
    /// is required.
    /// </summary>
    [JsonPropertyName("fileName")]
    public required string FileName { get; set; }

    /// <summary>
    /// The size of the image file, in bytes. The commit fails if App Store Connect received a
    /// different number of bytes. This attribute is required.
    /// </summary>
    [JsonPropertyName("fileSize")]
    public required long FileSize { get; set; }

    /// <summary>
    /// What the image is for. It can't change afterwards, so check that the placement types you
    /// want accept it, in
    /// <see cref="AppAssetLibraryRefDatumAttributesPlacementTypes.AcceptsAssetCategories"/>. This
    /// attribute is required.
    /// </summary>
    [JsonPropertyName("category")]
    public required AppAssetLibraryAssetCategory Category { get; set; }

    /// <summary>
    /// Your own name for the image, which helps you find it in the library.
    /// </summary>
    [JsonPropertyName("referenceName")]
    public string? ReferenceName { get; set; }
}
