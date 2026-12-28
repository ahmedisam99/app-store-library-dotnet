using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// A known problem that Apple recognized in the logs of a diagnostic signature.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/diagnosticlogs/productdata-data.dictionary/diagnosticinsights-data.dictionary"/>
public sealed class DiagnosticLogsProductDataDiagnosticInsights
{
    /// <summary>
    /// The address of the documentation about the problem. Apple's own example is a <c>doc://</c>
    /// identifier, which a browser can't open.
    /// </summary>
    [JsonPropertyName("insightsURL")]
    public string? InsightsUrl { get; set; }

    /// <summary>
    /// The kind of problem, such as <c>SQLiteSpill</c>. The frames it applies to carry the same
    /// value.
    /// </summary>
    [JsonPropertyName("insightsCategory")]
    public string? InsightsCategory { get; set; }

    /// <summary>
    /// A description of the problem to show to people.
    /// </summary>
    [JsonPropertyName("insightsString")]
    public string? InsightsString { get; set; }
}
