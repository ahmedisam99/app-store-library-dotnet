using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes of a version sent in the <c>included</c> array of the request that creates a Game
/// Center activity.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecenteractivityversioninlinecreate/attributes-data.dictionary"/>
public sealed class GameCenterActivityVersionInlineCreateAttributes
{
    /// <summary>
    /// The web page that invites players whose system is older than iOS 26, macOS 26, or tvOS 26.
    /// </summary>
    [JsonPropertyName("fallbackUrl")]
    public string? FallbackUrl { get; set; }
}
