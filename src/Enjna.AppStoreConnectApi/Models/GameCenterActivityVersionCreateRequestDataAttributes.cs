using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes of the request body that creates a Game Center activity version.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecenteractivityversioncreaterequest/data-data.dictionary/attributes-data.dictionary"/>
public sealed class GameCenterActivityVersionCreateRequestDataAttributes
{
    /// <summary>
    /// The web page that invites players whose system is older than iOS 26, macOS 26, or tvOS 26.
    /// </summary>
    [JsonPropertyName("fallbackUrl")]
    public string? FallbackUrl { get; set; }
}
