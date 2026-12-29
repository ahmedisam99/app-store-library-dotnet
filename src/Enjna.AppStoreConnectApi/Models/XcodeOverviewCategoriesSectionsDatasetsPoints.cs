using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The value of a metric for one version of the app.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/xcodeoverview/categories-data.dictionary/sections-data.dictionary/datasets-data.dictionary/points-data.dictionary"/>
public sealed class XcodeOverviewCategoriesSectionsDatasetsPoints
{
    /// <summary>
    /// The version of the app.
    /// </summary>
    [JsonPropertyName("version")]
    public string? Version { get; set; }

    /// <summary>
    /// The value of the metric, in the metric's unit.
    /// </summary>
    [JsonPropertyName("value")]
    public double? Value { get; set; }

    // The live API's name for it.
    [JsonInclude]
    [JsonPropertyName("summary")]
    private double? Summary { set => Value ??= value; }

    /// <summary>
    /// The estimated margin of error.
    /// </summary>
    [JsonPropertyName("errorMargin")]
    public double? ErrorMargin { get; set; }

    [JsonInclude]
    [JsonPropertyName("error_margin")]
    private double? LiveErrorMargin { set => ErrorMargin ??= value; }

    /// <summary>
    /// How much each metric subtype contributes to the value. This library reads a single object or a
    /// list, as it does for the same property of <see cref="XcodeMetrics"/>.
    /// </summary>
    [JsonPropertyName("percentageBreakdown")]
    [JsonConverter(typeof(JsonSingleOrArrayConverter<XcodeOverviewCategoriesSectionsDatasetsPointsPercentageBreakdown>))]
    public XcodeOverviewCategoriesSectionsDatasetsPointsPercentageBreakdown[]? PercentageBreakdown { get; set; }
}
