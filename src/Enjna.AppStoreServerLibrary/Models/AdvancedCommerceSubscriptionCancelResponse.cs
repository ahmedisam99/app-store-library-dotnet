using System.Text.Json.Serialization;

namespace Enjna.AppStoreServerLibrary.Models;

/// <summary>
/// The response body for a successful subscription cancellation.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/subscriptioncancelresponse"/>
public sealed class AdvancedCommerceSubscriptionCancelResponse : AdvancedCommerceResponse
{
    /// <summary>
    /// The transactions of the items, for a bundle.
    /// </summary>
    [JsonPropertyName("transactions")]
    public AdvancedCommerceTransaction[]? Transactions { get; set; }
}
