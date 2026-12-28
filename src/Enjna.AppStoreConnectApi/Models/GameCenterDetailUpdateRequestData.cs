using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data element of the request body that changes a Game Center detail.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecenterdetailupdaterequest/data-data.dictionary"/>
public sealed class GameCenterDetailUpdateRequestData
{
    /// <summary>
    /// The resource type. The value is always <c>gameCenterDetails</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "gameCenterDetails";

    /// <summary>
    /// The opaque resource ID of the Game Center detail to change. This member is required.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id { get; set; }

    /// <summary>
    /// The relationships to change. Leave one out to keep it as it is.
    /// </summary>
    [JsonPropertyName("relationships")]
    public GameCenterDetailUpdateRequestDataRelationships? Relationships { get; set; }
}
