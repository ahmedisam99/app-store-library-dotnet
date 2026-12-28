using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// One frame of a call stack, and the frames it called.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/diagnosticlogcallstacknode"/>
public sealed class DiagnosticLogCallStackNode
{
    /// <summary>
    /// The number of samples that captured the frame. Samples are taken at regular intervals, so a
    /// higher number means a bigger share of the problem.
    /// </summary>
    [JsonPropertyName("sampleCount")]
    public int? SampleCount { get; set; }

    /// <summary>
    /// A Boolean value that indicates whether your app is responsible for the frame.
    /// </summary>
    [JsonPropertyName("isBlameFrame")]
    public bool? IsBlameFrame { get; set; }

    /// <summary>
    /// The name of the function.
    /// </summary>
    [JsonPropertyName("symbolName")]
    public string? SymbolName { get; set; }

    /// <summary>
    /// The kind of known problem Apple recognized in the frame.
    /// </summary>
    [JsonPropertyName("insightsCategory")]
    public string? InsightsCategory { get; set; }

    /// <summary>
    /// The number of bytes from the start of the function, for a symbolicated frame.
    /// </summary>
    [JsonPropertyName("offsetIntoSymbol")]
    public string? OffsetIntoSymbol { get; set; }

    /// <summary>
    /// The name of the binary that contains the frame.
    /// </summary>
    [JsonPropertyName("binaryName")]
    public string? BinaryName { get; set; }

    /// <summary>
    /// The name of the source file.
    /// </summary>
    [JsonPropertyName("fileName")]
    public string? FileName { get; set; }

    /// <summary>
    /// The unique identifier of the binary that contains the frame.
    /// </summary>
    [JsonPropertyName("binaryUUID")]
    public string? BinaryUuid { get; set; }

    /// <summary>
    /// The line number in the source file.
    /// </summary>
    [JsonPropertyName("lineNumber")]
    public string? LineNumber { get; set; }

    /// <summary>
    /// The memory address of the frame.
    /// </summary>
    [JsonPropertyName("address")]
    public string? Address { get; set; }

    /// <summary>
    /// The number of bytes from the start of the binary's text segment, for an unsymbolicated
    /// frame.
    /// </summary>
    [JsonPropertyName("offsetIntoBinaryTextSegment")]
    public string? OffsetIntoBinaryTextSegment { get; set; }

    /// <summary>
    /// The frame as the log wrote it, before Apple parsed it.
    /// </summary>
    [JsonPropertyName("rawFrame")]
    public string? RawFrame { get; set; }

    /// <summary>
    /// The frames this one called.
    /// </summary>
    [JsonPropertyName("subFrames")]
    public DiagnosticLogCallStackNode[]? SubFrames { get; set; }
}
