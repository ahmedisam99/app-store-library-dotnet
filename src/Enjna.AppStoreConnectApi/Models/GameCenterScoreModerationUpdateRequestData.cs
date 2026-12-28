using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data element of the request body that changes a score.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecenterscoremoderationupdaterequest/data-data.dictionary"/>
public sealed class GameCenterScoreModerationUpdateRequestData
{
    /// <summary>
    /// The resource type. The value is always <c>gameCenterScoreModerations</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "gameCenterScoreModerations";

    /// <summary>
    /// The opaque resource ID of the score to change. This member is required.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id { get; set; }

    /// <summary>
    /// The attributes to change.
    /// </summary>
    [JsonPropertyName("attributes")]
    public GameCenterScoreModerationUpdateRequestDataAttributes? Attributes { get; set; }
}
