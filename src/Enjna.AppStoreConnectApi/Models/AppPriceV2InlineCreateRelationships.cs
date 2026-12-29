using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The relationships of a price you create inline in a price schedule request.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/apppricev2inlinecreate/relationships-data.dictionary"/>
public sealed class AppPriceV2InlineCreateRelationships
{
    /// <summary>
    /// The price point the price charges, of type <c>appPricePoints</c>. It fixes both the amount
    /// and the territory. This relationship is required.
    /// </summary>
    [JsonPropertyName("appPricePoint")]
    public required RelationshipDeclaration AppPricePoint { get; set; }
}
