using System.Text.Json.Serialization;
using Enjna.AppStoreConnectApi.Models.Enums;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// Which changed files start a build, or don't.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/cifilesandfoldersrule"/>
/// <seealso href="https://developer.apple.com/documentation/xcode/configuring-start-conditions"/>
public sealed class CiFilesAndFoldersRule : CiWorkflowPart
{
    /// <summary>
    /// Whether the files start a build or keep one from starting.
    /// </summary>
    [JsonPropertyName("mode")]
    public CiFilesAndFoldersRuleMode? Mode { get; set; }

    /// <summary>
    /// The files and folders. Apple's examples have an empty list, together with
    /// <see cref="CiFilesAndFoldersRuleMode.StartIfAnyFileMatches"/>. Apple doesn't say what that
    /// means.
    /// </summary>
    [JsonPropertyName("matchers")]
    public CiStartConditionFileMatcher[]? Matchers { get; set; }
}
