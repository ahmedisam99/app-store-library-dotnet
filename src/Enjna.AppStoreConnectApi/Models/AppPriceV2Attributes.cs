using System;
using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes that describe an App Prices resource.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/apppricev2/attributes-data.dictionary"/>
public sealed class AppPriceV2Attributes
{
    /// <summary>
    /// The date the price takes effect, or <c>null</c> for the price the schedule starts from.
    /// </summary>
    [JsonPropertyName("startDate")]
    public DateOnly? StartDate { get; set; }

    /// <summary>
    /// The date the price stops applying. When another price follows it, that one starts on this
    /// same date. It is <c>null</c> when nothing follows.
    /// </summary>
    [JsonPropertyName("endDate")]
    public DateOnly? EndDate { get; set; }

    /// <summary>
    /// Whether you set this price yourself, rather than the App Store working it out from the price
    /// in the base territory.
    /// </summary>
    [JsonPropertyName("manual")]
    public bool? Manual { get; set; }
}
