using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The relationships of the request body that adds the search details of an alternative app
/// marketplace.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/marketplacesearchdetailcreaterequest/data-data.dictionary/relationships-data.dictionary"/>
public sealed class MarketplaceSearchDetailCreateRequestDataRelationships
{
    /// <summary>
    /// Your marketplace app, of type <c>apps</c>. This relationship is required.
    /// </summary>
    [JsonPropertyName("app")]
    public required RelationshipDeclaration App { get; set; }
}
