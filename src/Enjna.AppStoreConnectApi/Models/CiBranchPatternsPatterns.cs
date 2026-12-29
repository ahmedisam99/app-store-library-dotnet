using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The name of a branch, or how it starts.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/cibranchpatterns/patterns-data.dictionary"/>
public sealed class CiBranchPatternsPatterns : CiWorkflowPart
{
    /// <summary>
    /// The name of the branch, or how it starts. It is case-sensitive, and it isn't a wildcard:
    /// <c>release/*</c> doesn't stand for every branch in <c>release/</c>.
    /// </summary>
    [JsonPropertyName("pattern")]
    public string? Pattern { get; set; }

    /// <summary>
    /// <c>true</c> for every branch that starts with <see cref="Pattern"/>, or <c>false</c> for
    /// only the branch with exactly that name.
    /// </summary>
    [JsonPropertyName("isPrefix")]
    public bool? IsPrefix { get; set; }
}
