using System.Text.Json.Serialization;
using Enjna.AppStoreConnectApi.Models.Enums;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// A performance problem that keeps recurring at one place in an app's code.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/performancesignature"/>
public sealed class PerformanceSignature
{
    /// <summary>
    /// The unique identifier of the signature.
    /// </summary>
    [JsonPropertyName("signatureId")]
    public string? SignatureId { get; set; }

    /// <summary>
    /// The symbolicated call site.
    /// </summary>
    [JsonPropertyName("signature")]
    public string? Signature { get; set; }

    /// <summary>
    /// The number of times the problem occurred.
    /// </summary>
    [JsonPropertyName("count")]
    public int? Count { get; set; }

    /// <summary>
    /// How much the signature contributes to the metric, relative to the others.
    /// </summary>
    [JsonPropertyName("weight")]
    public double? Weight { get; set; }

    /// <summary>
    /// The source file that contains the code.
    /// </summary>
    [JsonPropertyName("sourceFile")]
    public string? SourceFile { get; set; }

    /// <summary>
    /// The line number in the source file.
    /// </summary>
    [JsonPropertyName("lineNumber")]
    public int? LineNumber { get; set; }

    /// <summary>
    /// The direction the metric is moving in for this signature.
    /// </summary>
    [JsonPropertyName("trendInfo")]
    public DiagnosticInsightDirection? TrendInfo { get; set; }

    /// <summary>
    /// The values of the metric across previous versions of the app.
    /// </summary>
    [JsonPropertyName("metricsSummary")]
    public PerformanceSignatureMetricsSummary? MetricsSummary { get; set; }
}
