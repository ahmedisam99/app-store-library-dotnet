using System.Text.Json.Serialization;
using Enjna.AppStoreConnectApi.Models.Enums;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The requirements of one kind of video file.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appassetlibraryrefdatum/attributes-data.dictionary/videospecs-data.dictionary"/>
public sealed class AppAssetLibraryRefDatumAttributesVideoSpecs
{
    /// <summary>
    /// The ID of the specification, which App Store Connect reports as the <c>specId</c> of a video
    /// that matches it.
    /// </summary>
    [JsonPropertyName("specId")]
    public string? SpecId { get; set; }

    /// <summary>
    /// A short name for the specification, such as <c>v886x1920f23~30t15~30u1</c>.
    /// </summary>
    [JsonPropertyName("shortName")]
    public string? ShortName { get; set; }

    /// <summary>
    /// The width and height the video can have.
    /// </summary>
    [JsonPropertyName("dimensions")]
    public AppAssetLibraryRefDatumAttributesVideoSpecsDimensions? Dimensions { get; set; }

    /// <summary>
    /// The aspect ratio of the video, such as <c>6:13</c>.
    /// </summary>
    [JsonPropertyName("aspectRatio")]
    public string? AspectRatio { get; set; }

    /// <summary>
    /// Every placement type that accepts the specification.
    /// </summary>
    [JsonPropertyName("compatiblePlacementTypes")]
    public AppAssetLibraryPlacementType[]? CompatiblePlacementTypes { get; set; }

    /// <summary>
    /// The frame rates the video can have.
    /// </summary>
    [JsonPropertyName("frameRates")]
    public AppAssetLibraryRefDatumAttributesVideoSpecsFrameRates[]? FrameRates { get; set; }

    /// <summary>
    /// How long the video can be.
    /// </summary>
    [JsonPropertyName("duration")]
    public AppAssetLibraryRefDatumAttributesVideoSpecsDuration? Duration { get; set; }

    /// <summary>
    /// A Boolean value that indicates whether the video needs an audio track.
    /// </summary>
    [JsonPropertyName("audioRequired")]
    public bool? AudioRequired { get; set; }

    /// <summary>
    /// The file extensions to choose from, such as <c>.mp4</c>.
    /// </summary>
    [JsonPropertyName("fileExtensions")]
    public string[]? FileExtensions { get; set; }

    /// <summary>
    /// The largest the file can be, in bytes.
    /// </summary>
    [JsonPropertyName("maxFileSize")]
    public long? MaxFileSize { get; set; }

    /// <summary>
    /// The MIME types to choose from, such as <c>video/mp4</c>.
    /// </summary>
    [JsonPropertyName("mimeTypes")]
    public string[]? MimeTypes { get; set; }

    /// <summary>
    /// A Boolean value that indicates whether one file at this specification satisfies several
    /// placement types.
    /// </summary>
    [JsonPropertyName("universalAsset")]
    public bool? UniversalAsset { get; set; }
}
