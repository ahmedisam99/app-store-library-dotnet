using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models.Enums;

/// <summary>
/// Where an asset pack version is on its way to testers outside your team.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/backgroundassetversionexternalbetareleasestate"/>
[JsonConverter(typeof(JsonEnumMemberConverter<BackgroundAssetVersionExternalBetaReleaseState>))]
public enum BackgroundAssetVersionExternalBetaReleaseState
{
    /// <summary>
    /// Represents a value not yet supported by this version of the library.
    /// </summary>
    _Unmapped,

    /// <summary>
    /// You can submit the version to TestFlight App Review.
    /// </summary>
    [EnumMember(Value = "READY_FOR_BETA_SUBMISSION")]
    ReadyForBetaSubmission,

    /// <summary>
    /// The version is waiting for TestFlight App Review.
    /// </summary>
    [EnumMember(Value = "WAITING_FOR_REVIEW")]
    WaitingForReview,

    /// <summary>
    /// TestFlight App Review is reviewing the version.
    /// </summary>
    [EnumMember(Value = "IN_REVIEW")]
    InReview,

    /// <summary>
    /// TestFlight App Review rejected the version, which can't be tested externally anymore. Upload
    /// another one.
    /// </summary>
    [EnumMember(Value = "REJECTED")]
    Rejected,

    /// <summary>
    /// The version is approved, and Apple is getting it ready for testers.
    /// </summary>
    [EnumMember(Value = "PROCESSING_FOR_TESTING")]
    ProcessingForTesting,

    /// <summary>
    /// TestFlight uses this version for external testing.
    /// </summary>
    [EnumMember(Value = "READY_FOR_TESTING")]
    ReadyForTesting,

    /// <summary>
    /// A newer version took its place.
    /// </summary>
    [EnumMember(Value = "SUPERSEDED")]
    Superseded
}
