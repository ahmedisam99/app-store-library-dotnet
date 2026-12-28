using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// A retention offer price sent in the <c>included</c> array of a request, so that the
/// <c>prices</c> relationship of the same request body can point at it. Give it an ID of your own,
/// such as <c>${price-us}</c>, and reference that ID from the relationship.
/// </summary>
/// <remarks>
/// Apple's reference for this type leaves out <see cref="Relationships"/>, but its article on
/// setting up retention messaging sends it.
/// </remarks>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/retentionofferpriceinlinecreate"/>
public sealed class RetentionOfferPriceInlineCreate
{
    /// <summary>
    /// The resource type. The value is always <c>retentionOfferPrices</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "retentionOfferPrices";

    /// <summary>
    /// The ID that the <c>prices</c> relationship of the request uses to refer to this price.
    /// </summary>
    [JsonPropertyName("id")]
    public string? Id { get; set; }

    /// <summary>
    /// The price point that sets the amount, and with it the territory.
    /// </summary>
    [JsonPropertyName("relationships")]
    public RetentionOfferPriceInlineCreateRelationships? Relationships { get; set; }
}
