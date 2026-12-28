using System.Text.Json.Serialization;

namespace Enjna.AppStoreServerLibrary.Models;

/// <summary>
/// The version 2 request your app provides to reactivate a subscription that has automatic renewal turned off.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/subscriptionreactivateinapprequest"/>
public sealed class AdvancedCommerceSubscriptionReactivateInAppRequestV2 : AdvancedCommerceInAppRequest
{
    /// <summary>
    /// Creates a request with the operation and version that Apple requires for this type.
    /// </summary>
    public AdvancedCommerceSubscriptionReactivateInAppRequestV2()
    {
        Operation = "REACTIVATE_SUBSCRIPTION";
        Version = "2";
    }

    /// <summary>
    /// The App Store storefront of the subscription.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("storefront")]
    public string? Storefront { get; set; }

    /// <summary>
    /// The transaction identifier of the subscription to reactivate.
    /// </summary>
    [JsonPropertyName("transactionId")]
    public required string TransactionId { get; set; }
}
