using System.Text.Json.Serialization;
using Enjna.AppStoreConnectApi.Models.Enums;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes that describe a Game Center Challenge Versions resource.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecenterchallengeversion/attributes-data.dictionary"/>
public sealed class GameCenterChallengeVersionAttributes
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
}
