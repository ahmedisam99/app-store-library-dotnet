using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The coordinates of the place of an advanced App Clip experience.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appclipadvancedexperience/attributes-data.dictionary/place-data.dictionary/displaypoint-data.dictionary/coordinates-data.dictionary"/>
public sealed class AppClipAdvancedExperienceAttributesPlaceDisplayPointCoordinates
{
    /// <summary>
    /// The latitude, in degrees.
    /// </summary>
    [JsonPropertyName("latitude")]
    public double? Latitude { get; set; }

    /// <summary>
    /// The longitude, in degrees.
    /// </summary>
    [JsonPropertyName("longitude")]
    public double? Longitude { get; set; }
}
