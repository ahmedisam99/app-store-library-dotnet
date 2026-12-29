using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data element of the request body that changes a Game Center matchmaking rule set.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecentermatchmakingrulesetupdaterequest/data-data.dictionary"/>
public sealed class GameCenterMatchmakingRuleSetUpdateRequestData
{
    /// <summary>
    /// The resource type. The value is always <c>gameCenterMatchmakingRuleSets</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "gameCenterMatchmakingRuleSets";

    /// <summary>
    /// The opaque resource ID of the Game Center matchmaking rule set to change. This member is
    /// required.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id { get; set; }

    /// <summary>
    /// The attributes to change. Leave an attribute unset to keep its current value.
    /// </summary>
    [JsonPropertyName("attributes")]
    public GameCenterMatchmakingRuleSetUpdateRequestDataAttributes? Attributes { get; set; }
}
