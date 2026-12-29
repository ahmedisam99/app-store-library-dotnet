using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// A property of a game or a player that matchmaking rules can compare, such as a skill level.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/property"/>
public sealed class GameCenterMatchmakingProperty
{
    /// <summary>
    /// The name of the property.
    /// </summary>
    [JsonPropertyName("key")]
    public string? Key { get; set; }

    /// <summary>
    /// The value of the property.
    /// </summary>
    [JsonPropertyName("value")]
    public string? Value { get; set; }
}
