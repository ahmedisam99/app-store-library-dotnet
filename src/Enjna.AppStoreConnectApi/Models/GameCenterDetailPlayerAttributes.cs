using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes that describe a Game Center Detail Players resource.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecenterdetailplayer/attributes-data.dictionary"/>
public sealed class GameCenterDetailPlayerAttributes
{
    /// <summary>
    /// The nickname of the player.
    /// </summary>
    [JsonPropertyName("nickname")]
    public string? Nickname { get; set; }

    /// <summary>
    /// Whether the player is blocked from playing the game.
    /// </summary>
    [JsonPropertyName("blocked")]
    public bool? Blocked { get; set; }

    /// <summary>
    /// The bundle ID of the game.
    /// </summary>
    [JsonPropertyName("bundleId")]
    public string? BundleId { get; set; }
}
