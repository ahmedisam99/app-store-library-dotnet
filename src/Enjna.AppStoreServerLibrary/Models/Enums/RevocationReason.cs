namespace Enjna.AppStoreServerLibrary.Models.Enums;

/// <summary>
/// The reason for a refunded transaction.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreserverapi/revocationreason"/>
public enum RevocationReason
{
    RefundedForOtherReason = 0,
    RefundedDueToIssue = 1,

    /// <summary>
    /// The App Store refunded the transaction because the customer upgraded to a subscription bundle that includes this product.
    /// </summary>
    UpgradedToBundle = 2
}
