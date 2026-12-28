using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The relationships of a version sent in the <c>included</c> array of the request that creates a
/// Game Center activity.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecenteractivityversioninlinecreate/relationships-data.dictionary"/>
public sealed class GameCenterActivityVersionInlineCreateRelationships
{
    /// <summary>
    /// The activity the version belongs to, of type <c>gameCenterActivities</c>. It has no ID until
    /// the request succeeds, so you normally leave this out.
    /// </summary>
    [JsonPropertyName("activity")]
    public RelationshipDeclaration? Activity { get; set; }
}
