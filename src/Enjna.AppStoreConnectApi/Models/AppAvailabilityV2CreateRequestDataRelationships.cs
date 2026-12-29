using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The relationships of the request body that sets where an app is available.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appavailabilityv2createrequest/data-data.dictionary/relationships-data.dictionary"/>
public sealed class AppAvailabilityV2CreateRequestDataRelationships
{
    /// <summary>
    /// The app to make available, of type <c>apps</c>. This relationship is required.
    /// </summary>
    [JsonPropertyName("app")]
    public required RelationshipDeclaration App { get; set; }

    /// <summary>
    /// The availability in each territory, of type <c>territoryAvailabilities</c>, each pointing at
    /// a <see cref="TerritoryAvailabilityInlineCreate"/> in the request's <c>included</c> array.
    /// Name every territory, also the ones the app isn't for. This relationship is required.
    /// </summary>
    [JsonPropertyName("territoryAvailabilities")]
    public required RelationshipDeclarationList TerritoryAvailabilities { get; set; }
}
