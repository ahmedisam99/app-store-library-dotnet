using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// Starts a build on a schedule.
/// </summary>
/// <remarks>
/// A workflow can have one start condition of each kind, side by side, and a change that meets one
/// of them starts a build.
/// </remarks>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/cischeduledstartcondition"/>
/// <seealso href="https://developer.apple.com/documentation/xcode/configuring-start-conditions"/>
public sealed class CiScheduledStartCondition : CiWorkflowPart
{
    /// <summary>
    /// The branches to build. Set it in a request.
    /// </summary>
    [JsonPropertyName("source")]
    public CiBranchPatterns? Source { get; set; }

    /// <summary>
    /// When to start a build. Set it in a request.
    /// </summary>
    [JsonPropertyName("schedule")]
    public CiScheduledStartConditionSchedule? Schedule { get; set; }
}
