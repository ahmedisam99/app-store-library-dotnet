using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The relationships of the request body that tests a Game Center matchmaking rule set.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecentermatchmakingrulesettestcreaterequest/data-data.dictionary/relationships-data.dictionary"/>
public sealed class GameCenterMatchmakingRuleSetTestCreateRequestDataRelationships
{
    /// <summary>
    /// The rule set to test, of type <c>gameCenterMatchmakingRuleSets</c>. This relationship is
    /// required.
    /// </summary>
    [JsonPropertyName("matchmakingRuleSet")]
    public required RelationshipDeclaration MatchmakingRuleSet { get; set; }

    /// <summary>
    /// The sample match requests, of type <c>gameCenterMatchmakingTestRequests</c>. Point at the
    /// IDs you gave them in the request's <c>included</c> array. This relationship is required.
    /// </summary>
    [JsonPropertyName("matchmakingRequests")]
    public required RelationshipDeclarationList MatchmakingRequests { get; set; }
}
