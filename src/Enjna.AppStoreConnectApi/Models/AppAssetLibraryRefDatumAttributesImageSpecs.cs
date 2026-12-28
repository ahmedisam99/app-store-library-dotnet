using System.Text.Json.Serialization;
using Enjna.AppStoreConnectApi.Models.Enums;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The requirements of one kind of image file.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appassetlibraryrefdatum/attributes-data.dictionary/imagespecs-data.dictionary"/>
public sealed class AppAssetLibraryRefDatumAttributesImageSpecs
{
    /// <summary>
    /// The ID of the specification, which App Store Connect reports as the <c>specId</c> of an
    /// image that matches it.
    /// </summary>
    [JsonPropertyName("specId")]
    public string? SpecId { get; set; }

    /// <summary>
    /// A short name for the specification, such as <c>i1290x2796a0</c>.
    /// </summary>
    [JsonPropertyName("shortName")]
    public string? ShortName { get; set; }

    /// <summary>
    /// The width and height the image can have.
    /// </summary>
    [JsonPropertyName("dimensions")]
    public AppAssetLibraryRefDatumAttributesImageSpecsDimensions? Dimensions { get; set; }

    /// <summary>
    /// The aspect ratio of the image, such as <c>6:13</c>.
    /// </summary>
    [JsonPropertyName("aspectRatio")]
    public string? AspectRatio { get; set; }

    /// <summary>
    /// Every placement type that accepts the specification.
    /// </summary>
    [JsonPropertyName("compatiblePlacementTypes")]
    public AppAssetLibraryPlacementType[]? CompatiblePlacementTypes { get; set; }

    /// <summary>
    /// A Boolean value that indicates whether the image can have an alpha channel.
    /// </summary>
    [JsonPropertyName("alphaAllowed")]
    public bool? AlphaAllowed { get; set; }

    /// <summary>
    /// The file extensions to choose from, such as <c>.png</c>.
    /// </summary>
    [JsonPropertyName("fileExtensions")]
    public string[]? FileExtensions { get; set; }

    /// <summary>
    /// The largest the file can be, in bytes.
    /// </summary>
    [JsonPropertyName("maxFileSize")]
    public long? MaxFileSize { get; set; }

    /// <summary>
    /// The MIME types to choose from, such as <c>image/png</c>.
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
