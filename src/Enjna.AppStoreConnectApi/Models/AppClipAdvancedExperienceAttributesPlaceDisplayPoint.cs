using System.Text.Json.Serialization;
using Enjna.AppStoreConnectApi.Models.Enums;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The point of the place of an advanced App Clip experience on the map.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appclipadvancedexperience/attributes-data.dictionary/place-data.dictionary/displaypoint-data.dictionary"/>
public sealed class AppClipAdvancedExperienceAttributesPlaceDisplayPoint
{
    /// <summary>
    /// The coordinates of the point.
    /// </summary>
    [JsonPropertyName("coordinates")]
    public AppClipAdvancedExperienceAttributesPlaceDisplayPointCoordinates? Coordinates { get; set; }

    /// <summary>
    /// How you got the coordinates.
    /// </summary>
    [JsonPropertyName("source")]
    public AppClipAdvancedExperiencePlaceDisplayPointSource? Source { get; set; }
}
