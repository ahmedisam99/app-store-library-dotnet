using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models.Enums;

/// <summary>
/// Where an App Store version sits on its way through App Review and onto the App Store.
/// </summary>
/// <remarks>
/// You can edit a version while it is <see cref="PrepareForSubmission"/>,
/// <see cref="ReadyForReview"/>, <see cref="WaitingForExportCompliance"/>, <see cref="Accepted"/>,
/// <see cref="InvalidBinary"/>, <see cref="DeveloperRejected"/>, <see cref="Rejected"/> or
/// <see cref="MetadataRejected"/>, and only some of it while it is <see cref="WaitingForReview"/>.
/// Once you submit it, its build can't change unless you take it out of review or App Review sends
/// it back. Its screenshots and app previews can't change while it is <see cref="ReadyForReview"/>
/// or <see cref="WaitingForReview"/>. The promotional text, the copyright and the details for App
/// Review can change in any state.
/// </remarks>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appversionstate"/>
/// <seealso href="https://developer.apple.com/help/app-store-connect/reference/app-information/app-and-submission-statuses"/>
[JsonConverter(typeof(JsonEnumMemberConverter<AppVersionState>))]
public enum AppVersionState
{
    /// <summary>
    /// Represents a value not yet supported by this version of the library.
    /// </summary>
    _Unmapped,

    /// <summary>
    /// App Review accepted the version, but not everything submitted with it. Fix or remove the
    /// rejected items before it can go live.
    /// </summary>
    [EnumMember(Value = "ACCEPTED")]
    Accepted,

    /// <summary>
    /// You withdrew the version from review.
    /// </summary>
    [EnumMember(Value = "DEVELOPER_REJECTED")]
    DeveloperRejected,

    /// <summary>
    /// App Review is reviewing the version.
    /// </summary>
    [EnumMember(Value = "IN_REVIEW")]
    InReview,

    /// <summary>
    /// The build of the version isn't valid.
    /// </summary>
    [EnumMember(Value = "INVALID_BINARY")]
    InvalidBinary,

    /// <summary>
    /// App Review rejected the metadata of the version.
    /// </summary>
    [EnumMember(Value = "METADATA_REJECTED")]
    MetadataRejected,

    /// <summary>
    /// The version is approved, and waits for Apple to release it.
    /// </summary>
    [EnumMember(Value = "PENDING_APPLE_RELEASE")]
    PendingAppleRelease,

    /// <summary>
    /// The version is approved, and waits for you to release it.
    /// </summary>
    [EnumMember(Value = "PENDING_DEVELOPER_RELEASE")]
    PendingDeveloperRelease,

    /// <summary>
    /// The version is being edited, and isn't submitted yet.
    /// </summary>
    [EnumMember(Value = "PREPARE_FOR_SUBMISSION")]
    PrepareForSubmission,

    /// <summary>
    /// Apple is processing the approved version for distribution.
    /// </summary>
    [EnumMember(Value = "PROCESSING_FOR_DISTRIBUTION")]
    ProcessingForDistribution,

    /// <summary>
    /// The version is ready for distribution.
    /// </summary>
    [EnumMember(Value = "READY_FOR_DISTRIBUTION")]
    ReadyForDistribution,

    /// <summary>
    /// The version is attached to a review submission that isn't submitted yet.
    /// </summary>
    [EnumMember(Value = "READY_FOR_REVIEW")]
    ReadyForReview,

    /// <summary>
    /// App Review rejected the version.
    /// </summary>
    [EnumMember(Value = "REJECTED")]
    Rejected,

    /// <summary>
    /// A newer version replaced this one.
    /// </summary>
    [EnumMember(Value = "REPLACED_WITH_NEW_VERSION")]
    ReplacedWithNewVersion,

    /// <summary>
    /// The version waits for Apple to check its export compliance.
    /// </summary>
    [EnumMember(Value = "WAITING_FOR_EXPORT_COMPLIANCE")]
    WaitingForExportCompliance,

    /// <summary>
    /// The version is submitted, and waits for App Review.
    /// </summary>
    [EnumMember(Value = "WAITING_FOR_REVIEW")]
    WaitingForReview
}
