using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models.Enums;

/// <summary>
/// Where an App Store version sits on its way through App Review and onto the App Store.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appversionstate"/>
[JsonConverter(typeof(JsonEnumMemberConverter<AppVersionState>))]
public enum AppVersionState
{
    /// <summary>
    /// Represents a value not yet supported by this version of the library.
    /// </summary>
    _Unmapped,

    /// <summary>
    /// App Review accepted the version.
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
