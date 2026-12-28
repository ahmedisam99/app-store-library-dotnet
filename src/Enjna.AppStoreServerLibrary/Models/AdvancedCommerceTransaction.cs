using System.Text.Json.Serialization;

namespace Enjna.AppStoreServerLibrary.Models;

/// <summary>
/// The signed information of one transaction that a request affected.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/transaction"/>
public sealed class AdvancedCommerceTransaction
{
    /// <summary>
    /// Subscription renewal information signed by the App Store, in JSON Web Signature (JWS) format.
    /// </summary>
    [JsonPropertyName("signedRenewalInfo")]
    public string? SignedRenewalInfo { get; set; }

    /// <summary>
    /// Transaction information signed by the App Store, in JWS Compact Serialization format.
    /// </summary>
    [JsonPropertyName("signedTransactionInfo")]
    public string? SignedTransactionInfo { get; set; }
}
