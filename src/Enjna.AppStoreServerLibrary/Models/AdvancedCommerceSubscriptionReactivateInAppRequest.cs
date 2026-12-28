using System.Text.Json.Serialization;

namespace Enjna.AppStoreServerLibrary.Models;

/// <summary>
/// The request your app provides to reactivate a subscription that has automatic renewal turned off.
/// </summary>
/// <remarks>
/// This is version 1 of Apple's data type. For version 2, use <see cref="AdvancedCommerceSubscriptionReactivateInAppRequestV2"/>.
/// </remarks>
/// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/subscriptionreactivateinapprequestv1"/>
public sealed class AdvancedCommerceSubscriptionReactivateInAppRequest : AdvancedCommerceInAppRequest
{
    /// <summary>
    /// Items in the subscription to reactivate.
    /// </summary>
    [JsonPropertyName("items")]
    public AdvancedCommerceSubscriptionReactivateItem[]? Items { get; set; }

    /// <summary>
    /// The App Store storefront of the subscription.
    /// </summary>
    [JsonPropertyName("storefront")]
    public string? Storefront { get; set; }

    /// <summary>
    /// The transaction identifier of the subscription to reactivate.
    /// </summary>
    [JsonPropertyName("transactionId")]
    public required string TransactionId { get; set; }
}
