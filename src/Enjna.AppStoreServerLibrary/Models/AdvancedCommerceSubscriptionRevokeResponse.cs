using System.Text.Json.Serialization;

namespace Enjna.AppStoreServerLibrary.Models;

/// <summary>
/// The response body for a successful revoke-subscription request.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/subscriptionrevokeresponse"/>
public sealed class AdvancedCommerceSubscriptionRevokeResponse : AdvancedCommerceResponse
{
    /// <summary>
    /// The transactions of the items, for a bundle.
    /// </summary>
    [JsonPropertyName("transactions")]
    public AdvancedCommerceTransaction[]? Transactions { get; set; }
}
