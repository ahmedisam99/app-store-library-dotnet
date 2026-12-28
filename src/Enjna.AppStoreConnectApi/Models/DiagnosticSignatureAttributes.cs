using System.Text.Json.Serialization;
using Enjna.AppStoreConnectApi.Models.Enums;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes that describe a Diagnostic Signatures resource.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/diagnosticsignature/attributes-data.dictionary"/>
public sealed class DiagnosticSignatureAttributes
{
    /// <summary>
    /// The kind of problem the signature describes.
    /// </summary>
    [JsonPropertyName("diagnosticType")]
    public DiagnosticType? DiagnosticType { get; set; }

    /// <summary>
    /// The name of the signature, which the system generates from the code it points at.
    /// </summary>
    [JsonPropertyName("signature")]
    public string? Signature { get; set; }

    /// <summary>
    /// How critical the problem is, between 0 and 1. A disk write signature that weighs 0.85 is
    /// responsible for 85% of the disk writes.
    /// </summary>
    [JsonPropertyName("weight")]
    public double? Weight { get; set; }

    /// <summary>
    /// How the impact of the signature changed across versions of the app.
    /// </summary>
    [JsonPropertyName("insight")]
    public DiagnosticInsight? Insight { get; set; }
}
