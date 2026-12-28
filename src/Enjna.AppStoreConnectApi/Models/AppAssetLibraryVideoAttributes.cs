using System;
using System.Text.Json.Serialization;
using Enjna.AppStoreConnectApi.Models.Enums;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes that describe an App Asset Library Videos resource. Apple documents one type for
/// each <see cref="State"/>, and this class has the attributes of all of them.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appassetlibraryvideocommonattributes"/>
public sealed class AppAssetLibraryVideoAttributes
{
    /// <summary>
    /// What the video is for, which decides the placement types that accept it. You choose it when
    /// you reserve the video, and it can't change afterwards.
    /// </summary>
    [JsonPropertyName("category")]
    public AppAssetLibraryAssetCategory? Category { get; set; }

    /// <summary>
    /// When you reserved the video.
    /// </summary>
    [JsonPropertyName("createdDate")]
    public DateTimeOffset? CreatedDate { get; set; }

    /// <summary>
    /// When the video last changed.
    /// </summary>
    [JsonPropertyName("lastModifiedDate")]
    public DateTimeOffset? LastModifiedDate { get; set; }

    /// <summary>
    /// The name of the video file, including its extension.
    /// </summary>
    [JsonPropertyName("fileName")]
    public string? FileName { get; set; }

    /// <summary>
    /// The size of the video file, in bytes.
    /// </summary>
    [JsonPropertyName("fileSize")]
    public long? FileSize { get; set; }

    /// <summary>
    /// The image of the frame at <see cref="PreviewFrameTimeCode"/>, and how far App Store Connect
    /// got with generating it.
    /// </summary>
    [JsonPropertyName("previewFrameImage")]
    public PreviewFrameImage? PreviewFrameImage { get; set; }

    /// <summary>
    /// The timecode of the frame that represents the video before it plays, such as
    /// <c>00:00:03:00</c>. Changing it changes every placement of the video.
    /// </summary>
    [JsonPropertyName("previewFrameTimeCode")]
    public string? PreviewFrameTimeCode { get; set; }

    /// <summary>
    /// Your own name for the video, which helps you find it in the library.
    /// </summary>
    [JsonPropertyName("referenceName")]
    public string? ReferenceName { get; set; }

    /// <summary>
    /// The ID of the specification App Store Connect matched the file to, which is <c>null</c>
    /// until it finishes processing. Look it up in
    /// <see cref="AppAssetLibraryRefDatumAttributes.VideoSpecs"/> to confirm it's the one you
    /// intended, since it decides which placement groups accept the video.
    /// </summary>
    [JsonPropertyName("specId")]
    public string? SpecId { get; set; }

    /// <summary>
    /// How far the video got through its upload, its processing and App Review.
    /// </summary>
    [JsonPropertyName("state")]
    public AppAssetLibraryAssetState? State { get; set; }

    /// <summary>
    /// More about the current state, such as why processing failed.
    /// </summary>
    [JsonPropertyName("stateDetails")]
    public StateDetail[]? StateDetails { get; set; }

    /// <summary>
    /// The URL of the processed video, which is <c>null</c> until App Store Connect finishes with
    /// it.
    /// </summary>
    [JsonPropertyName("videoAsset")]
    public string? VideoAsset { get; set; }

    /// <summary>
    /// The parts to split the video file into, and the request to send each one with. Pass them to
    /// <see cref="AppStoreConnectAPIClient.UploadAssetAsync"/>. App Store Connect returns them when
    /// you reserve the video, and leaves them out once the file is processed. If processing fails, they
    /// can still be there.
    /// </summary>
    [JsonPropertyName("uploadOperations")]
    public UploadOperation[]? UploadOperations { get; set; }
}
