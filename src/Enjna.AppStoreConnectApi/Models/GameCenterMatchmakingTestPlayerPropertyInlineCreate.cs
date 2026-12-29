using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// A player in a sample match request, sent in the <c>included</c> array of the request that tests
/// a rule set, so that the match request can point at it. Give it an ID of your own, such as
/// <c>${player1}</c>, and reference that ID from the match request.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecentermatchmakingtestplayerpropertyinlinecreate"/>
public sealed class GameCenterMatchmakingTestPlayerPropertyInlineCreate : IGameCenterMatchmakingRuleSetTestCreateRequestIncludedResource
{
    /// <summary>
    /// The resource type. The value is always <c>gameCenterMatchmakingTestPlayerProperties</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "gameCenterMatchmakingTestPlayerProperties";

    /// <summary>
    /// The ID that the <c>matchmakingPlayerProperties</c> relationship of a sample match request
    /// uses to refer to this player.
    /// </summary>
    [JsonPropertyName("id")]
    public string? Id { get; set; }

    /// <summary>
    /// The attributes that describe the player.
    /// </summary>
    [JsonPropertyName("attributes")]
    public GameCenterMatchmakingTestPlayerPropertyInlineCreateAttributes? Attributes { get; set; }
}
