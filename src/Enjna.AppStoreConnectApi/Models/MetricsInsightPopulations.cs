using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The change in a metric for one device type and percentile.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/metricsinsight/populations-data.dictionary"/>
public sealed class MetricsInsightPopulations
{
    /// <summary>
    /// The percentage increase from <see cref="ReferenceAverageValue"/> to
    /// <see cref="LatestVersionValue"/>.
    /// </summary>
    [JsonPropertyName("deltaPercentage")]
    public double? DeltaPercentage { get; set; }

    /// <summary>
    /// The percentile of people the change affects, such as <c>percentile.fifty</c>.
    /// </summary>
    [JsonPropertyName("percentile")]
    public string? Percentile { get; set; }

    /// <summary>
    /// A description of the change to show to people.
    /// </summary>
    [JsonPropertyName("summaryString")]
    public string? SummaryString { get; set; }

    /// <summary>
    /// The average value of the metric across the previous versions.
    /// </summary>
    [JsonPropertyName("referenceAverageValue")]
    public double? ReferenceAverageValue { get; set; }

    /// <summary>
    /// The value of the metric for the latest version.
    /// </summary>
    [JsonPropertyName("latestVersionValue")]
    public double? LatestVersionValue { get; set; }

    /// <summary>
    /// The device type, such as <c>all_iphones</c>.
    /// </summary>
    [JsonPropertyName("device")]
    public string? Device { get; set; }
}
