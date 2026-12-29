using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models.Enums;

/// <summary>
/// Where an App Store version experiment sits on its way through App Review and to its end.
/// </summary>
/// <remarks>
/// None of these says that the experiment is running. Look at
/// <see cref="AppStoreVersionExperimentV2Attributes.StartDate"/> and
/// <see cref="AppStoreVersionExperimentV2Attributes.EndDate"/> for that.
/// </remarks>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appstoreversionexperimentv2/attributes-data.dictionary"/>
[JsonConverter(typeof(JsonEnumMemberConverter<AppStoreVersionExperimentState>))]
public enum AppStoreVersionExperimentState
{
    /// <summary>
    /// Represents a value not yet supported by this version of the library.
    /// </summary>
    _Unmapped,

    /// <summary>
    /// You are setting up the experiment.
    /// </summary>
    [EnumMember(Value = "PREPARE_FOR_SUBMISSION")]
    PrepareForSubmission,

    /// <summary>
    /// The experiment is in a review submission that you haven't submitted yet.
    /// </summary>
    [EnumMember(Value = "READY_FOR_REVIEW")]
    ReadyForReview,

    /// <summary>
    /// You submitted the experiment, and App Review hasn't started on it.
    /// </summary>
    [EnumMember(Value = "WAITING_FOR_REVIEW")]
    WaitingForReview,

    /// <summary>
    /// App Review is reviewing the experiment.
    /// </summary>
    [EnumMember(Value = "IN_REVIEW")]
    InReview,

    /// <summary>
    /// App Review accepted the experiment, but not everything submitted with it. Fix or remove the
    /// rejected items to move on.
    /// </summary>
    [EnumMember(Value = "ACCEPTED")]
    Accepted,

    /// <summary>
    /// App Review approved the experiment.
    /// </summary>
    [EnumMember(Value = "APPROVED")]
    Approved,

    /// <summary>
    /// App Review rejected the experiment. You can edit it and submit it again.
    /// </summary>
    [EnumMember(Value = "REJECTED")]
    Rejected,

    /// <summary>
    /// The experiment ran to its end.
    /// </summary>
    [EnumMember(Value = "COMPLETED")]
    Completed,

    /// <summary>
    /// The experiment was stopped before its end.
    /// </summary>
    [EnumMember(Value = "STOPPED")]
    Stopped
}
