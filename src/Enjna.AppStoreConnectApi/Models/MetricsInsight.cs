using System.Text.Json.Serialization;
using Enjna.AppStoreConnectApi.Models.Enums;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// A change in one metric that Apple found by comparing the latest version of an app with previous
/// ones.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/metricsinsight"/>
public sealed class MetricsInsight
{
    /// <summary>
    /// The category of the metric.
    /// </summary>
    [JsonPropertyName("metricCategory")]
    public MetricCategory? MetricCategory { get; set; }

    /// <summary>
    /// The latest version of the app.
    /// </summary>
    [JsonPropertyName("latestVersion")]
    public string? LatestVersion { get; set; }

    /// <summary>
    /// The metric within its category, such as <c>launchTime</c>.
    /// </summary>
    [JsonPropertyName("metric")]
    public string? Metric { get; set; }

    /// <summary>
    /// A description of the change to show to people.
    /// </summary>
    [JsonPropertyName("summaryString")]
    public string? SummaryString { get; set; }

    /// <summary>
    /// The previous versions Apple compared the latest one with. Apple documents a single string
    /// here and shows a list in its example, so this library reads either.
    /// </summary>
    [JsonPropertyName("referenceVersions")]
    [JsonConverter(typeof(JsonSingleOrArrayConverter<string>))]
    public string[]? ReferenceVersions { get; set; }

    /// <summary>
    /// The highest value of the metric for the latest version, out of those in
    /// <see cref="Populations"/>.
    /// </summary>
    [JsonPropertyName("maxLatestVersionValue")]
    public double? MaxLatestVersionValue { get; set; }

    /// <summary>
    /// The metric subtype, which says more about where the measurement comes from.
    /// </summary>
    [JsonPropertyName("subSystemLabel")]
    public string? SubSystemLabel { get; set; }

    // The live API's name for it in a performance overview.
    [JsonInclude]
    [JsonPropertyName("label")]
    private string? Label { set => SubSystemLabel ??= value; }

    /// <summary>
    /// A Boolean value that indicates whether the latest version is worse than the average of the
    /// previous ones by 100% or more.
    /// </summary>
    [JsonPropertyName("highImpact")]
    public bool? HighImpact { get; set; }

    /// <summary>
    /// The change for each device type and percentile.
    /// </summary>
    [JsonPropertyName("populations")]
    public MetricsInsightPopulations[]? Populations { get; set; }
}
