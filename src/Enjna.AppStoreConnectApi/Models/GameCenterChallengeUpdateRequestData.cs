using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data element of the request body that changes a Game Center challenge.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecenterchallengeupdaterequest/data-data.dictionary"/>
public sealed class GameCenterChallengeUpdateRequestData
{
    /// <summary>
    /// The resource type. The value is always <c>gameCenterChallenges</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "gameCenterChallenges";

    /// <summary>
    /// The opaque resource ID of the Game Center challenge to change. This member is required.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id { get; set; }

    /// <summary>
    /// The attributes to change. Leave an attribute unset to keep its current value.
    /// </summary>
    [JsonPropertyName("attributes")]
    public GameCenterChallengeUpdateRequestDataAttributes? Attributes { get; set; }

    /// <summary>
    /// The relationships to change. Leave one out to keep it as it is.
    /// </summary>
    [JsonPropertyName("relationships")]
    public GameCenterChallengeUpdateRequestDataRelationships? Relationships { get; set; }
}
