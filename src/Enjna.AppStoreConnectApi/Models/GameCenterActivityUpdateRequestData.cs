using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data element of the request body that changes a Game Center activity.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecenteractivityupdaterequest/data-data.dictionary"/>
public sealed class GameCenterActivityUpdateRequestData
{
    /// <summary>
    /// The resource type. The value is always <c>gameCenterActivities</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "gameCenterActivities";

    /// <summary>
    /// The opaque resource ID of the Game Center activity to change. This member is required.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id { get; set; }

    /// <summary>
    /// The attributes to change. Leave an attribute unset to keep its current value.
    /// </summary>
    [JsonPropertyName("attributes")]
    public GameCenterActivityUpdateRequestDataAttributes? Attributes { get; set; }
}
