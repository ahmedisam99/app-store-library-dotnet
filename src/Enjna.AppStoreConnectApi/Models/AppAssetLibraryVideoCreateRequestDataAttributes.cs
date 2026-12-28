using System.Text.Json.Serialization;
using Enjna.AppStoreConnectApi.Models.Enums;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes of the request body that reserves an App Asset Library Videos resource before you
/// upload the video file.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appassetlibraryvideocreaterequest/data-data.dictionary/attributes-data.dictionary"/>
public sealed class AppAssetLibraryVideoCreateRequestDataAttributes
{
    /// <summary>
    /// The name of the video file you are about to upload, including its extension. This attribute
    /// is required.
    /// </summary>
    [JsonPropertyName("fileName")]
    public required string FileName { get; set; }

    /// <summary>
    /// The size of the video file, in bytes. The commit fails if App Store Connect received a
    /// different number of bytes. This attribute is required.
    /// </summary>
    [JsonPropertyName("fileSize")]
    public required long FileSize { get; set; }

    /// <summary>
    /// What the video is for. It can't change afterwards, so check that the placement types you
    /// want accept it, in
    /// <see cref="AppAssetLibraryRefDatumAttributesPlacementTypes.AcceptsAssetCategories"/>. This
    /// attribute is required.
    /// </summary>
    [JsonPropertyName("category")]
    public required AppAssetLibraryAssetCategory Category { get; set; }

    /// <summary>
    /// The timecode of the frame that represents the video before it plays, such as
    /// <c>00:00:03:00</c>. Pick one inside the video's duration.
    /// </summary>
    [JsonPropertyName("previewFrameTimeCode")]
    public string? PreviewFrameTimeCode { get; set; }

    /// <summary>
    /// Your own name for the video, which helps you find it in the library.
    /// </summary>
    [JsonPropertyName("referenceName")]
    public string? ReferenceName { get; set; }
}
