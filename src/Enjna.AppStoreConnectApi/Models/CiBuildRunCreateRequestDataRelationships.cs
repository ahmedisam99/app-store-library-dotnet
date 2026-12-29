using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The relationships of the request body that starts a build. They say what to build.
/// </summary>
/// <remarks>
/// <para>
/// Set one of the others next to <see cref="Workflow"/>. Apple doesn't say which go together, so
/// this is what its reference, its WWDC24 session on Xcode Cloud, or other clients do:
/// </para>
/// <list type="bullet">
/// <item><description><see cref="SourceBranchOrTag"/> builds the newest commit of a branch, or a
/// tag.</description></item>
/// <item><description><see cref="PullRequest"/> builds a pull request.</description></item>
/// <item><description><see cref="BuildRun"/> runs an earlier build again. Apple doesn't say whether
/// that builds the same commit, so check the
/// <see cref="CiBuildRunAttributes.SourceCommit"/>.</description></item>
/// <item><description>None of them is Apple's example. It has been seen to build the default branch
/// of the repository, which may not be the one you mean. That is why
/// <see cref="SourceBranchOrTag"/> has to be set.</description></item>
/// </list>
/// </remarks>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/cibuildruncreaterequest/data-data.dictionary/relationships-data.dictionary"/>
public sealed class CiBuildRunCreateRequestDataRelationships
{
    /// <summary>
    /// The workflow to run, of type <c>ciWorkflows</c>. This member is required. Apple's schema
    /// leaves it optional, but an earlier build has been seen to need it too.
    /// </summary>
    [JsonPropertyName("workflow")]
    public required RelationshipDeclaration Workflow { get; set; }

    /// <summary>
    /// The branch or tag to build, of type <c>scmGitReferences</c>. The ID isn't its name:
    /// <see cref="AppStoreConnectAPIClient.ListGitReferencesForScmRepositoryAsync"/> finds it. You
    /// have to set this member. Set it to <c>null</c> for a pull request or an earlier build.
    /// </summary>
    [JsonPropertyName("sourceBranchOrTag")]
    public required RelationshipDeclaration? SourceBranchOrTag { get; set; }

    /// <summary>
    /// The pull request to build, of type <c>scmPullRequests</c>. The ID isn't its number:
    /// <see cref="AppStoreConnectAPIClient.ListPullRequestsForScmRepositoryAsync"/> finds it.
    /// </summary>
    [JsonPropertyName("pullRequest")]
    public RelationshipDeclaration? PullRequest { get; set; }

    /// <summary>
    /// The earlier build to run again, of type <c>ciBuildRuns</c>.
    /// </summary>
    [JsonPropertyName("buildRun")]
    public RelationshipDeclaration? BuildRun { get; set; }
}
