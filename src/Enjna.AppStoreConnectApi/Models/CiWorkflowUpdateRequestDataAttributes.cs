using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes of the request body that changes a workflow.
/// </summary>
/// <remarks>
/// <para>
/// A start condition that you don't assign stays, and one that you set to <c>null</c> goes away. So
/// for a workflow that starts only by hand, set <see cref="BranchStartCondition"/>,
/// <see cref="TagStartCondition"/>, <see cref="PullRequestStartCondition"/> and
/// <see cref="ScheduledStartCondition"/> to <c>null</c>, and set a manual one. Apple's reference
/// doesn't describe the <c>null</c>, but it has been seen to work.
/// </para>
/// <para>
/// Apple doesn't say whether it keeps the parts of a start condition that you leave out. So take
/// the one you read, change it, and send all of it. Assign only the ones you change: if you read
/// the workflow with <c>Fields</c>, the others are <c>null</c>.
/// </para>
/// <para>
/// A value that this version doesn't know reads as <c>_Unmapped</c>, and sending that throws. This
/// goes for a start condition as well as for the actions. Change one that has such a value in Xcode
/// or App Store Connect.
/// </para>
/// </remarks>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/ciworkflowupdaterequest/data-data.dictionary/attributes-data.dictionary"/>
public sealed class CiWorkflowUpdateRequestDataAttributes : AttributeChangeSet
{
    /// <summary>
    /// The name of the workflow.
    /// </summary>
    [JsonPropertyName("name")]
    public string? Name { get => Get<string?>(); set => Set(value); }

    /// <summary>
    /// What the workflow is for.
    /// </summary>
    [JsonPropertyName("description")]
    public string? Description { get => Get<string?>(); set => Set(value); }

    /// <summary>
    /// Starts a build when a branch changes. <c>null</c> removes it.
    /// </summary>
    [JsonPropertyName("branchStartCondition")]
    public CiBranchStartCondition? BranchStartCondition { get => Get<CiBranchStartCondition?>(); set => Set(value); }

    /// <summary>
    /// Starts a build when a tag is created or changes. <c>null</c> removes it.
    /// </summary>
    [JsonPropertyName("tagStartCondition")]
    public CiTagStartCondition? TagStartCondition { get => Get<CiTagStartCondition?>(); set => Set(value); }

    /// <summary>
    /// Starts a build when a pull request is opened or changes. <c>null</c> removes it.
    /// </summary>
    [JsonPropertyName("pullRequestStartCondition")]
    public CiPullRequestStartCondition? PullRequestStartCondition { get => Get<CiPullRequestStartCondition?>(); set => Set(value); }

    /// <summary>
    /// Starts a build on a schedule. <c>null</c> removes it.
    /// </summary>
    [JsonPropertyName("scheduledStartCondition")]
    public CiScheduledStartCondition? ScheduledStartCondition { get => Get<CiScheduledStartCondition?>(); set => Set(value); }

    /// <summary>
    /// Lets people, and the API, start a build of a branch. <c>null</c> removes it.
    /// </summary>
    [JsonPropertyName("manualBranchStartCondition")]
    public CiManualBranchStartCondition? ManualBranchStartCondition { get => Get<CiManualBranchStartCondition?>(); set => Set(value); }

    /// <summary>
    /// Lets people, and the API, start a build of a tag. <c>null</c> removes it.
    /// </summary>
    [JsonPropertyName("manualTagStartCondition")]
    public CiManualTagStartCondition? ManualTagStartCondition { get => Get<CiManualTagStartCondition?>(); set => Set(value); }

    /// <summary>
    /// Lets people, and the API, start a build of a pull request. <c>null</c> removes it.
    /// </summary>
    [JsonPropertyName("manualPullRequestStartCondition")]
    public CiManualPullRequestStartCondition? ManualPullRequestStartCondition { get => Get<CiManualPullRequestStartCondition?>(); set => Set(value); }

    /// <summary>
    /// All the actions of the workflow from now on. An action has no ID, so there is no way to
    /// change only one: read the workflow, change its list, and send all of it. An action that
    /// isn't in the list is gone. Leave this unassigned to keep them all.
    /// </summary>
    /// <remarks>
    /// <c>null</c> throws, so that a workflow you read without its actions can't clear them.
    /// </remarks>
    /// <exception cref="ArgumentNullException">Thrown when the value is <c>null</c>.</exception>
    [DisallowNull]
    [JsonPropertyName("actions")]
    public CiAction[]? Actions { get => Get<CiAction[]?>(); set => Set(value ?? throw new ArgumentNullException(nameof(value))); }

    /// <summary>
    /// <c>false</c> deactivates the workflow. It keeps its builds and their artifacts, and starts
    /// no more. <c>true</c> activates it again.
    /// </summary>
    [JsonPropertyName("isEnabled")]
    public bool? IsEnabled { get => Get<bool?>(); set => Set(value); }

    /// <summary>
    /// Whether only people with the Account Holder, Admin or App Manager role can change the
    /// workflow. Everyone on the team can still start it. Apple doesn't say what this means for an
    /// API key.
    /// </summary>
    [JsonPropertyName("isLockedForEditing")]
    public bool? IsLockedForEditing { get => Get<bool?>(); set => Set(value); }

    /// <summary>
    /// Whether every build starts without cached data. That takes much longer, which costs compute
    /// hours. Apple requires it for a workflow that sends builds to external testers.
    /// </summary>
    [JsonPropertyName("clean")]
    public bool? Clean { get => Get<bool?>(); set => Set(value); }

    /// <summary>
    /// The path of the Xcode project or workspace in the repository, such as
    /// <c>MyApp.xcodeproj</c>.
    /// </summary>
    [JsonPropertyName("containerFilePath")]
    public string? ContainerFilePath { get => Get<string?>(); set => Set(value); }
}
