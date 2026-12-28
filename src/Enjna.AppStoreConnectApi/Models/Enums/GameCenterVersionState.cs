using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models.Enums;

/// <summary>
/// Where a version of an achievement, a leaderboard, a leaderboard set, an activity, or a challenge
/// sits on its way through App Review and into the game.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecenterversionstate"/>
[JsonConverter(typeof(JsonEnumMemberConverter<GameCenterVersionState>))]
public enum GameCenterVersionState
{
    /// <summary>
    /// Represents a value not yet supported by this version of the library.
    /// </summary>
    _Unmapped,

    /// <summary>
    /// The version is being edited, and isn't in a review submission yet.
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
    /// App Review accepted the version.
    /// </summary>
    [EnumMember(Value = "ACCEPTED")]
    Accepted,

    /// <summary>
    /// The version is accepted, and isn't live yet.
    /// </summary>
    [EnumMember(Value = "PENDING_RELEASE")]
    PendingRelease,

    /// <summary>
    /// The version is the one players see.
    /// </summary>
    [EnumMember(Value = "LIVE")]
    Live,

    /// <summary>
    /// A newer version replaced this one.
    /// </summary>
    [EnumMember(Value = "REPLACED_WITH_NEW_VERSION")]
    ReplacedWithNewVersion
}
