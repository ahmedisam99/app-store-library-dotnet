using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The relationships of the request body that ends a pre-order.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/endappavailabilitypreordercreaterequest/data-data.dictionary/relationships-data.dictionary"/>
public sealed class EndAppAvailabilityPreOrderCreateRequestDataRelationships
{
    /// <summary>
    /// The territory availabilities to release the app in, of type <c>territoryAvailabilities</c>.
    /// The pre-order goes on in the territories you leave out. This relationship is required.
    /// </summary>
    [JsonPropertyName("territoryAvailabilities")]
    public required RelationshipDeclarationList TerritoryAvailabilities { get; set; }
}
