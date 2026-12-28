using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data element of the request body that creates a Game Center achievement version.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecenterachievementversionv2createrequest/data-data.dictionary"/>
public sealed class GameCenterAchievementVersionV2CreateRequestData
{
    /// <summary>
    /// The resource type. The value is always <c>gameCenterAchievementVersions</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "gameCenterAchievementVersions";

    /// <summary>
    /// The relationships to other resources that you set with this request. This member is
    /// required.
    /// </summary>
    [JsonPropertyName("relationships")]
    public required GameCenterAchievementVersionV2CreateRequestDataRelationships Relationships { get; set; }
}
