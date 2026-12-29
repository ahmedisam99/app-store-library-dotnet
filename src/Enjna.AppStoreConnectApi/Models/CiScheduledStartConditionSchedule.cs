using System.Text.Json.Serialization;
using Enjna.AppStoreConnectApi.Models.Enums;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// When a schedule starts a build.
/// </summary>
/// <remarks>
/// Apple doesn't say which members each <see cref="Frequency"/> needs.
/// </remarks>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/cischeduledstartcondition/schedule-data.dictionary"/>
public sealed class CiScheduledStartConditionSchedule : CiWorkflowPart
{
    /// <summary>
    /// How often to start a build.
    /// </summary>
    [JsonPropertyName("frequency")]
    public CiScheduledStartConditionFrequency? Frequency { get; set; }

    /// <summary>
    /// The days to start a build on.
    /// </summary>
    [JsonPropertyName("days")]
    public CiScheduledStartConditionDay[]? Days { get; set; }

    /// <summary>
    /// The hour to start a build at.
    /// </summary>
    [JsonPropertyName("hour")]
    public int? Hour { get; set; }

    /// <summary>
    /// The minute to start a build at.
    /// </summary>
    [JsonPropertyName("minute")]
    public int? Minute { get; set; }

    /// <summary>
    /// The time zone of <see cref="Hour"/> and <see cref="Minute"/>. Apple doesn't say how to write
    /// it, so look at a workflow that has a schedule.
    /// </summary>
    [JsonPropertyName("timezone")]
    public string? TimeZone { get; set; }
}
