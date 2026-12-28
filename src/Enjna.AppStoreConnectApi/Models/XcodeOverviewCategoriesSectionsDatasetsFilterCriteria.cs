using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The device type and percentile that a set of metric values belongs to.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/xcodeoverview/categories-data.dictionary/sections-data.dictionary/datasets-data.dictionary/filtercriteria-data.dictionary"/>
public sealed class XcodeOverviewCategoriesSectionsDatasetsFilterCriteria
{
    /// <summary>
    /// The percentile of people the values describe. Apple doesn't document its values here, and they
    /// may differ from those in <see cref="XcodeMetrics"/>.
    /// </summary>
    [JsonPropertyName("percentile")]
    public string? Percentile { get; set; }

    /// <summary>
    /// The device type.
    /// </summary>
    [JsonPropertyName("device")]
    public string? Device { get; set; }

    /// <summary>
    /// The name to show for the device type.
    /// </summary>
    [JsonPropertyName("deviceMarketingName")]
    public string? DeviceMarketingName { get; set; }
}
