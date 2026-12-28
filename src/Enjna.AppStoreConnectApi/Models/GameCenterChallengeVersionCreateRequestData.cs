using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data element of the request body that creates a Game Center challenge version.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecenterchallengeversioncreaterequest/data-data.dictionary"/>
public sealed class GameCenterChallengeVersionCreateRequestData
{
    /// <summary>
    /// The resource type. The value is always <c>gameCenterChallengeVersions</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "gameCenterChallengeVersions";

    /// <summary>
    /// The relationships to other resources that you set with this request. This member is
    /// required.
    /// </summary>
    [JsonPropertyName("relationships")]
    public required GameCenterChallengeVersionCreateRequestDataRelationships Relationships { get; set; }
}
