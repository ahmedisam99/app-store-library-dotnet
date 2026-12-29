using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes of a price tier sent in the <c>included</c> array of a request.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/subscriptionpricetierinlinecreate/attributes-data.dictionary"/>
public sealed class SubscriptionPriceTierInlineCreateAttributes
{
    /// <summary>
    /// The lowest number of seats the tier applies to, which is 2 or more.
    /// </summary>
    [JsonPropertyName("minQuantity")]
    public int? MinQuantity { get; set; }
}
