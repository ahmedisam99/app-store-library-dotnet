using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The shortest and longest a video can be.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appassetlibraryrefdatum/attributes-data.dictionary/videospecs-data.dictionary/duration-data.dictionary"/>
public sealed class AppAssetLibraryRefDatumAttributesVideoSpecsDuration
{
    /// <summary>
    /// The shortest duration, in ISO 8601 format, such as <c>PT15S</c>.
    /// </summary>
    [JsonPropertyName("min")]
    public string? Min { get; set; }

    /// <summary>
    /// The longest duration, in ISO 8601 format, such as <c>PT30S</c>.
    /// </summary>
    [JsonPropertyName("max")]
    public string? Max { get; set; }
}
