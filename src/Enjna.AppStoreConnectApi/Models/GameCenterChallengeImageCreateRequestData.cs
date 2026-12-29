using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data element of the request body that reserves a Game Center challenge image.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecenterchallengeimagecreaterequest/data-data.dictionary"/>
public sealed class GameCenterChallengeImageCreateRequestData
{
    /// <summary>
    /// The resource type. The value is always <c>gameCenterChallengeImages</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "gameCenterChallengeImages";

    /// <summary>
    /// The attributes that describe the Game Center challenge image to reserve. This member is
    /// required.
    /// </summary>
    [JsonPropertyName("attributes")]
    public required GameCenterChallengeImageCreateRequestDataAttributes Attributes { get; set; }

    /// <summary>
    /// The relationships to other resources that you set with this request. This member is
    /// required.
    /// </summary>
    [JsonPropertyName("relationships")]
    public required GameCenterChallengeImageCreateRequestDataRelationships Relationships { get; set; }
}
