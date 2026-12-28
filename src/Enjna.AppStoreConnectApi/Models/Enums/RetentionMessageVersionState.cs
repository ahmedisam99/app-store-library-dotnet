using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models.Enums;

/// <summary>
/// Where a retention message version sits in the App Review workflow.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/retentionmessageversion/attributes-data.dictionary"/>
[JsonConverter(typeof(JsonEnumMemberConverter<RetentionMessageVersionState>))]
public enum RetentionMessageVersionState
{
    /// <summary>
    /// Represents a value not yet supported by this version of the library.
    /// </summary>
    _Unmapped,

    /// <summary>
    /// The version isn't in a review submission yet, so you can still add localizations to it.
    /// </summary>
    [EnumMember(Value = "PREPARE_FOR_SUBMISSION")]
    PrepareForSubmission,

    /// <summary>
    /// The version is attached to a review submission that isn't submitted yet.
    /// </summary>
    [EnumMember(Value = "READY_FOR_REVIEW")]
    ReadyForReview,

    /// <summary>
    /// The review submission was submitted, and the version is queued for App Review.
    /// </summary>
    [EnumMember(Value = "WAITING_FOR_REVIEW")]
    WaitingForReview,

    /// <summary>
    /// App Review is reviewing the version.
    /// </summary>
    [EnumMember(Value = "IN_REVIEW")]
    InReview,

    /// <summary>
    /// You withdrew the version from review.
    /// </summary>
    [EnumMember(Value = "DEVELOPER_REJECTED")]
    DeveloperRejected,

    /// <summary>
    /// App Review rejected the version.
    /// </summary>
    [EnumMember(Value = "REJECTED")]
    Rejected,

    /// <summary>
    /// App Review accepted the version, and it isn't approved yet.
    /// </summary>
    [EnumMember(Value = "ACCEPTED")]
    Accepted,

    /// <summary>
    /// The version is approved. To change its content, create a new version.
    /// </summary>
    [EnumMember(Value = "APPROVED")]
    Approved
}
