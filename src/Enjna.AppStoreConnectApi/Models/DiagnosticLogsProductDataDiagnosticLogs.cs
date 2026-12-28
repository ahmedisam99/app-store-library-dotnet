using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// One diagnostic log: the call stacks the system captured, and where it captured them.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/diagnosticlogs/productdata-data.dictionary/diagnosticlogs-data.dictionary"/>
public sealed class DiagnosticLogsProductDataDiagnosticLogs
{
    /// <summary>
    /// The call stacks.
    /// </summary>
    [JsonPropertyName("callStackTree")]
    public DiagnosticLogsProductDataDiagnosticLogsCallStackTree[]? CallStackTree { get; set; }

    /// <summary>
    /// The app, the device, and the event the log comes from.
    /// </summary>
    [JsonPropertyName("diagnosticMetaData")]
    public DiagnosticLogsProductDataDiagnosticLogsDiagnosticMetaData? DiagnosticMetaData { get; set; }
}
