using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The impact of a diagnostic signature in one version of an app.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/diagnosticinsight/referenceversions-data.dictionary"/>
public sealed class DiagnosticInsightReferenceVersions
{
    /// <summary>
    /// The version of the app.
    /// </summary>
    [JsonPropertyName("version")]
    public string? Version { get; set; }

    /// <summary>
    /// The impact of the signature in that version.
    /// </summary>
    [JsonPropertyName("value")]
    public double? Value { get; set; }
}
