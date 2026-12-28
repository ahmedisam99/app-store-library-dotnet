using System.Text.Json.Serialization;
using Enjna.AppStoreConnectApi.Models.Enums;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes that describe a Game Center Activity Versions resource.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecenteractivityversion/attributes-data.dictionary"/>
public sealed class GameCenterActivityVersionAttributes
{
    /// <summary>
    /// The number of this version.
    /// </summary>
    [JsonPropertyName("version")]
    public int? Version { get; set; }

    /// <summary>
    /// Where the version sits on its way through App Review and into the game.
    /// </summary>
    [JsonPropertyName("state")]
    public GameCenterVersionState? State { get; set; }

    /// <summary>
    /// The web page that invites players whose system is older than iOS 26, macOS 26, or tvOS 26.
    /// </summary>
    [JsonPropertyName("fallbackUrl")]
    public string? FallbackUrl { get; set; }
}
