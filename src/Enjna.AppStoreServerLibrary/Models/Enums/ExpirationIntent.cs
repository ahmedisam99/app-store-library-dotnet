namespace Enjna.AppStoreServerLibrary.Models.Enums;

/// <summary>
/// The reason an auto-renewable subscription expired.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreserverapi/expirationintent"/>
public enum ExpirationIntent
{
    CustomerCancelled = 1,
    BillingError = 2,
    CustomerDidNotConsentToPriceIncrease = 3,
    ProductNotAvailable = 4,
    Other = 5,

    /// <summary>
    /// The customer left the subscription bundle that includes this product, and the subscription renews as a standalone subscription.
    /// </summary>
    CustomerUnbundled = 6
}
