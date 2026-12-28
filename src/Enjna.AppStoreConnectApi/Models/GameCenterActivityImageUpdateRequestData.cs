using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data element of the request body that commits a Game Center activity image.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecenteractivityimageupdaterequest/data-data.dictionary"/>
public sealed class GameCenterActivityImageUpdateRequestData
{
    /// <summary>
    /// The resource type. The value is always <c>gameCenterActivityImages</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "gameCenterActivityImages";

    /// <summary>
    /// The opaque resource ID of the Game Center activity image to commit. This member is required.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id { get; set; }

    /// <summary>
    /// The attributes to change.
    /// </summary>
    [JsonPropertyName("attributes")]
    public GameCenterActivityImageUpdateRequestDataAttributes? Attributes { get; set; }
}
