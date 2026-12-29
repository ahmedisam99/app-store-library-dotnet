using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data element of the request body that creates a Game Center activity version.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecenteractivityversioncreaterequest/data-data.dictionary"/>
public sealed class GameCenterActivityVersionCreateRequestData
{
    /// <summary>
    /// The resource type. The value is always <c>gameCenterActivityVersions</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "gameCenterActivityVersions";

    /// <summary>
    /// The attributes that describe the Game Center activity version to create.
    /// </summary>
    [JsonPropertyName("attributes")]
    public GameCenterActivityVersionCreateRequestDataAttributes? Attributes { get; set; }

    /// <summary>
    /// The relationships to other resources that you set with this request. This member is
    /// required.
    /// </summary>
    [JsonPropertyName("relationships")]
    public required GameCenterActivityVersionCreateRequestDataRelationships Relationships { get; set; }
}
