using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes that describe an App Price Points resource.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/apppricepointv3/attributes-data.dictionary"/>
public sealed class AppPricePointV3Attributes
{
    /// <summary>
    /// The price the customer pays, in the currency of the price point's territory. A free app has
    /// a price point of <c>0.0</c>.
    /// </summary>
    [JsonPropertyName("customerPrice")]
    public string? CustomerPrice { get; set; }

    /// <summary>
    /// Your proceeds from the price, after the App Store's commission and applicable taxes.
    /// </summary>
    [JsonPropertyName("proceeds")]
    public string? Proceeds { get; set; }
}
