using System.Text.Json.Serialization;
using Enjna.AppStoreConnectApi.Models.Enums;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The point of the place of an advanced App Clip experience on the map.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appclipadvancedexperienceupdaterequest/data-data.dictionary/attributes-data.dictionary/place-data.dictionary/displaypoint-data.dictionary"/>
public sealed class AppClipAdvancedExperienceUpdateRequestDataAttributesPlaceDisplayPoint
{
    /// <summary>
    /// The coordinates of the point. This member is required.
    /// </summary>
    [JsonPropertyName("coordinates")]
    public required AppClipAdvancedExperienceUpdateRequestDataAttributesPlaceDisplayPointCoordinates Coordinates { get; set; }

    /// <summary>
    /// How you got the coordinates.
    /// </summary>
    [JsonPropertyName("source")]
    public AppClipAdvancedExperiencePlaceDisplayPointSource? Source { get; set; }
}
