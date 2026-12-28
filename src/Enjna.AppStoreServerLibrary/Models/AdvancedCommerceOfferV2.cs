using System.Text.Json.Serialization;
using Enjna.AppStoreServerLibrary.Models.Enums;

namespace Enjna.AppStoreServerLibrary.Models;

/// <summary>
/// A discount offer for an auto-renewable subscription, in a version 2 request.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/advancedcommerceapi/offer"/>
public sealed class AdvancedCommerceOfferV2
{
    /// <summary>
    /// The period of the offer.
    /// </summary>
    [JsonPropertyName("period")]
    public required AdvancedCommerceOfferPeriod Period { get; set; }

    /// <summary>
    /// The number of periods the offer is active, from 1 to 12.
    /// </summary>
    [JsonPropertyName("periodCount")]
    public required int PeriodCount { get; set; }

    /// <summary>
    /// The offer price, in milliunits.
    /// </summary>
    [JsonPropertyName("price")]
    public required long Price { get; set; }
}
