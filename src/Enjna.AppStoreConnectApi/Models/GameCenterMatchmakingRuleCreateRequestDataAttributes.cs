using System.Text.Json.Serialization;
using Enjna.AppStoreConnectApi.Models.Enums;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes of the request body that creates a Game Center matchmaking rule.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecentermatchmakingrulecreaterequest/data-data.dictionary/attributes-data.dictionary"/>
public sealed class GameCenterMatchmakingRuleCreateRequestDataAttributes
{
    /// <summary>
    /// The name of the rule, unique within its rule set. This attribute is required.
    /// </summary>
    [JsonPropertyName("referenceName")]
    public required string ReferenceName { get; set; }

    /// <summary>
    /// What the rule does, in your own words. This attribute is required.
    /// </summary>
    [JsonPropertyName("description")]
    public required string Description { get; set; }

    /// <summary>
    /// What the rule does, which decides what its expression returns. This attribute is required.
    /// </summary>
    [JsonPropertyName("type")]
    public required GameCenterMatchmakingRuleType Type { get; set; }

    /// <summary>
    /// The expression Game Center evaluates against match requests, such as
    /// <c>requests[0].properties.theme == requests[1].properties.theme</c>. This attribute is
    /// required.
    /// </summary>
    [JsonPropertyName("expression")]
    public required string Expression { get; set; }

    /// <summary>
    /// How much the rule counts, for a <c>DISTANCE</c> or <c>MATCH</c> rule.
    /// </summary>
    [JsonPropertyName("weight")]
    public double? Weight { get; set; }
}
