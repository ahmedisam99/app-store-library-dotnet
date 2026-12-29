using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models.Enums;

/// <summary>
/// Where app information sits on its way through App Review and onto the App Store.
/// </summary>
/// <remarks>
/// You can edit app information while it is <see cref="PrepareForSubmission"/>,
/// <see cref="ReadyForReview"/>, <see cref="Accepted"/>, <see cref="DeveloperRejected"/> or
/// <see cref="Rejected"/>, and only some of it while it is <see cref="WaitingForReview"/>. To
/// change one that is <see cref="InReview"/>, take its version out of review. For one that is
/// <see cref="ReadyForDistribution"/>, create the next App Store version, and edit the app
/// information that comes with it. For one that is <see cref="PendingRelease"/>, take its version
/// out of review on the App Store Connect website, or release it as it is and make the change in
/// the next version.
/// </remarks>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appinfo/attributes-data.dictionary"/>
/// <seealso href="https://developer.apple.com/help/app-store-connect/reference/app-information/app-and-submission-statuses"/>
[JsonConverter(typeof(JsonEnumMemberConverter<AppInfoState>))]
public enum AppInfoState
{
    /// <summary>
    /// Represents a value not yet supported by this version of the library.
    /// </summary>
    _Unmapped,

    /// <summary>
    /// App Review accepted the app information, but not everything submitted with it.
    /// </summary>
    [EnumMember(Value = "ACCEPTED")]
    Accepted,

    /// <summary>
    /// You withdrew the app information from review.
    /// </summary>
    [EnumMember(Value = "DEVELOPER_REJECTED")]
    DeveloperRejected,

    /// <summary>
    /// App Review is reviewing the app information.
    /// </summary>
    [EnumMember(Value = "IN_REVIEW")]
    InReview,

    /// <summary>
    /// The app information is approved, and waits for its version to go live.
    /// </summary>
    [EnumMember(Value = "PENDING_RELEASE")]
    PendingRelease,

    /// <summary>
    /// The app information is being edited, and isn't submitted yet.
    /// </summary>
    [EnumMember(Value = "PREPARE_FOR_SUBMISSION")]
    PrepareForSubmission,

    /// <summary>
    /// The app information is the one that people see on the App Store.
    /// </summary>
    [EnumMember(Value = "READY_FOR_DISTRIBUTION")]
    ReadyForDistribution,

    /// <summary>
    /// The app information is attached to a review submission that isn't submitted yet.
    /// </summary>
    [EnumMember(Value = "READY_FOR_REVIEW")]
    ReadyForReview,

    /// <summary>
    /// App Review rejected the app information.
    /// </summary>
    [EnumMember(Value = "REJECTED")]
    Rejected,

    /// <summary>
    /// Newer app information replaced this one.
    /// </summary>
    [EnumMember(Value = "REPLACED_WITH_NEW_INFO")]
    ReplacedWithNewInfo,

    /// <summary>
    /// The app information is submitted, and waits for App Review.
    /// </summary>
    [EnumMember(Value = "WAITING_FOR_REVIEW")]
    WaitingForReview
}
