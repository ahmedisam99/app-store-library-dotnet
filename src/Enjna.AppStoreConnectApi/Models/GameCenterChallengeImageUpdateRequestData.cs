using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data element of the request body that commits a Game Center challenge image.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecenterchallengeimageupdaterequest/data-data.dictionary"/>
public sealed class GameCenterChallengeImageUpdateRequestData
{
    /// <summary>
    /// The resource type. The value is always <c>gameCenterChallengeImages</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "gameCenterChallengeImages";

    /// <summary>
    /// The opaque resource ID of the Game Center challenge image to commit. This member is
    /// required.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id { get; set; }

    /// <summary>
    /// The attributes to change.
    /// </summary>
    [JsonPropertyName("attributes")]
    public GameCenterChallengeImageUpdateRequestDataAttributes? Attributes { get; set; }
}
