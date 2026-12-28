using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data element of the request body that creates a Game Center matchmaking rule.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecentermatchmakingrulecreaterequest/data-data.dictionary"/>
public sealed class GameCenterMatchmakingRuleCreateRequestData
{
    /// <summary>
    /// The resource type. The value is always <c>gameCenterMatchmakingRules</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "gameCenterMatchmakingRules";

    /// <summary>
    /// The attributes that describe the Game Center matchmaking rule to create. This member is
    /// required.
    /// </summary>
    [JsonPropertyName("attributes")]
    public required GameCenterMatchmakingRuleCreateRequestDataAttributes Attributes { get; set; }

    /// <summary>
    /// The relationships to other resources that you set with this request. This member is
    /// required.
    /// </summary>
    [JsonPropertyName("relationships")]
    public required GameCenterMatchmakingRuleCreateRequestDataRelationships Relationships { get; set; }
}
