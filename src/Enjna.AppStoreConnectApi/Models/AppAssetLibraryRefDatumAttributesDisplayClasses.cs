using System.Text.Json.Serialization;
using Enjna.AppStoreConnectApi.Models.Enums;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The devices one display class covers.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appassetlibraryrefdatum/attributes-data.dictionary/displayclasses-data.dictionary"/>
public sealed class AppAssetLibraryRefDatumAttributesDisplayClasses
{
    /// <summary>
    /// The display class.
    /// </summary>
    [JsonPropertyName("displayClassId")]
    public AppAssetLibraryDisplayClass? DisplayClassId { get; set; }

    /// <summary>
    /// The kind of device.
    /// </summary>
    [JsonPropertyName("deviceFamily")]
    public DeviceFamily? DeviceFamily { get; set; }

    /// <summary>
    /// The screen sizes of the devices, such as <c>6.9</c>.
    /// </summary>
    [JsonPropertyName("screenDimensions")]
    public string[]? ScreenDimensions { get; set; }
}
