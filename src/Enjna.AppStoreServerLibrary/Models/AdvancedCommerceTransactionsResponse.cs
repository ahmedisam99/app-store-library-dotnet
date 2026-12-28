using System.Text.Json.Serialization;

namespace Enjna.AppStoreServerLibrary.Models;

/// <summary>
/// The response body of the version 2 Advanced Commerce endpoints.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/transactionsresponse"/>
public sealed class AdvancedCommerceTransactionsResponse : AdvancedCommerceResponse
{
    /// <summary>
    /// The transactions that the request affected.
    /// </summary>
    [JsonPropertyName("transactions")]
    public AdvancedCommerceTransaction[]? Transactions { get; set; }
}
