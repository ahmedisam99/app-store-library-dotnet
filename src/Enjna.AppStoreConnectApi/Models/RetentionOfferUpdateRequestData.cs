using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data element of the request body that changes a retention offer.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/retentionofferupdaterequest/data-data.dictionary"/>
public sealed class RetentionOfferUpdateRequestData
{
    /// <summary>
    /// The resource type. The value is always <c>retentionOffers</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "retentionOffers";

    /// <summary>
    /// The opaque resource ID of the retention offer to change. This member is required.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id { get; set; }

    /// <summary>
    /// The attributes to change. Leave one out to keep its current value.
    /// </summary>
    [JsonPropertyName("attributes")]
    public RetentionOfferUpdateRequestDataAttributes? Attributes { get; set; }
}
