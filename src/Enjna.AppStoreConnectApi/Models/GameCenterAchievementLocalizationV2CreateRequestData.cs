using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data element of the request body that creates a Game Center achievement localization.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecenterachievementlocalizationv2createrequest/data-data.dictionary"/>
public sealed class GameCenterAchievementLocalizationV2CreateRequestData
{
    /// <summary>
    /// The resource type. The value is always <c>gameCenterAchievementLocalizations</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "gameCenterAchievementLocalizations";

    /// <summary>
    /// The attributes that describe the Game Center achievement localization to create. This member
    /// is required.
    /// </summary>
    [JsonPropertyName("attributes")]
    public required GameCenterAchievementLocalizationV2CreateRequestDataAttributes Attributes { get; set; }

    /// <summary>
    /// The relationships to other resources that you set with this request. This member is
    /// required.
    /// </summary>
    [JsonPropertyName("relationships")]
    public required GameCenterAchievementLocalizationV2CreateRequestDataRelationships Relationships { get; set; }
}
