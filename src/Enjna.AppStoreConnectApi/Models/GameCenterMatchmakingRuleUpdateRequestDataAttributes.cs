using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes of the request body that changes a Game Center matchmaking rule.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecentermatchmakingruleupdaterequest/data-data.dictionary/attributes-data.dictionary"/>
public sealed class GameCenterMatchmakingRuleUpdateRequestDataAttributes : AttributeChangeSet
{
    /// <summary>
    /// What the rule does, in your own words.
    /// </summary>
    [JsonPropertyName("description")]
    public string? Description { get => Get<string?>(); set => Set(value); }

    /// <summary>
    /// The expression Game Center evaluates against match requests, such as
    /// <c>requests[0].properties.theme == requests[1].properties.theme</c>.
    /// </summary>
    [JsonPropertyName("expression")]
    public string? Expression { get => Get<string?>(); set => Set(value); }

    /// <summary>
    /// How much the rule counts, for a <c>DISTANCE</c> or <c>MATCH</c> rule.
    /// </summary>
    /// <remarks>
    /// Assigning <c>null</c> sends an explicit <c>null</c>, which asks Apple to clear the stored
    /// value. Leave the property unassigned to keep it.
    /// </remarks>
    [JsonPropertyName("weight")]
    public double? Weight { get => Get<double?>(); set => Set(value); }
}
