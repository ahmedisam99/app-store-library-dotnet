using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models.Enums;

/// <summary>
/// What happened to an app that has a webhook.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/webhookeventtype"/>
[JsonConverter(typeof(JsonEnumMemberConverter<WebhookEventType>))]
public enum WebhookEventType
{
    /// <summary>
    /// Represents a value not yet supported by this version of the library.
    /// </summary>
    _Unmapped,

    /// <summary>
    /// An App Store version has a new state, such as in review.
    /// </summary>
    [EnumMember(Value = "APP_STORE_VERSION_APP_VERSION_STATE_UPDATED")]
    AppStoreVersionAppVersionStateUpdated,

    /// <summary>
    /// The upload of a build has a new state, such as complete.
    /// </summary>
    [EnumMember(Value = "BUILD_UPLOAD_STATE_UPDATED")]
    BuildUploadStateUpdated,

    /// <summary>
    /// A build has a new state in external testing, such as approved.
    /// </summary>
    [EnumMember(Value = "BUILD_BETA_DETAIL_EXTERNAL_BUILD_STATE_UPDATED")]
    BuildBetaDetailExternalBuildStateUpdated,

    /// <summary>
    /// A tester sent feedback about a crash.
    /// </summary>
    [EnumMember(Value = "BETA_FEEDBACK_CRASH_SUBMISSION_CREATED")]
    BetaFeedbackCrashSubmissionCreated,

    /// <summary>
    /// A tester sent feedback with screenshots.
    /// </summary>
    [EnumMember(Value = "BETA_FEEDBACK_SCREENSHOT_SUBMISSION_CREATED")]
    BetaFeedbackScreenshotSubmissionCreated,

    /// <summary>
    /// An asset pack version has a new state while App Store Connect processes it, such as failed.
    /// If the processing succeeds, expect
    /// <see cref="BackgroundAssetVersionInternalBetaReleaseCreated"/>.
    /// </summary>
    [EnumMember(Value = "BACKGROUND_ASSET_VERSION_STATE_UPDATED")]
    BackgroundAssetVersionStateUpdated,

    /// <summary>
    /// App Store Connect processed an asset pack version, which is ready to submit for review.
    /// </summary>
    [EnumMember(Value = "BACKGROUND_ASSET_VERSION_INTERNAL_BETA_RELEASE_CREATED")]
    BackgroundAssetVersionInternalBetaReleaseCreated,

    /// <summary>
    /// TestFlight App Review rejected an asset pack version, or testers outside your team can get
    /// it.
    /// </summary>
    [EnumMember(Value = "BACKGROUND_ASSET_VERSION_EXTERNAL_BETA_RELEASE_STATE_UPDATED")]
    BackgroundAssetVersionExternalBetaReleaseStateUpdated,

    /// <summary>
    /// App Review rejected an asset pack version, or it is live on the App Store.
    /// </summary>
    [EnumMember(Value = "BACKGROUND_ASSET_VERSION_APP_STORE_RELEASE_STATE_UPDATED")]
    BackgroundAssetVersionAppStoreReleaseStateUpdated,

    /// <summary>
    /// An app that your marketplace distributes has a new version.
    /// </summary>
    [EnumMember(Value = "ALTERNATIVE_DISTRIBUTION_PACKAGE_VERSION_CREATED")]
    AlternativeDistributionPackageVersionCreated,

    /// <summary>
    /// The availability of an app that your marketplace distributes changed.
    /// </summary>
    [EnumMember(Value = "ALTERNATIVE_DISTRIBUTION_PACKAGE_AVAILABLE_UPDATED")]
    AlternativeDistributionPackageAvailableUpdated,

    /// <summary>
    /// The territories where your marketplace can distribute an app changed.
    /// </summary>
    [EnumMember(Value = "ALTERNATIVE_DISTRIBUTION_TERRITORY_AVAILABILITY_UPDATED")]
    AlternativeDistributionTerritoryAvailabilityUpdated
}
