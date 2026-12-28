using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The values of a metric for a performance signature across versions of an app.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/performancesignature/metricssummary-data.dictionary"/>
public sealed class PerformanceSignatureMetricsSummary
{
    /// <summary>
    /// The versions Apple compared, each with its value.
    /// </summary>
    [JsonPropertyName("referenceVersions")]
    public PerformanceSignatureMetricsSummaryReferenceVersions[]? ReferenceVersions { get; set; }
}
