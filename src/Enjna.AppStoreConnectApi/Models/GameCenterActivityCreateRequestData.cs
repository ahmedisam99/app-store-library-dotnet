using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data element of the request body that creates a Game Center activity.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecenteractivitycreaterequest/data-data.dictionary"/>
public sealed class GameCenterActivityCreateRequestData
{
    /// <summary>
    /// The resource type. The value is always <c>gameCenterActivities</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "gameCenterActivities";

    /// <summary>
    /// The attributes that describe the Game Center activity to create. This member is required.
    /// </summary>
    [JsonPropertyName("attributes")]
    public required GameCenterActivityCreateRequestDataAttributes Attributes { get; set; }

    /// <summary>
    /// The relationships to other resources that you set with this request. This member is
    /// required.
    /// </summary>
    [JsonPropertyName("relationships")]
    public required GameCenterActivityCreateRequestDataRelationships Relationships { get; set; }
}
