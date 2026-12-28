using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The call stacks of a diagnostic log.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/diagnosticlogs/productdata-data.dictionary/diagnosticlogs-data.dictionary/callstacktree-data.dictionary"/>
public sealed class DiagnosticLogsProductDataDiagnosticLogsCallStackTree
{
    /// <summary>
    /// A Boolean value that indicates whether the call stacks cover several threads.
    /// </summary>
    [JsonPropertyName("callStackPerThread")]
    public bool? CallStackPerThread { get; set; }

    /// <summary>
    /// The call stacks.
    /// </summary>
    [JsonPropertyName("callStacks")]
    public DiagnosticLogsProductDataDiagnosticLogsCallStackTreeCallStacks[]? CallStacks { get; set; }
}
