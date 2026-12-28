namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data structure that represents a Subscription Price Tiers resource: a lower price per seat
/// that applies from a minimum number of seats. Its <c>subscriptionPricePoint</c> relationship sets
/// the amount.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/subscriptionpricetier"/>
public sealed class SubscriptionPriceTier : Resource<SubscriptionPriceTierAttributes>
{
}
