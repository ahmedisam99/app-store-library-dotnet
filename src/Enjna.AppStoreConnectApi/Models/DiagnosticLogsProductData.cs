using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The logs and insights of one diagnostic signature.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/diagnosticlogs/productdata-data.dictionary"/>
public sealed class DiagnosticLogsProductData
{
    /// <summary>
    /// The opaque resource ID of the diagnostic signature.
    /// </summary>
    [JsonPropertyName("signatureId")]
    public string? SignatureId { get; set; }

    /// <summary>
    /// What Apple recognized in the logs, with guidance on each.
    /// </summary>
    [JsonPropertyName("diagnosticInsights")]
    public DiagnosticLogsProductDataDiagnosticInsights[]? DiagnosticInsights { get; set; }

    /// <summary>
    /// The logs.
    /// </summary>
    [JsonPropertyName("diagnosticLogs")]
    public DiagnosticLogsProductDataDiagnosticLogs[]? DiagnosticLogs { get; set; }
}
