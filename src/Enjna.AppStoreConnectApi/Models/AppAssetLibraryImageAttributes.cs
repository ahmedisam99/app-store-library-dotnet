using System;
using System.Text.Json.Serialization;
using Enjna.AppStoreConnectApi.Models.Enums;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes that describe an App Asset Library Images resource. Apple documents one type for
/// each <see cref="State"/>, and this class has the attributes of all of them.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appassetlibraryimagecommonattributes"/>
public sealed class AppAssetLibraryImageAttributes
{
    /// <summary>
    /// What the image is for, which decides the placement types that accept it. You choose it when
    /// you reserve the image, and it can't change afterwards.
    /// </summary>
    [JsonPropertyName("category")]
    public AppAssetLibraryAssetCategory? Category { get; set; }

    /// <summary>
    /// When you reserved the image.
    /// </summary>
    [JsonPropertyName("createdDate")]
    public DateTimeOffset? CreatedDate { get; set; }

    /// <summary>
    /// When the image last changed.
    /// </summary>
    [JsonPropertyName("lastModifiedDate")]
    public DateTimeOffset? LastModifiedDate { get; set; }

    /// <summary>
    /// The name of the image file, including its extension.
    /// </summary>
    [JsonPropertyName("fileName")]
    public string? FileName { get; set; }

    /// <summary>
    /// The size of the image file, in bytes.
    /// </summary>
    [JsonPropertyName("fileSize")]
    public long? FileSize { get; set; }

    /// <summary>
    /// The processed image, which is <c>null</c> until App Store Connect finishes with it.
    /// </summary>
    [JsonPropertyName("imageAsset")]
    public ImageAsset? ImageAsset { get; set; }

    /// <summary>
    /// Your own name for the image, which helps you find it in the library.
    /// </summary>
    [JsonPropertyName("referenceName")]
    public string? ReferenceName { get; set; }

    /// <summary>
    /// The ID of the specification App Store Connect matched the file to, which is <c>null</c>
    /// until it finishes processing. Look it up in
    /// <see cref="AppAssetLibraryRefDatumAttributes.ImageSpecs"/> to confirm it's the one you
    /// intended, since it decides which placement groups accept the image.
    /// </summary>
    [JsonPropertyName("specId")]
    public string? SpecId { get; set; }

    /// <summary>
    /// How far the image got through its upload, its processing and App Review.
    /// </summary>
    [JsonPropertyName("state")]
    public AppAssetLibraryAssetState? State { get; set; }

    /// <summary>
    /// More about the current state, such as why processing failed.
    /// </summary>
    [JsonPropertyName("stateDetails")]
    public StateDetail[]? StateDetails { get; set; }

    /// <summary>
    /// The parts to split the image file into, and the request to send each one with. Pass them to
    /// <see cref="AppStoreConnectAPIClient.UploadAssetAsync"/>. App Store Connect returns them when
    /// you reserve the image, and leaves them out once the file is processed. If processing fails, they
    /// can still be there.
    /// </summary>
    [JsonPropertyName("uploadOperations")]
    public UploadOperation[]? UploadOperations { get; set; }
}
