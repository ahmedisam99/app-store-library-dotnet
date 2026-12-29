using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data element of the request body that creates a Game Center matchmaking rule set.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecentermatchmakingrulesetcreaterequest/data-data.dictionary"/>
public sealed class GameCenterMatchmakingRuleSetCreateRequestData
{
    /// <summary>
    /// The resource type. The value is always <c>gameCenterMatchmakingRuleSets</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "gameCenterMatchmakingRuleSets";

    /// <summary>
    /// The attributes that describe the Game Center matchmaking rule set to create. This member is
    /// required.
    /// </summary>
    [JsonPropertyName("attributes")]
    public required GameCenterMatchmakingRuleSetCreateRequestDataAttributes Attributes { get; set; }
}
