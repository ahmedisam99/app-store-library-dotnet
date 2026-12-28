using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The logs behind a diagnostic signature. This response isn't a JSON:API document, so it has no
/// resources, links, or paging.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/diagnosticlogs"/>
public sealed class DiagnosticLogs
{
    /// <summary>
    /// The logs and insights, one entry per signature.
    /// </summary>
    [JsonPropertyName("productData")]
    public DiagnosticLogsProductData[]? ProductData { get; set; }

    /// <summary>
    /// The version of the response. Apple describes it as the App Store Connect API version, though
    /// its own example shows <c>1.0.0</c>.
    /// </summary>
    [JsonPropertyName("version")]
    public string? Version { get; set; }
}
