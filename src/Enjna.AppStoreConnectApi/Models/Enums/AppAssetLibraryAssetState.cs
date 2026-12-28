using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models.Enums;

/// <summary>
/// How far a library image or video got through its upload, its processing and App Review.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appassetlibraryassetstate"/>
[JsonConverter(typeof(JsonEnumMemberConverter<AppAssetLibraryAssetState>))]
public enum AppAssetLibraryAssetState
{
    /// <summary>
    /// Represents a value not yet supported by this version of the library.
    /// </summary>
    _Unmapped,

    /// <summary>
    /// App Store Connect reserved the asset and is waiting for you to upload the file and commit
    /// it.
    /// </summary>
    [EnumMember(Value = "AWAITING_UPLOAD")]
    AwaitingUpload,

    /// <summary>
    /// You committed the upload, and App Store Connect is processing the file.
    /// </summary>
    [EnumMember(Value = "UPLOAD_COMPLETE")]
    UploadComplete,

    /// <summary>
    /// App Store Connect couldn't process the file. Read <c>stateDetails</c> to find out why, then
    /// delete the asset and reserve another. This state is final.
    /// </summary>
    [EnumMember(Value = "FAILED")]
    Failed,

    /// <summary>
    /// App Store Connect finished with the file. Apple's guides to the asset library go straight to
    /// <c>PREPARE_FOR_SUBMISSION</c> instead, so don't wait for this state alone.
    /// </summary>
    [EnumMember(Value = "COMPLETE")]
    Complete,

    /// <summary>
    /// App Store Connect processed the file, and the asset is ready to place.
    /// </summary>
    [EnumMember(Value = "PREPARE_FOR_SUBMISSION")]
    PrepareForSubmission,

    /// <summary>
    /// The asset is ready for App Review. It moves through this state and the next ones when you
    /// submit a surface that shows it.
    /// </summary>
    [EnumMember(Value = "READY_FOR_REVIEW")]
    ReadyForReview,

    /// <summary>
    /// The asset is waiting for App Review.
    /// </summary>
    [EnumMember(Value = "WAITING_FOR_REVIEW")]
    WaitingForReview,

    /// <summary>
    /// App Review is reviewing the asset.
    /// </summary>
    [EnumMember(Value = "IN_REVIEW")]
    InReview,

    /// <summary>
    /// App Review accepted the asset, and it isn't approved yet.
    /// </summary>
    [EnumMember(Value = "ACCEPTED")]
    Accepted,

    /// <summary>
    /// The asset is approved. Only an approved asset can be archived.
    /// </summary>
    [EnumMember(Value = "APPROVED")]
    Approved,

    /// <summary>
    /// App Review rejected the asset.
    /// </summary>
    [EnumMember(Value = "REJECTED")]
    Rejected,

    /// <summary>
    /// You retired the asset, so it can't have new placements.
    /// </summary>
    [EnumMember(Value = "ARCHIVED")]
    Archived
}
