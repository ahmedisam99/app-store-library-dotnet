using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The relationships of a sample match request.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecentermatchmakingtestrequestinlinecreate/relationships-data.dictionary"/>
public sealed class GameCenterMatchmakingTestRequestInlineCreateRelationships
{
    /// <summary>
    /// The players the match request brings, of type
    /// <c>gameCenterMatchmakingTestPlayerProperties</c>. Point at the IDs you gave them in the
    /// request's <c>included</c> array.
    /// </summary>
    [JsonPropertyName("matchmakingPlayerProperties")]
    public RelationshipDeclarationList? MatchmakingPlayerProperties { get; set; }
}
