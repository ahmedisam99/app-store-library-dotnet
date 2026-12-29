using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes of the request body that creates a Game Center matchmaking rule set.
/// </summary>
/// <remarks>
/// A match request can ask for a narrower range of players than the rule set allows. If it asks for
/// a wider one, Game Center uses the rule set's range. If the two don't overlap, the request never
/// finds players.
/// </remarks>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecentermatchmakingrulesetcreaterequest/data-data.dictionary/attributes-data.dictionary"/>
public sealed class GameCenterMatchmakingRuleSetCreateRequestDataAttributes
{
    /// <summary>
    /// The name of the rule set, unique within your development team. This attribute is required.
    /// </summary>
    [JsonPropertyName("referenceName")]
    public required string ReferenceName { get; set; }

    /// <summary>
    /// The version of the expression language the rules use, which is always <c>1</c>. This
    /// attribute is required.
    /// </summary>
    [JsonPropertyName("ruleLanguageVersion")]
    public required int RuleLanguageVersion { get; set; }

    /// <summary>
    /// The smallest number of players in a match. This attribute is required.
    /// </summary>
    [JsonPropertyName("minPlayers")]
    public required int MinPlayers { get; set; }

    /// <summary>
    /// The largest number of players in a match. This attribute is required.
    /// </summary>
    [JsonPropertyName("maxPlayers")]
    public required int MaxPlayers { get; set; }
}
