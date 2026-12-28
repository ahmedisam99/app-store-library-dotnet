using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data element of the request body that changes a Game Center achievement localization.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecenterachievementlocalizationv2updaterequest/data-data.dictionary"/>
public sealed class GameCenterAchievementLocalizationV2UpdateRequestData
{
    /// <summary>
    /// The resource type. The value is always <c>gameCenterAchievementLocalizations</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "gameCenterAchievementLocalizations";

    /// <summary>
    /// The opaque resource ID of the Game Center achievement localization to change. This member is
    /// required.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id { get; set; }

    /// <summary>
    /// The attributes to change. Leave an attribute unset to keep its current value.
    /// </summary>
    [JsonPropertyName("attributes")]
    public GameCenterAchievementLocalizationV2UpdateRequestDataAttributes? Attributes { get; set; }
}
