using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The relationships of the request body that creates a Game Center activity version.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecenteractivityversioncreaterequest/data-data.dictionary/relationships-data.dictionary"/>
public sealed class GameCenterActivityVersionCreateRequestDataRelationships
{
    /// <summary>
    /// The activity the version belongs to, of type <c>gameCenterActivities</c>. This relationship
    /// is required.
    /// </summary>
    [JsonPropertyName("activity")]
    public required RelationshipDeclaration Activity { get; set; }
}
