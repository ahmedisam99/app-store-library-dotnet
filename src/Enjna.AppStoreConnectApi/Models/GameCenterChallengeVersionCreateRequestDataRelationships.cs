using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The relationships of the request body that creates a Game Center challenge version.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecenterchallengeversioncreaterequest/data-data.dictionary/relationships-data.dictionary"/>
public sealed class GameCenterChallengeVersionCreateRequestDataRelationships
{
    /// <summary>
    /// The challenge the version belongs to, of type <c>gameCenterChallenges</c>. This relationship
    /// is required.
    /// </summary>
    [JsonPropertyName("challenge")]
    public required RelationshipDeclaration Challenge { get; set; }
}
