namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data structure that represents a Retention Offers resource, which discounts a subscription
/// for a customer who starts to cancel it. Creating one doesn't present it: add it to the retention
/// message offers of the subscription.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/retentionoffer"/>
public sealed class RetentionOffer : Resource<RetentionOfferAttributes>
{
}
