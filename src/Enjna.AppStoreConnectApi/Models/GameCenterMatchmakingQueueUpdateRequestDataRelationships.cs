using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The relationships of the request body that changes a Game Center matchmaking queue.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecentermatchmakingqueueupdaterequest/data-data.dictionary/relationships-data.dictionary"/>
public sealed class GameCenterMatchmakingQueueUpdateRequestDataRelationships
{
    /// <summary>
    /// The rule set the queue applies, of type <c>gameCenterMatchmakingRuleSets</c>.
    /// </summary>
    [JsonPropertyName("ruleSet")]
    public RelationshipDeclaration? RuleSet { get; set; }

    /// <summary>
    /// A rule set to try out on the live match requests of the queue, of type
    /// <c>gameCenterMatchmakingRuleSets</c>. Game Center runs the requests through it as well,
    /// without returning its matches, so you can compare the metrics of the two. To stop, send a
    /// <see cref="RelationshipDeclaration"/> whose <see cref="RelationshipDeclaration.Data"/> is
    /// <c>null</c>.
    /// </summary>
    [JsonPropertyName("experimentRuleSet")]
    public RelationshipDeclaration? ExperimentRuleSet { get; set; }
}
