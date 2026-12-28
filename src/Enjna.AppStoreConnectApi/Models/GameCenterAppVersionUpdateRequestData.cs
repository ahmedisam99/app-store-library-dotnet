using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data element of the request body that changes a Game Center app version.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecenterappversionupdaterequest/data-data.dictionary"/>
public sealed class GameCenterAppVersionUpdateRequestData
{
    /// <summary>
    /// The resource type. The value is always <c>gameCenterAppVersions</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "gameCenterAppVersions";

    /// <summary>
    /// The opaque resource ID of the Game Center app version to change. This member is required.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id { get; set; }

    /// <summary>
    /// The attributes to change.
    /// </summary>
    [JsonPropertyName("attributes")]
    public GameCenterAppVersionUpdateRequestDataAttributes? Attributes { get; set; }
}
