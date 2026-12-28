using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes that describe a Game Center Matchmaking Rule Sets resource.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecentermatchmakingruleset/attributes-data.dictionary"/>
public sealed class GameCenterMatchmakingRuleSetAttributes
{
    /// <summary>
    /// The name of the rule set, unique within your development team.
    /// </summary>
    [JsonPropertyName("referenceName")]
    public string? ReferenceName { get; set; }

    /// <summary>
    /// The version of the expression language the rules use, which is always <c>1</c>.
    /// </summary>
    [JsonPropertyName("ruleLanguageVersion")]
    public int? RuleLanguageVersion { get; set; }

    /// <summary>
    /// The smallest number of players in a match.
    /// </summary>
    [JsonPropertyName("minPlayers")]
    public int? MinPlayers { get; set; }

    /// <summary>
    /// The largest number of players in a match.
    /// </summary>
    [JsonPropertyName("maxPlayers")]
    public int? MaxPlayers { get; set; }
}
