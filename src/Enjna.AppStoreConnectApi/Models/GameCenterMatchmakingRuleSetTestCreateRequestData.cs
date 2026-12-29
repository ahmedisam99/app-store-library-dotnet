using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data element of the request body that tests a Game Center matchmaking rule set.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecentermatchmakingrulesettestcreaterequest/data-data.dictionary"/>
public sealed class GameCenterMatchmakingRuleSetTestCreateRequestData
{
    /// <summary>
    /// The resource type. The value is always <c>gameCenterMatchmakingRuleSetTests</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "gameCenterMatchmakingRuleSetTests";

    /// <summary>
    /// The relationships to other resources that you set with this request. This member is
    /// required.
    /// </summary>
    [JsonPropertyName("relationships")]
    public required GameCenterMatchmakingRuleSetTestCreateRequestDataRelationships Relationships { get; set; }
}
