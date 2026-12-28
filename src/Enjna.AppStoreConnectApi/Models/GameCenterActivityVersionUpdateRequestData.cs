using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data element of the request body that changes a Game Center activity version.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecenteractivityversionupdaterequest/data-data.dictionary"/>
public sealed class GameCenterActivityVersionUpdateRequestData
{
    /// <summary>
    /// The resource type. The value is always <c>gameCenterActivityVersions</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "gameCenterActivityVersions";

    /// <summary>
    /// The opaque resource ID of the Game Center activity version to change. This member is
    /// required.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id { get; set; }

    /// <summary>
    /// The attributes to change.
    /// </summary>
    [JsonPropertyName("attributes")]
    public GameCenterActivityVersionUpdateRequestDataAttributes? Attributes { get; set; }
}
