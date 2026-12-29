using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The coordinates of the place of an advanced App Clip experience.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appclipadvancedexperienceupdaterequest/data-data.dictionary/attributes-data.dictionary/place-data.dictionary/displaypoint-data.dictionary/coordinates-data.dictionary"/>
public sealed class AppClipAdvancedExperienceUpdateRequestDataAttributesPlaceDisplayPointCoordinates
{
    /// <summary>
    /// The latitude, in degrees. This member is required.
    /// </summary>
    [JsonPropertyName("latitude")]
    public required double Latitude { get; set; }

    /// <summary>
    /// The longitude, in degrees. This member is required.
    /// </summary>
    [JsonPropertyName("longitude")]
    public required double Longitude { get; set; }
}
