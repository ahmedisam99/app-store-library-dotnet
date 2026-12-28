using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data element of the request body that creates a Game Center group.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecentergroupcreaterequest/data-data.dictionary"/>
public sealed class GameCenterGroupCreateRequestData
{
    /// <summary>
    /// The resource type. The value is always <c>gameCenterGroups</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "gameCenterGroups";

    /// <summary>
    /// The attributes that describe the Game Center group to create.
    /// </summary>
    [JsonPropertyName("attributes")]
    public GameCenterGroupCreateRequestDataAttributes? Attributes { get; set; }
}
