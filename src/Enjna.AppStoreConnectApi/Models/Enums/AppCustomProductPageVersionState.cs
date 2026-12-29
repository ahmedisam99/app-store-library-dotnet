using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models.Enums;

/// <summary>
/// Where a custom product page version sits on its way through App Review and onto the App Store.
/// </summary>
/// <remarks>
/// Apple doesn't let you change a version while it is under review, or once it is approved. To
/// change an approved page, create another version.
/// </remarks>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appcustomproductpageversion/attributes-data.dictionary"/>
[JsonConverter(typeof(JsonEnumMemberConverter<AppCustomProductPageVersionState>))]
public enum AppCustomProductPageVersionState
{
    /// <summary>
    /// Represents a value not yet supported by this version of the library.
    /// </summary>
    _Unmapped,

    /// <summary>
    /// You are editing the version.
    /// </summary>
    [EnumMember(Value = "PREPARE_FOR_SUBMISSION")]
    PrepareForSubmission,

    /// <summary>
    /// The version is in a review submission that you haven't submitted yet.
    /// </summary>
    [EnumMember(Value = "READY_FOR_REVIEW")]
    ReadyForReview,

    /// <summary>
    /// You submitted the version, and App Review hasn't started on it.
    /// </summary>
    [EnumMember(Value = "WAITING_FOR_REVIEW")]
    WaitingForReview,

    /// <summary>
    /// App Review is reviewing the version.
    /// </summary>
    [EnumMember(Value = "IN_REVIEW")]
    InReview,

    /// <summary>
    /// App Review accepted the version, but not everything submitted with it. Fix or remove the
    /// rejected items before the version can go live.
    /// </summary>
    [EnumMember(Value = "ACCEPTED")]
    Accepted,

    /// <summary>
    /// App Review approved the version, and it is the one people see while the page is visible.
    /// </summary>
    [EnumMember(Value = "APPROVED")]
    Approved,

    /// <summary>
    /// A newer version took the place of this one.
    /// </summary>
    [EnumMember(Value = "REPLACED_WITH_NEW_VERSION")]
    ReplacedWithNewVersion,

    /// <summary>
    /// App Review rejected the version. You can edit it and submit it again.
    /// </summary>
    [EnumMember(Value = "REJECTED")]
    Rejected
}
