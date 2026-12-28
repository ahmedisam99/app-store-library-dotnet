using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The relationships of a win-back offer price sent in the <c>included</c> array of a request.
/// </summary>
/// <remarks>
/// Apple's reference leaves these out of the request. They are the ones it documents on the price
/// itself, and its article on creating win-back offers sends <see cref="SubscriptionPricePoint"/>.
/// </remarks>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/creating-and-configuring-win-back-offers"/>
public sealed class WinBackOfferPriceInlineCreateRelationships
{
    /// <summary>
    /// The related Territories resource the price applies to. Apple's example leaves it out, since a
    /// price point already belongs to one territory.
    /// </summary>
    [JsonPropertyName("territory")]
    public RelationshipDeclaration? Territory { get; set; }

    /// <summary>
    /// The related Subscription Price Points resource that sets the amount.
    /// </summary>
    [JsonPropertyName("subscriptionPricePoint")]
    public RelationshipDeclaration? SubscriptionPricePoint { get; set; }
}
