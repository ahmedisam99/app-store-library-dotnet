using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The relationships of a version sent in the <c>included</c> array of the request that creates a
/// Game Center challenge.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecenterchallengeversioninlinecreate/relationships-data.dictionary"/>
public sealed class GameCenterChallengeVersionInlineCreateRelationships
{
    /// <summary>
    /// The challenge the version belongs to, of type <c>gameCenterChallenges</c>. It has no ID
    /// until the request succeeds, so you normally leave this out.
    /// </summary>
    [JsonPropertyName("challenge")]
    public RelationshipDeclaration? Challenge { get; set; }
}
