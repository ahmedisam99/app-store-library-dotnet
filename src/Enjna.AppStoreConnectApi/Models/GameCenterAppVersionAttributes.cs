using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes that describe a Game Center App Versions resource.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecenterappversion/attributes-data.dictionary"/>
public sealed class GameCenterAppVersionAttributes
{
    /// <summary>
    /// Whether Game Center is enabled for the version.
    /// </summary>
    [JsonPropertyName("enabled")]
    public bool? Enabled { get; set; }
}
