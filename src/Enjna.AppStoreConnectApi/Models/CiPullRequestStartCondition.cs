using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// Starts a build when a pull request is opened or changes.
/// </summary>
/// <remarks>
/// A workflow can have one start condition of each kind, side by side, and a change that meets one
/// of them starts a build.
/// </remarks>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/cipullrequeststartcondition"/>
/// <seealso href="https://developer.apple.com/documentation/xcode/configuring-start-conditions"/>
public sealed class CiPullRequestStartCondition : CiWorkflowPart
{
    /// <summary>
    /// The branches that a pull request comes from. Set it in a request.
    /// </summary>
    [JsonPropertyName("source")]
    public CiBranchPatterns? Source { get; set; }

    /// <summary>
    /// The branches that a pull request goes into. Set it in a request.
    /// </summary>
    [JsonPropertyName("destination")]
    public CiBranchPatterns? Destination { get; set; }

    /// <summary>
    /// Which files have to change. Without it, any change starts a build.
    /// </summary>
    /// <remarks>
    /// <c>null</c> is left out of a request, and Apple doesn't say whether that removes the rule of
    /// a workflow. So if you remove one, check in the response that it is gone.
    /// </remarks>
    [JsonPropertyName("filesAndFoldersRule")]
    public CiFilesAndFoldersRule? FilesAndFoldersRule { get; set; }

    /// <summary>
    /// Whether a newer build of the workflow cancels or skips the older ones that aren't done.
    /// </summary>
    [JsonPropertyName("autoCancel")]
    public bool? AutoCancel { get; set; }
}
