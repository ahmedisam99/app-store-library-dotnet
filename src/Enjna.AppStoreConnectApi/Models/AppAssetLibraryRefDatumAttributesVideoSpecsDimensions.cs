using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The width and height a video can have. For an app preview, the smallest and largest are the
/// same.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appassetlibraryrefdatum/attributes-data.dictionary/videospecs-data.dictionary/dimensions-data.dictionary"/>
public sealed class AppAssetLibraryRefDatumAttributesVideoSpecsDimensions
{
    /// <summary>
    /// The smallest width, in pixels.
    /// </summary>
    [JsonPropertyName("minWidth")]
    public int? MinWidth { get; set; }

    /// <summary>
    /// The largest width, in pixels.
    /// </summary>
    [JsonPropertyName("maxWidth")]
    public int? MaxWidth { get; set; }

    /// <summary>
    /// The smallest height, in pixels.
    /// </summary>
    [JsonPropertyName("minHeight")]
    public int? MinHeight { get; set; }

    /// <summary>
    /// The largest height, in pixels.
    /// </summary>
    [JsonPropertyName("maxHeight")]
    public int? MaxHeight { get; set; }
}
