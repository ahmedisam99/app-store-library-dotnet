using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// Starts a build when you create or change a tag.
/// </summary>
/// <remarks>
/// A workflow can have one start condition of each kind, side by side, and a change that meets one
/// of them starts a build.
/// </remarks>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/citagstartcondition"/>
/// <seealso href="https://developer.apple.com/documentation/xcode/configuring-start-conditions"/>
public sealed class CiTagStartCondition : CiWorkflowPart
{
    /// <summary>
    /// The tags it is for. Set it in a request.
    /// </summary>
    [JsonPropertyName("source")]
    public CiTagPatterns? Source { get; set; }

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
