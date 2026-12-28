using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// A range of frame rates a video can have.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appassetlibraryrefdatum/attributes-data.dictionary/videospecs-data.dictionary/framerates-data.dictionary"/>
public sealed class AppAssetLibraryRefDatumAttributesVideoSpecsFrameRates
{
    /// <summary>
    /// The lowest frame rate, in frames per second.
    /// </summary>
    [JsonPropertyName("minFps")]
    public int? MinFps { get; set; }

    /// <summary>
    /// The highest frame rate, in frames per second.
    /// </summary>
    [JsonPropertyName("maxFps")]
    public int? MaxFps { get; set; }
}
