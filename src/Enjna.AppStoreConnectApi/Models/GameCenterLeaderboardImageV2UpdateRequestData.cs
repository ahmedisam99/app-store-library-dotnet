using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data element of the request body that commits a Game Center leaderboard image.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecenterleaderboardimagev2updaterequest/data-data.dictionary"/>
public sealed class GameCenterLeaderboardImageV2UpdateRequestData
{
    /// <summary>
    /// The resource type. The value is always <c>gameCenterLeaderboardImages</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "gameCenterLeaderboardImages";

    /// <summary>
    /// The opaque resource ID of the Game Center leaderboard image to commit. This member is
    /// required.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id { get; set; }

    /// <summary>
    /// The attributes to change.
    /// </summary>
    [JsonPropertyName("attributes")]
    public GameCenterLeaderboardImageV2UpdateRequestDataAttributes? Attributes { get; set; }
}
