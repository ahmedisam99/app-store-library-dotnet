using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The request body you use to set the price schedule of an app. It replaces the whole schedule, so
/// send every manual price you want to keep.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/apppriceschedulecreaterequest"/>
public sealed class AppPriceScheduleCreateRequest
{
    /// <summary>
    /// The resource data. This member is required.
    /// </summary>
    [JsonPropertyName("data")]
    public required AppPriceScheduleCreateRequestData Data { get; set; }

    /// <summary>
    /// The prices of the schedule, each with the placeholder ID that <c>manualPrices</c> refers to
    /// it by. Every entry is an <see cref="AppPriceV2InlineCreate"/> or a
    /// <see cref="TerritoryInlineCreate"/>, the two types Apple allows here. This member is
    /// required, since a schedule needs at least the price in its base territory.
    /// </summary>
    [JsonPropertyName("included")]
    public required IAppPriceScheduleCreateRequestIncludedResource[] Included { get; set; }
}
