using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// One metric in a performance overview, with its measurements.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/xcodeoverview/categories-data.dictionary/sections-data.dictionary"/>
public sealed class XcodeOverviewCategoriesSections
{
    /// <summary>
    /// The identifier of the metric within its category.
    /// </summary>
    [JsonPropertyName("identifier")]
    public string? Identifier { get; set; }

    /// <summary>
    /// The name to show for the metric.
    /// </summary>
    [JsonPropertyName("displayName")]
    public string? DisplayName { get; set; }

    /// <summary>
    /// How relevant the metric is. Apple doesn't document the scale.
    /// </summary>
    [JsonPropertyName("relevanceScore")]
    public double? RelevanceScore { get; set; }

    /// <summary>
    /// The position of the metric among the others.
    /// </summary>
    [JsonPropertyName("sortOrder")]
    public int? SortOrder { get; set; }

    /// <summary>
    /// The unit the values are measured in.
    /// </summary>
    [JsonPropertyName("unit")]
    public XcodeOverviewCategoriesSectionsUnit? Unit { get; set; }

    /// <summary>
    /// The measurements, one entry per device type and percentile.
    /// </summary>
    [JsonPropertyName("datasets")]
    public XcodeOverviewCategoriesSectionsDatasets[]? Datasets { get; set; }
}
