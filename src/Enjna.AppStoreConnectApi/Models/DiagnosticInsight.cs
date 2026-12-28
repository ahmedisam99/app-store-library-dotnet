using System.Text.Json.Serialization;
using Enjna.AppStoreConnectApi.Models.Enums;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// How the impact of a diagnostic signature changed across versions of an app.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/diagnosticinsight"/>
public sealed class DiagnosticInsight
{
    /// <summary>
    /// The kind of analysis.
    /// </summary>
    [JsonPropertyName("insightType")]
    public DiagnosticInsightType? InsightType { get; set; }

    /// <summary>
    /// Whether the impact grew or shrank in the current version.
    /// </summary>
    [JsonPropertyName("direction")]
    public DiagnosticInsightDirection? Direction { get; set; }

    /// <summary>
    /// The versions Apple compared, each with its value.
    /// </summary>
    [JsonPropertyName("referenceVersions")]
    public DiagnosticInsightReferenceVersions[]? ReferenceVersions { get; set; }
}
