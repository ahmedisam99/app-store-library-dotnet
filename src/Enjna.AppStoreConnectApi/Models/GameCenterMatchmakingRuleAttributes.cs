using System.Text.Json.Serialization;
using Enjna.AppStoreConnectApi.Models.Enums;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes that describe a Game Center Matchmaking Rules resource.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecentermatchmakingrule/attributes-data.dictionary"/>
public sealed class GameCenterMatchmakingRuleAttributes
{
    /// <summary>
    /// The name of the rule, unique within its rule set.
    /// </summary>
    [JsonPropertyName("referenceName")]
    public string? ReferenceName { get; set; }

    /// <summary>
    /// What the rule does, in your own words.
    /// </summary>
    [JsonPropertyName("description")]
    public string? Description { get; set; }

    /// <summary>
    /// What the rule does, which decides what its expression returns.
    /// </summary>
    [JsonPropertyName("type")]
    public GameCenterMatchmakingRuleType? Type { get; set; }

    /// <summary>
    /// The expression Game Center evaluates against match requests, such as
    /// <c>requests[0].properties.theme == requests[1].properties.theme</c>.
    /// </summary>
    [JsonPropertyName("expression")]
    public string? Expression { get; set; }

    /// <summary>
    /// How much the rule counts, for a <c>DISTANCE</c> or <c>MATCH</c> rule.
    /// </summary>
    [JsonPropertyName("weight")]
    public double? Weight { get; set; }
}
