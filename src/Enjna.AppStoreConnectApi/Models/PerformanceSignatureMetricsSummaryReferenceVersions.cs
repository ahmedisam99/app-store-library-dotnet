using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The value of a metric for a performance signature in one version of an app.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/performancesignature/metricssummary-data.dictionary/referenceversions-data.dictionary"/>
public sealed class PerformanceSignatureMetricsSummaryReferenceVersions
{
    /// <summary>
    /// The version of the app.
    /// </summary>
    [JsonPropertyName("version")]
    public string? Version { get; set; }

    /// <summary>
    /// The value of the metric in that version.
    /// </summary>
    [JsonPropertyName("value")]
    public double? Value { get; set; }
}
