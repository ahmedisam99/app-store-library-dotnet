using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models.Enums;

/// <summary>
/// Where an asset pack version is on its way to people on the App Store.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/backgroundassetversionappstorereleasestate"/>
[JsonConverter(typeof(JsonEnumMemberConverter<BackgroundAssetVersionAppStoreReleaseState>))]
public enum BackgroundAssetVersionAppStoreReleaseState
{
    /// <summary>
    /// Represents a value not yet supported by this version of the library.
    /// </summary>
    _Unmapped,

    /// <summary>
    /// You can submit the version to App Review.
    /// </summary>
    [EnumMember(Value = "PREPARE_FOR_SUBMISSION")]
    PrepareForSubmission,

    /// <summary>
    /// The version is in a review submission that you haven't submitted yet.
    /// </summary>
    [EnumMember(Value = "READY_FOR_REVIEW")]
    ReadyForReview,

    /// <summary>
    /// The version is waiting for App Review.
    /// </summary>
    [EnumMember(Value = "WAITING_FOR_REVIEW")]
    WaitingForReview,

    /// <summary>
    /// App Review is reviewing the version. To take it out, cancel the submission.
    /// </summary>
    [EnumMember(Value = "IN_REVIEW")]
    InReview,

    /// <summary>
    /// App Review accepted the version, but rejected something else in the submission. Fix or
    /// remove that first.
    /// </summary>
    [EnumMember(Value = "ACCEPTED")]
    Accepted,

    /// <summary>
    /// App Review rejected the version.
    /// </summary>
    [EnumMember(Value = "REJECTED")]
    Rejected,

    /// <summary>
    /// The version is approved, and goes live within 24 hours.
    /// </summary>
    [EnumMember(Value = "PROCESSING_FOR_DISTRIBUTION")]
    ProcessingForDistribution,

    /// <summary>
    /// The version is live on the App Store.
    /// </summary>
    [EnumMember(Value = "READY_FOR_DISTRIBUTION")]
    ReadyForDistribution,

    /// <summary>
    /// A newer version is live on the App Store.
    /// </summary>
    [EnumMember(Value = "SUPERSEDED")]
    Superseded
}
