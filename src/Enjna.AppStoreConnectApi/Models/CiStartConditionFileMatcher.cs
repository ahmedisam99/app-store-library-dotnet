using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// A file or folder whose changes start a build, or don't.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/cistartconditionfilematcher"/>
/// <seealso href="https://developer.apple.com/documentation/xcode/configuring-start-conditions"/>
public sealed class CiStartConditionFileMatcher : CiWorkflowPart
{
    /// <summary>
    /// The folder, which counts with everything in it.
    /// </summary>
    [JsonPropertyName("directory")]
    public string? Directory { get; set; }

    /// <summary>
    /// The file extension, for every file that has it.
    /// </summary>
    [JsonPropertyName("fileExtension")]
    public string? FileExtension { get; set; }

    /// <summary>
    /// The name of a file, without wildcards.
    /// </summary>
    [JsonPropertyName("fileName")]
    public string? FileName { get; set; }
}
