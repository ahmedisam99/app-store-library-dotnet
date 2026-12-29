using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes that describe a Merchant IDs resource.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/merchantid/attributes-data.dictionary"/>
public sealed class MerchantIdAttributes
{
    /// <summary>
    /// The name of the merchant ID in your developer account.
    /// </summary>
    [JsonPropertyName("name")]
    public string? Name { get; set; }

    /// <summary>
    /// The identifier itself, such as <c>merchant.com.example.trails</c>.
    /// </summary>
    [JsonPropertyName("identifier")]
    public string? Identifier { get; set; }
}
