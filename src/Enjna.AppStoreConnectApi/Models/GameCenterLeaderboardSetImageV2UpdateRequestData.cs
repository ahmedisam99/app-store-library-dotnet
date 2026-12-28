using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data element of the request body that commits a Game Center leaderboard set image.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecenterleaderboardsetimagev2updaterequest/data-data.dictionary"/>
public sealed class GameCenterLeaderboardSetImageV2UpdateRequestData
{
    /// <summary>
    /// The resource type. The value is always <c>gameCenterLeaderboardSetImages</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "gameCenterLeaderboardSetImages";

    /// <summary>
    /// The opaque resource ID of the Game Center leaderboard set image to commit. This member is
    /// required.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id { get; set; }

    /// <summary>
    /// The attributes to change.
    /// </summary>
    [JsonPropertyName("attributes")]
    public GameCenterLeaderboardSetImageV2UpdateRequestDataAttributes? Attributes { get; set; }
}
