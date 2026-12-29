using System;
using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes that describe a Workflows resource.
/// </summary>
/// <remarks>
/// A start condition that the workflow doesn't have is <c>null</c>.
/// </remarks>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/ciworkflow/attributes-data.dictionary"/>
public sealed class CiWorkflowAttributes
{
    /// <summary>
    /// The name of the workflow.
    /// </summary>
    [JsonPropertyName("name")]
    public string? Name { get; set; }

    /// <summary>
    /// What the workflow is for.
    /// </summary>
    [JsonPropertyName("description")]
    public string? Description { get; set; }

    /// <summary>
    /// Starts a build when a branch changes.
    /// </summary>
    [JsonPropertyName("branchStartCondition")]
    public CiBranchStartCondition? BranchStartCondition { get; set; }

    /// <summary>
    /// Starts a build when a tag is created or changes.
    /// </summary>
    [JsonPropertyName("tagStartCondition")]
    public CiTagStartCondition? TagStartCondition { get; set; }

    /// <summary>
    /// Starts a build when a pull request is opened or changes.
    /// </summary>
    [JsonPropertyName("pullRequestStartCondition")]
    public CiPullRequestStartCondition? PullRequestStartCondition { get; set; }

    /// <summary>
    /// Starts a build on a schedule.
    /// </summary>
    [JsonPropertyName("scheduledStartCondition")]
    public CiScheduledStartCondition? ScheduledStartCondition { get; set; }

    /// <summary>
    /// Lets people, and the API, start a build of a branch.
    /// </summary>
    [JsonPropertyName("manualBranchStartCondition")]
    public CiManualBranchStartCondition? ManualBranchStartCondition { get; set; }

    /// <summary>
    /// Lets people, and the API, start a build of a tag.
    /// </summary>
    [JsonPropertyName("manualTagStartCondition")]
    public CiManualTagStartCondition? ManualTagStartCondition { get; set; }

    /// <summary>
    /// Lets people, and the API, start a build of a pull request.
    /// </summary>
    [JsonPropertyName("manualPullRequestStartCondition")]
    public CiManualPullRequestStartCondition? ManualPullRequestStartCondition { get; set; }

    /// <summary>
    /// What the workflow does, such as running the tests and archiving the app.
    /// </summary>
    [JsonPropertyName("actions")]
    public CiAction[]? Actions { get; set; }

    /// <summary>
    /// Whether the workflow is active. A deactivated one starts no builds.
    /// </summary>
    [JsonPropertyName("isEnabled")]
    public bool? IsEnabled { get; set; }

    /// <summary>
    /// Whether only people with the Account Holder, Admin or App Manager role can change the
    /// workflow. Everyone on the team can still start it. Apple doesn't say what this means for an
    /// API key.
    /// </summary>
    [JsonPropertyName("isLockedForEditing")]
    public bool? IsLockedForEditing { get; set; }

    /// <summary>
    /// Whether every build starts without cached data. That takes much longer, which costs compute
    /// hours. Apple requires it for a workflow that sends builds to external testers.
    /// </summary>
    [JsonPropertyName("clean")]
    public bool? Clean { get; set; }

    /// <summary>
    /// The path of the Xcode project or workspace in the repository, such as
    /// <c>MyApp.xcodeproj</c>.
    /// </summary>
    [JsonPropertyName("containerFilePath")]
    public string? ContainerFilePath { get; set; }

    /// <summary>
    /// When the workflow was last changed.
    /// </summary>
    [JsonPropertyName("lastModifiedDate")]
    public DateTimeOffset? LastModifiedDate { get; set; }
}
