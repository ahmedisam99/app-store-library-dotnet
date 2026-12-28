using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data element of the request body that commits a Game Center achievement image.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecenterachievementimagev2updaterequest/data-data.dictionary"/>
public sealed class GameCenterAchievementImageV2UpdateRequestData
{
    /// <summary>
    /// The resource type. The value is always <c>gameCenterAchievementImages</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "gameCenterAchievementImages";

    /// <summary>
    /// The opaque resource ID of the Game Center achievement image to commit. This member is
    /// required.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id { get; set; }

    /// <summary>
    /// The attributes to change.
    /// </summary>
    [JsonPropertyName("attributes")]
    public GameCenterAchievementImageV2UpdateRequestDataAttributes? Attributes { get; set; }
}
