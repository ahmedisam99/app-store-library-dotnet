using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// A sample match request, sent in the <c>included</c> array of the request that tests a rule set,
/// so that its <c>matchmakingRequests</c> relationship can point at it. Give it an ID of your own,
/// such as <c>${request1}</c>, and reference that ID from the relationship.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecentermatchmakingtestrequestinlinecreate"/>
public sealed class GameCenterMatchmakingTestRequestInlineCreate : IGameCenterMatchmakingRuleSetTestCreateRequestIncludedResource
{
    /// <summary>
    /// The resource type. The value is always <c>gameCenterMatchmakingTestRequests</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "gameCenterMatchmakingTestRequests";

    /// <summary>
    /// The ID that the <c>matchmakingRequests</c> relationship uses to refer to this request.
    /// </summary>
    [JsonPropertyName("id")]
    public string? Id { get; set; }

    /// <summary>
    /// The attributes that describe the match request.
    /// </summary>
    [JsonPropertyName("attributes")]
    public GameCenterMatchmakingTestRequestInlineCreateAttributes? Attributes { get; set; }

    /// <summary>
    /// The players the match request brings.
    /// </summary>
    [JsonPropertyName("relationships")]
    public GameCenterMatchmakingTestRequestInlineCreateRelationships? Relationships { get; set; }
}
