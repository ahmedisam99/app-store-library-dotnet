using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes that describe a Game Center Details resource.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecenterdetail/attributes-data.dictionary"/>
public sealed class GameCenterDetailAttributes
{
    /// <summary>
    /// Whether the game is an Apple Arcade game.
    /// </summary>
    [JsonPropertyName("arcadeEnabled")]
    public bool? ArcadeEnabled { get; set; }
}
