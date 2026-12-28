using System.Text.Json.Serialization;
using Enjna.AppStoreConnectApi.Models.Enums;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes of a sample match request.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecentermatchmakingtestrequestinlinecreate/attributes-data.dictionary"/>
public sealed class GameCenterMatchmakingTestRequestInlineCreateAttributes
{
    /// <summary>
    /// The name of the match request, unique within the test. The results use it.
    /// </summary>
    [JsonPropertyName("requestName")]
    public string? RequestName { get; set; }

    /// <summary>
    /// How long the match request has been in the queue, in seconds.
    /// </summary>
    [JsonPropertyName("secondsInQueue")]
    public int? SecondsInQueue { get; set; }

    /// <summary>
    /// The language and region of the player who starts the match request. The default is
    /// <c>EN-US</c>.
    /// </summary>
    [JsonPropertyName("locale")]
    public GameCenterMatchmakingLocale? Locale { get; set; }

    /// <summary>
    /// Where the match request comes from. The default is <c>0, 0</c>.
    /// </summary>
    [JsonPropertyName("location")]
    public GameCenterMatchmakingLocation? Location { get; set; }

    /// <summary>
    /// The smallest number of players in the match. The default is <c>2</c>.
    /// </summary>
    [JsonPropertyName("minPlayers")]
    public int? MinPlayers { get; set; }

    /// <summary>
    /// The largest number of players in the match. The default is <c>16</c>.
    /// </summary>
    [JsonPropertyName("maxPlayers")]
    public int? MaxPlayers { get; set; }

    /// <summary>
    /// The number of players the match request brings, including the one who starts it.
    /// </summary>
    [JsonPropertyName("playerCount")]
    public int? PlayerCount { get; set; }

    /// <summary>
    /// The bundle ID of the game the match request comes from.
    /// </summary>
    [JsonPropertyName("bundleId")]
    public string? BundleId { get; set; }

    /// <summary>
    /// The platform of the game.
    /// </summary>
    [JsonPropertyName("platform")]
    public Platform? Platform { get; set; }

    /// <summary>
    /// The version of the game.
    /// </summary>
    [JsonPropertyName("appVersion")]
    public string? AppVersion { get; set; }
}
