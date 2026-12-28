using System;
using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// A price change to preview in one territory.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/subscriptionpricechangepreviewcreaterequest/data-data.dictionary/attributes-data.dictionary/proposedchanges-data.dictionary"/>
public sealed class SubscriptionPriceChangePreviewCreateRequestDataAttributesProposedChanges
{
    /// <summary>
    /// The three-letter code of the territory.
    /// </summary>
    [JsonPropertyName("territoryId")]
    public string? TerritoryId { get; set; }

    /// <summary>
    /// The day the price would take effect.
    /// </summary>
    [JsonPropertyName("startDate")]
    public DateOnly? StartDate { get; set; }

    /// <summary>
    /// The resource ID of the price point that sets the price of one seat.
    /// </summary>
    [JsonPropertyName("basePricePointId")]
    public string? BasePricePointId { get; set; }

    /// <summary>
    /// The tiers after the first one, if the price has any.
    /// </summary>
    [JsonPropertyName("additionalPriceTiers")]
    public ProposedSubscriptionPriceTier[]? AdditionalPriceTiers { get; set; }
}
