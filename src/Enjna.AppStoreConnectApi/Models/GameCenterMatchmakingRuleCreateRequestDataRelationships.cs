using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The relationships of the request body that creates a Game Center matchmaking rule.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecentermatchmakingrulecreaterequest/data-data.dictionary/relationships-data.dictionary"/>
public sealed class GameCenterMatchmakingRuleCreateRequestDataRelationships
{
    /// <summary>
    /// The rule set the rule belongs to, of type <c>gameCenterMatchmakingRuleSets</c>. This
    /// relationship is required.
    /// </summary>
    [JsonPropertyName("ruleSet")]
    public required RelationshipDeclaration RuleSet { get; set; }
}
