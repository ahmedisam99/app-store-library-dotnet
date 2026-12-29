using System;
using System.Text.Json.Serialization;
using Enjna.AppStoreConnectApi.Models.Enums;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes that describe a Build Actions resource.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/cibuildaction/attributes-data.dictionary"/>
public sealed class CiBuildActionAttributes
{
    /// <summary>
    /// The name of the action, such as <c>Archive iOS</c>.
    /// </summary>
    [JsonPropertyName("name")]
    public string? Name { get; set; }

    /// <summary>
    /// What the action does.
    /// </summary>
    [JsonPropertyName("actionType")]
    public CiActionType? ActionType { get; set; }

    /// <summary>
    /// When the action started.
    /// </summary>
    [JsonPropertyName("startedDate")]
    public DateTimeOffset? StartedDate { get; set; }

    /// <summary>
    /// When the action was done.
    /// </summary>
    [JsonPropertyName("finishedDate")]
    public DateTimeOffset? FinishedDate { get; set; }

    /// <summary>
    /// How many errors, warnings and failed tests the action has.
    /// </summary>
    [JsonPropertyName("issueCounts")]
    public CiIssueCounts? IssueCounts { get; set; }

    /// <summary>
    /// How far the action is.
    /// </summary>
    [JsonPropertyName("executionProgress")]
    public CiExecutionProgress? ExecutionProgress { get; set; }

    /// <summary>
    /// How the action ended. It is <c>null</c> until then.
    /// </summary>
    [JsonPropertyName("completionStatus")]
    public CiCompletionStatus? CompletionStatus { get; set; }

    /// <summary>
    /// Whether the build fails when the action does. If not, a build can succeed although the
    /// action failed.
    /// </summary>
    [JsonPropertyName("isRequiredToPass")]
    public bool? IsRequiredToPass { get; set; }
}
