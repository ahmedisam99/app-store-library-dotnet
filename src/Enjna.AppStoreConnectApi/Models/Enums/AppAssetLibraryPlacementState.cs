using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models.Enums;

/// <summary>
/// Whether the asset of a placement is processed, and then the review state of the surface it is
/// on, which Apple calls its parent.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appassetlibraryplacementstate"/>
[JsonConverter(typeof(JsonEnumMemberConverter<AppAssetLibraryPlacementState>))]
public enum AppAssetLibraryPlacementState
{
    /// <summary>
    /// Represents a value not yet supported by this version of the library.
    /// </summary>
    _Unmapped,

    /// <summary>
    /// App Store Connect is still processing the asset.
    /// </summary>
    [EnumMember(Value = "ASSET_PROCESSING")]
    AssetProcessing,

    /// <summary>
    /// The placement failed. Read <c>stateDetails</c> to find out why.
    /// </summary>
    [EnumMember(Value = "FAILED")]
    Failed,

    /// <summary>
    /// You are still preparing the surface.
    /// </summary>
    [EnumMember(Value = "PARENT_PREPARE_FOR_SUBMISSION")]
    ParentPrepareForSubmission,

    /// <summary>
    /// The surface is ready for App Review.
    /// </summary>
    [EnumMember(Value = "PARENT_READY_FOR_REVIEW")]
    ParentReadyForReview,

    /// <summary>
    /// The surface is waiting for App Review.
    /// </summary>
    [EnumMember(Value = "PARENT_WAITING_FOR_REVIEW")]
    ParentWaitingForReview,

    /// <summary>
    /// App Review is reviewing the surface.
    /// </summary>
    [EnumMember(Value = "PARENT_IN_REVIEW")]
    ParentInReview,

    /// <summary>
    /// The surface is approved, and can't have new placements.
    /// </summary>
    [EnumMember(Value = "PARENT_APPROVED")]
    ParentApproved
}
