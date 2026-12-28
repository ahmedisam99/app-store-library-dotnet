using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// One call stack of a diagnostic log.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/diagnosticlogs/productdata-data.dictionary/diagnosticlogs-data.dictionary/callstacktree-data.dictionary/callstacks-data.dictionary"/>
public sealed class DiagnosticLogsProductDataDiagnosticLogsCallStackTreeCallStacks
{
    /// <summary>
    /// The outermost frames. Each holds the frames it called.
    /// </summary>
    [JsonPropertyName("callStackRootFrames")]
    public DiagnosticLogCallStackNode[]? CallStackRootFrames { get; set; }
}
