using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// How many errors, warnings and failed tests a build, or one of its actions, has.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/ciissuecounts"/>
public sealed class CiIssueCounts
{
    /// <summary>
    /// The number of warnings from analyzing the code.
    /// </summary>
    [JsonPropertyName("analyzerWarnings")]
    public int? AnalyzerWarnings { get; set; }

    /// <summary>
    /// The number of errors.
    /// </summary>
    [JsonPropertyName("errors")]
    public int? Errors { get; set; }

    /// <summary>
    /// The number of failed tests.
    /// </summary>
    [JsonPropertyName("testFailures")]
    public int? TestFailures { get; set; }

    /// <summary>
    /// The number of warnings.
    /// </summary>
    [JsonPropertyName("warnings")]
    public int? Warnings { get; set; }
}
