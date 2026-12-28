using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The request body you use to test a Game Center matchmaking rule set with sample match requests.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecentermatchmakingrulesettestcreaterequest"/>
public sealed class GameCenterMatchmakingRuleSetTestCreateRequest
{
    /// <summary>
    /// The resource data. This member is required.
    /// </summary>
    [JsonPropertyName("data")]
    public required GameCenterMatchmakingRuleSetTestCreateRequestData Data { get; set; }

    /// <summary>
    /// The sample match requests, and the players in them.
    /// </summary>
    [JsonPropertyName("included")]
    public IGameCenterMatchmakingRuleSetTestCreateRequestIncludedResource[]? Included { get; set; }
}
