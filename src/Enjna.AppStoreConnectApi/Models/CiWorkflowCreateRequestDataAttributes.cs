using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes of the request body that creates a workflow.
/// </summary>
/// <remarks>
/// <para>
/// Set the start conditions you want, and leave out the rest. For a workflow that starts only by
/// hand, set <see cref="ManualBranchStartCondition"/>, <see cref="ManualTagStartCondition"/> or
/// <see cref="ManualPullRequestStartCondition"/>, and none of the other four.
/// </para>
/// <para>
/// Don't set an empty one, since Apple doesn't say what that means. For every branch, set
/// <see cref="CiBranchPatterns.IsAllMatch"/> in its <c>Source</c>. Apple doesn't say either whether
/// a workflow can have no start condition at all.
/// </para>
/// </remarks>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/ciworkflowcreaterequest/data-data.dictionary/attributes-data.dictionary"/>
public sealed class CiWorkflowCreateRequestDataAttributes
{
    /// <summary>
    /// The name of the workflow. This attribute is required.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name { get; set; }

    /// <summary>
    /// What the workflow is for. This attribute is required.
    /// </summary>
    [JsonPropertyName("description")]
    public required string Description { get; set; }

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
    /// What the workflow does, such as running the tests and archiving the app. This attribute is
    /// required.
    /// </summary>
    [JsonPropertyName("actions")]
    public required CiAction[] Actions { get; set; }

    /// <summary>
    /// Whether the workflow is active. With <c>true</c>, the next change that meets a start
    /// condition starts a build. This attribute is required.
    /// </summary>
    [JsonPropertyName("isEnabled")]
    public required bool IsEnabled { get; set; }

    /// <summary>
    /// Whether only people with the Account Holder, Admin or App Manager role can change the
    /// workflow. Everyone on the team can still start it. Apple doesn't say what this means for an
    /// API key.
    /// </summary>
    [JsonPropertyName("isLockedForEditing")]
    public bool? IsLockedForEditing { get; set; }

    /// <summary>
    /// Whether every build starts without cached data. That takes much longer, which costs compute
    /// hours. Apple requires it for a workflow that sends builds to external testers. This
    /// attribute is required.
    /// </summary>
    [JsonPropertyName("clean")]
    public required bool Clean { get; set; }

    /// <summary>
    /// The path of the Xcode project or workspace in the repository, such as
    /// <c>MyApp.xcodeproj</c>. This attribute is required.
    /// </summary>
    [JsonPropertyName("containerFilePath")]
    public required string ContainerFilePath { get; set; }
}
