using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The relationships of the availability in one territory that you create inline.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/territoryavailabilityinlinecreate/relationships-data.dictionary"/>
public sealed class TerritoryAvailabilityInlineCreateRelationships
{
    /// <summary>
    /// The territory this is for, of type <c>territories</c>. This relationship is required.
    /// </summary>
    [JsonPropertyName("territory")]
    public required RelationshipDeclaration Territory { get; set; }
}
