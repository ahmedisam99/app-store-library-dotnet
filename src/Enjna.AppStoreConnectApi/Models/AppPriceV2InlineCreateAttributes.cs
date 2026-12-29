using System;
using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes of a price you create inline in a price schedule request.
/// </summary>
/// <remarks>
/// Both dates go out even when they are <c>null</c>, as in Apple's own example.
/// </remarks>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/apppricev2inlinecreate/attributes-data.dictionary"/>
public sealed class AppPriceV2InlineCreateAttributes
{
    /// <summary>
    /// The date the price takes effect. Leave it <c>null</c> for the price the schedule starts
    /// from, which the App Store charges right away.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
    [JsonPropertyName("startDate")]
    public DateOnly? StartDate { get; set; }

    /// <summary>
    /// The date the price stops applying. When another price follows it, that one starts on this
    /// same date. Leave it <c>null</c> to keep the price until you set another schedule.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
    [JsonPropertyName("endDate")]
    public DateOnly? EndDate { get; set; }
}
