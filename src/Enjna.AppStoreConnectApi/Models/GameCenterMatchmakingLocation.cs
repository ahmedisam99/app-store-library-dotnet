using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// A place on Earth.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/location"/>
public sealed class GameCenterMatchmakingLocation
{
    /// <summary>
    /// The latitude of the place.
    /// </summary>
    [JsonPropertyName("latitude")]
    public double? Latitude { get; set; }

    /// <summary>
    /// The longitude of the place.
    /// </summary>
    [JsonPropertyName("longitude")]
    public double? Longitude { get; set; }
}
