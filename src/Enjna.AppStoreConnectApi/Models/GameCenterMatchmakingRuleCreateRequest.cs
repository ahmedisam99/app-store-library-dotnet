using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The request body you use to create a Game Center matchmaking rule.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecentermatchmakingrulecreaterequest"/>
public sealed class GameCenterMatchmakingRuleCreateRequest
{
    /// <summary>
    /// The resource data. This member is required.
    /// </summary>
    [JsonPropertyName("data")]
    public required GameCenterMatchmakingRuleCreateRequestData Data { get; set; }
}
