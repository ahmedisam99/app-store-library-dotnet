using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data element of the request body that reserves a Game Center activity image.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecenteractivityimagecreaterequest/data-data.dictionary"/>
public sealed class GameCenterActivityImageCreateRequestData
{
    /// <summary>
    /// The resource type. The value is always <c>gameCenterActivityImages</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "gameCenterActivityImages";

    /// <summary>
    /// The attributes that describe the Game Center activity image to reserve. This member is
    /// required.
    /// </summary>
    [JsonPropertyName("attributes")]
    public required GameCenterActivityImageCreateRequestDataAttributes Attributes { get; set; }

    /// <summary>
    /// The relationships to other resources that you set with this request. This member is
    /// required.
    /// </summary>
    [JsonPropertyName("relationships")]
    public required GameCenterActivityImageCreateRequestDataRelationships Relationships { get; set; }
}
