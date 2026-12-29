using System;
using System.Text.Json.Serialization;
using Enjna.AppStoreConnectApi.Models.Enums;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes that describe a Build Runs resource.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/cibuildrun/attributes-data.dictionary"/>
public sealed class CiBuildRunAttributes
{
    /// <summary>
    /// The number that Xcode Cloud gave the build.
    /// </summary>
    [JsonPropertyName("number")]
    public int? Number { get; set; }

    /// <summary>
    /// When the build was created.
    /// </summary>
    [JsonPropertyName("createdDate")]
    public DateTimeOffset? CreatedDate { get; set; }

    /// <summary>
    /// When the build started.
    /// </summary>
    [JsonPropertyName("startedDate")]
    public DateTimeOffset? StartedDate { get; set; }

    /// <summary>
    /// When the build was done.
    /// </summary>
    [JsonPropertyName("finishedDate")]
    public DateTimeOffset? FinishedDate { get; set; }

    /// <summary>
    /// The commit that the build is of. For a pull request, the newest one of the branch it comes
    /// from. A build that you just started has been seen with every text in it empty.
    /// </summary>
    /// <remarks>
    /// Apple's reference says in one place that only the build of a pull request has it, and in
    /// another that every build does. Its examples have it for other builds too.
    /// </remarks>
    [JsonPropertyName("sourceCommit")]
    public CiBuildRunAttributesSourceCommit? SourceCommit { get; set; }

    /// <summary>
    /// For the build of a pull request, the newest commit of the branch it goes into.
    /// </summary>
    /// <remarks>
    /// Apple's reference says in one place that only the build of a pull request has it, and in
    /// another that every other build has its source commit here. Its examples show both
    /// <c>null</c> and a commit for such a build.
    /// </remarks>
    [JsonPropertyName("destinationCommit")]
    public CiBuildRunAttributesDestinationCommit? DestinationCommit { get; set; }

    /// <summary>
    /// Whether the build is of a pull request. Xcode Cloud then builds the two branches merged, and
    /// not the source commit alone.
    /// </summary>
    [JsonPropertyName("isPullRequestBuild")]
    public bool? IsPullRequestBuild { get; set; }

    /// <summary>
    /// How many errors, warnings and failed tests the build has.
    /// </summary>
    [JsonPropertyName("issueCounts")]
    public CiIssueCounts? IssueCounts { get; set; }

    /// <summary>
    /// How far the build is.
    /// </summary>
    [JsonPropertyName("executionProgress")]
    public CiExecutionProgress? ExecutionProgress { get; set; }

    /// <summary>
    /// How the build ended. It is <c>null</c> until then.
    /// </summary>
    [JsonPropertyName("completionStatus")]
    public CiCompletionStatus? CompletionStatus { get; set; }

    /// <summary>
    /// What started the build.
    /// </summary>
    [JsonPropertyName("startReason")]
    public CiBuildRunStartReason? StartReason { get; set; }

    /// <summary>
    /// Why the build was canceled, if it was.
    /// </summary>
    [JsonPropertyName("cancelReason")]
    public CiBuildRunCancelReason? CancelReason { get; set; }
}
