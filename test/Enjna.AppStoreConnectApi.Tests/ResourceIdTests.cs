using System.Threading.Tasks;
using Xunit;
using static Enjna.AppStoreConnectApi.Tests.TestUtilities;

namespace Enjna.AppStoreConnectApi.Tests;

/// <summary>
/// The endpoints that return only the IDs of what another endpoint returns in full.
/// </summary>
public class ResourceIdTests
{
    [Fact]
    public async Task ListsTheIdsOfEveryRouteWithItsQuery()
    {
        var query = new AppStoreConnectQuery().Limit(5);

        await AssertList("/v1/alternativeDistributionPackageVersions/1/relationships/deltas", (client, token) => client.ListDeltaIdsForAlternativeDistributionPackageVersionAsync("1", query, token));
        await AssertList("/v1/alternativeDistributionPackageVersions/1/relationships/variants", (client, token) => client.ListVariantIdsForAlternativeDistributionPackageVersionAsync("1", query, token));
        await AssertList("/v1/alternativeDistributionPackages/1/relationships/versions", (client, token) => client.ListVersionIdsForAlternativeDistributionPackageAsync("1", query, token));
        await AssertList("/v1/analyticsReportInstances/1/relationships/segments", (client, token) => client.ListSegmentIdsForAnalyticsReportInstanceAsync("1", query, token));
        await AssertList("/v1/analyticsReportRequests/1/relationships/reports", (client, token) => client.ListReportIdsForAnalyticsReportRequestAsync("1", query, token));
        await AssertList("/v1/analyticsReports/1/relationships/instances", (client, token) => client.ListInstanceIdsForAnalyticsReportAsync("1", query, token));
        await AssertList("/v1/appClipDefaultExperiences/1/relationships/appClipDefaultExperienceLocalizations", (client, token) => client.ListLocalizationIdsForAppClipDefaultExperienceAsync("1", query, token));
        await AssertList("/v1/appClips/1/relationships/appClipAdvancedExperiences", (client, token) => client.ListAdvancedExperienceIdsForAppClipAsync("1", query, token));
        await AssertList("/v1/appClips/1/relationships/appClipDefaultExperiences", (client, token) => client.ListDefaultExperienceIdsForAppClipAsync("1", query, token));
        await AssertList("/v1/apps/1/relationships/analyticsReportRequests", (client, token) => client.ListAnalyticsReportRequestIdsForAppAsync("1", query, token));
        await AssertList("/v1/apps/1/relationships/appClips", (client, token) => client.ListAppClipIdsForAppAsync("1", query, token));
        await AssertList("/v1/apps/1/relationships/appTags", (client, token) => client.ListAppTagIdsForAppAsync("1", query, token));
        await AssertList("/v1/apps/1/relationships/customerReviews", (client, token) => client.ListCustomerReviewIdsForAppAsync("1", query, token));
        await AssertList("/v1/apps/1/relationships/inAppPurchasesV2", (client, token) => client.ListInAppPurchaseIdsForAppAsync("1", query, token));
        await AssertList("/v1/apps/1/relationships/promotedPurchases", (client, token) => client.ListPromotedPurchaseIdsForAppAsync("1", query, token));
        await AssertList("/v1/apps/1/relationships/reviewSubmissions", (client, token) => client.ListReviewSubmissionIdsForAppAsync("1", query, token));
        await AssertList("/v1/apps/1/relationships/subscriptionGroups", (client, token) => client.ListSubscriptionGroupIdsForAppAsync("1", query, token));
        await AssertList("/v1/buildBundles/1/relationships/betaAppClipInvocations", (client, token) => client.ListBetaAppClipInvocationIdsForBuildBundleAsync("1", query, token));
        await AssertList("/v1/bundleIds/1/relationships/bundleIdCapabilities", (client, token) => client.ListCapabilityIdsForBundleIdAsync("1", query, token));
        await AssertList("/v1/bundleIds/1/relationships/profiles", (client, token) => client.ListProfileIdsForBundleIdAsync("1", query, token));
        await AssertList("/v1/ciBuildActions/1/relationships/artifacts", (client, token) => client.ListArtifactIdsForCiBuildActionAsync("1", query, token));
        await AssertList("/v1/ciBuildActions/1/relationships/issues", (client, token) => client.ListIssueIdsForCiBuildActionAsync("1", query, token));
        await AssertList("/v1/ciBuildActions/1/relationships/testResults", (client, token) => client.ListTestResultIdsForCiBuildActionAsync("1", query, token));
        await AssertList("/v1/ciBuildRuns/1/relationships/actions", (client, token) => client.ListActionIdsForCiBuildRunAsync("1", query, token));
        await AssertList("/v1/ciBuildRuns/1/relationships/builds", (client, token) => client.ListBuildIdsForCiBuildRunAsync("1", query, token));
        await AssertList("/v1/ciMacOsVersions/1/relationships/xcodeVersions", (client, token) => client.ListXcodeVersionIdsForCiMacOsVersionAsync("1", query, token));
        await AssertList("/v1/ciProducts/1/relationships/additionalRepositories", (client, token) => client.ListAdditionalRepositoryIdsForCiProductAsync("1", query, token));
        await AssertList("/v1/ciProducts/1/relationships/buildRuns", (client, token) => client.ListBuildRunIdsForCiProductAsync("1", query, token));
        await AssertList("/v1/ciProducts/1/relationships/primaryRepositories", (client, token) => client.ListPrimaryRepositoryIdsForCiProductAsync("1", query, token));
        await AssertList("/v1/ciProducts/1/relationships/workflows", (client, token) => client.ListWorkflowIdsForCiProductAsync("1", query, token));
        await AssertList("/v1/ciWorkflows/1/relationships/buildRuns", (client, token) => client.ListBuildRunIdsForCiWorkflowAsync("1", query, token));
        await AssertList("/v1/ciXcodeVersions/1/relationships/macOsVersions", (client, token) => client.ListMacOsVersionIdsForCiXcodeVersionAsync("1", query, token));
        await AssertList("/v1/inAppPurchaseAvailabilities/1/relationships/availableTerritories", (client, token) => client.ListAvailableTerritoryIdsForInAppPurchaseAvailabilityAsync("1", query, token));
        await AssertList("/v1/inAppPurchaseOfferCodes/1/relationships/customCodes", (client, token) => client.ListCustomCodeIdsForInAppPurchaseOfferCodeAsync("1", query, token));
        await AssertList("/v1/inAppPurchaseOfferCodes/1/relationships/oneTimeUseCodes", (client, token) => client.ListOneTimeUseCodeIdsForInAppPurchaseOfferCodeAsync("1", query, token));
        await AssertList("/v1/inAppPurchaseOfferCodes/1/relationships/prices", (client, token) => client.ListPriceIdsForInAppPurchaseOfferCodeAsync("1", query, token));
        await AssertList("/v1/inAppPurchasePricePoints/1/relationships/equalizations", (client, token) => client.ListEqualizationIdsForInAppPurchasePricePointAsync("1", query, token));
        await AssertList("/v1/inAppPurchasePriceSchedules/1/relationships/automaticPrices", (client, token) => client.ListAutomaticPriceIdsForInAppPurchasePriceScheduleAsync("1", query, token));
        await AssertList("/v1/inAppPurchasePriceSchedules/1/relationships/manualPrices", (client, token) => client.ListManualPriceIdsForInAppPurchasePriceScheduleAsync("1", query, token));
        await AssertList("/v1/inAppPurchaseVersions/1/relationships/images", (client, token) => client.ListImageIdsForInAppPurchaseVersionAsync("1", query, token));
        await AssertList("/v1/inAppPurchaseVersions/1/relationships/localizations", (client, token) => client.ListLocalizationIdsForInAppPurchaseVersionAsync("1", query, token));
        await AssertList("/v1/merchantIds/1/relationships/certificates", (client, token) => client.ListCertificateIdsForMerchantIdAsync("1", query, token));
        await AssertList("/v1/passTypeIds/1/relationships/certificates", (client, token) => client.ListCertificateIdsForPassTypeIdAsync("1", query, token));
        await AssertList("/v1/profiles/1/relationships/certificates", (client, token) => client.ListCertificateIdsForProfileAsync("1", query, token));
        await AssertList("/v1/profiles/1/relationships/devices", (client, token) => client.ListDeviceIdsForProfileAsync("1", query, token));
        await AssertList("/v1/reviewSubmissions/1/relationships/items", (client, token) => client.ListItemIdsForReviewSubmissionAsync("1", query, token));
        await AssertList("/v1/scmProviders/1/relationships/repositories", (client, token) => client.ListRepositoryIdsForScmProviderAsync("1", query, token));
        await AssertList("/v1/scmRepositories/1/relationships/gitReferences", (client, token) => client.ListGitReferenceIdsForScmRepositoryAsync("1", query, token));
        await AssertList("/v1/scmRepositories/1/relationships/pullRequests", (client, token) => client.ListPullRequestIdsForScmRepositoryAsync("1", query, token));
        await AssertList("/v1/subscriptionGroupVersions/1/relationships/localizations", (client, token) => client.ListLocalizationIdsForSubscriptionGroupVersionAsync("1", query, token));
        await AssertList("/v1/subscriptionGroups/1/relationships/subscriptions", (client, token) => client.ListSubscriptionIdsForSubscriptionGroupAsync("1", query, token));
        await AssertList("/v1/subscriptionGroups/1/relationships/versions", (client, token) => client.ListVersionIdsForSubscriptionGroupAsync("1", query, token));
        await AssertList("/v1/subscriptionOfferCodes/1/relationships/customCodes", (client, token) => client.ListCustomCodeIdsForSubscriptionOfferCodeAsync("1", query, token));
        await AssertList("/v1/subscriptionOfferCodes/1/relationships/oneTimeUseCodes", (client, token) => client.ListOneTimeUseCodeIdsForSubscriptionOfferCodeAsync("1", query, token));
        await AssertList("/v1/subscriptionOfferCodes/1/relationships/prices", (client, token) => client.ListPriceIdsForSubscriptionOfferCodeAsync("1", query, token));
        await AssertList("/v1/subscriptionPlanAvailabilities/1/relationships/availableTerritories", (client, token) => client.ListAvailableTerritoryIdsForSubscriptionPlanAvailabilityAsync("1", query, token));
        await AssertList("/v1/subscriptionPricePoints/1/relationships/equalizations", (client, token) => client.ListEqualizationIdsForSubscriptionPricePointAsync("1", query, token));
        await AssertList("/v1/subscriptionPromotionalOffers/1/relationships/prices", (client, token) => client.ListPriceIdsForSubscriptionPromotionalOfferAsync("1", query, token));
        await AssertList("/v1/subscriptionVersions/1/relationships/images", (client, token) => client.ListImageIdsForSubscriptionVersionAsync("1", query, token));
        await AssertList("/v1/subscriptionVersions/1/relationships/localizations", (client, token) => client.ListLocalizationIdsForSubscriptionVersionAsync("1", query, token));
        await AssertList("/v1/subscriptions/1/relationships/introductoryOffers", (client, token) => client.ListIntroductoryOfferIdsForSubscriptionAsync("1", query, token));
        await AssertList("/v1/subscriptions/1/relationships/offerCodes", (client, token) => client.ListOfferCodeIdsForSubscriptionAsync("1", query, token));
        await AssertList("/v1/subscriptions/1/relationships/planAvailabilities", (client, token) => client.ListPlanAvailabilityIdsForSubscriptionAsync("1", query, token));
        await AssertList("/v1/subscriptions/1/relationships/pricePoints", (client, token) => client.ListPricePointIdsForSubscriptionAsync("1", query, token));
        await AssertList("/v1/subscriptions/1/relationships/prices", (client, token) => client.ListPriceIdsForSubscriptionAsync("1", query, token));
        await AssertList("/v1/subscriptions/1/relationships/promotionalOffers", (client, token) => client.ListPromotionalOfferIdsForSubscriptionAsync("1", query, token));
        await AssertList("/v1/subscriptions/1/relationships/versions", (client, token) => client.ListVersionIdsForSubscriptionAsync("1", query, token));
        await AssertList("/v1/subscriptions/1/relationships/winBackOffers", (client, token) => client.ListWinBackOfferIdsForSubscriptionAsync("1", query, token));
        await AssertList("/v1/userInvitations/1/relationships/visibleApps", (client, token) => client.ListVisibleAppIdsForUserInvitationAsync("1", query, token));
        await AssertList("/v1/users/1/relationships/visibleApps", (client, token) => client.ListVisibleAppIdsForUserAsync("1", query, token));
        await AssertList("/v1/winBackOffers/1/relationships/prices", (client, token) => client.ListPriceIdsForWinBackOfferAsync("1", query, token));
        await AssertList("/v2/inAppPurchases/1/relationships/offerCodes", (client, token) => client.ListOfferCodeIdsForInAppPurchaseAsync("1", query, token));
        await AssertList("/v2/inAppPurchases/1/relationships/pricePoints", (client, token) => client.ListPricePointIdsForInAppPurchaseAsync("1", query, token));
        await AssertList("/v2/inAppPurchases/1/relationships/versions", (client, token) => client.ListVersionIdsForInAppPurchaseAsync("1", query, token));
    }

    [Fact]
    public async Task ReadsTheIdOfEveryRoute()
    {
        await AssertRead("/v1/appClipDefaultExperienceLocalizations/1/relationships/appClipHeaderImage", (client, token) => client.GetHeaderImageIdForAppClipDefaultExperienceLocalizationAsync("1", token));
        await AssertRead("/v1/appClipDefaultExperiences/1/relationships/appClipAppStoreReviewDetail", (client, token) => client.GetAppStoreReviewDetailIdForAppClipDefaultExperienceAsync("1", token));
        await AssertRead("/v1/appClipDefaultExperiences/1/relationships/releaseWithAppStoreVersion", (client, token) => client.GetAppStoreVersionIdForAppClipDefaultExperienceAsync("1", token));
        await AssertRead("/v1/appStoreVersions/1/relationships/alternativeDistributionPackage", (client, token) => client.GetAlternativeDistributionPackageIdForAppStoreVersionAsync("1", token));
        await AssertRead("/v1/appStoreVersions/1/relationships/appClipDefaultExperience", (client, token) => client.GetAppClipDefaultExperienceIdForAppStoreVersionAsync("1", token));
        await AssertRead("/v1/apps/1/relationships/alternativeDistributionKey", (client, token) => client.GetAlternativeDistributionKeyIdForAppAsync("1", token));
        await AssertRead("/v1/apps/1/relationships/ciProduct", (client, token) => client.GetCiProductIdForAppAsync("1", token));
        await AssertRead("/v1/apps/1/relationships/marketplaceSearchDetail", (client, token) => client.GetMarketplaceSearchDetailIdForAppAsync("1", token));
        await AssertRead("/v1/apps/1/relationships/subscriptionGracePeriod", (client, token) => client.GetSubscriptionGracePeriodIdForAppAsync("1", token));
        await AssertRead("/v1/buildBundles/1/relationships/appClipDomainCacheStatus", (client, token) => client.GetAppClipDomainCacheStatusIdForBuildBundleAsync("1", token));
        await AssertRead("/v1/buildBundles/1/relationships/appClipDomainDebugStatus", (client, token) => client.GetAppClipDomainDebugStatusIdForBuildBundleAsync("1", token));
        await AssertRead("/v1/bundleIds/1/relationships/app", (client, token) => client.GetAppIdForBundleIdAsync("1", token));
        await AssertRead("/v1/certificates/1/relationships/passTypeId", (client, token) => client.GetPassTypeIdIdForCertificateAsync("1", token));
        await AssertRead("/v1/ciBuildActions/1/relationships/buildRun", (client, token) => client.GetBuildRunIdForCiBuildActionAsync("1", token));
        await AssertRead("/v1/ciProducts/1/relationships/app", (client, token) => client.GetAppIdForCiProductAsync("1", token));
        await AssertRead("/v1/ciWorkflows/1/relationships/repository", (client, token) => client.GetRepositoryIdForCiWorkflowAsync("1", token));
        await AssertRead("/v1/customerReviews/1/relationships/response", (client, token) => client.GetResponseIdForCustomerReviewAsync("1", token));
        await AssertRead("/v1/inAppPurchasePriceSchedules/1/relationships/baseTerritory", (client, token) => client.GetBaseTerritoryIdForInAppPurchasePriceScheduleAsync("1", token));
        await AssertRead("/v1/inAppPurchaseVersions/1/relationships/image", (client, token) => client.GetImageIdForInAppPurchaseVersionAsync("1", token));
        await AssertRead("/v1/profiles/1/relationships/bundleId", (client, token) => client.GetBundleIdIdForProfileAsync("1", token));
        await AssertRead("/v1/subscriptionVersions/1/relationships/image", (client, token) => client.GetImageIdForSubscriptionVersionAsync("1", token));
        await AssertRead("/v1/subscriptions/1/relationships/appStoreReviewScreenshot", (client, token) => client.GetAppStoreReviewScreenshotIdForSubscriptionAsync("1", token));
        await AssertRead("/v1/subscriptions/1/relationships/promotedPurchase", (client, token) => client.GetPromotedPurchaseIdForSubscriptionAsync("1", token));
        await AssertRead("/v2/inAppPurchases/1/relationships/appStoreReviewScreenshot", (client, token) => client.GetAppStoreReviewScreenshotIdForInAppPurchaseAsync("1", token));
        await AssertRead("/v2/inAppPurchases/1/relationships/content", (client, token) => client.GetContentIdForInAppPurchaseAsync("1", token));
        await AssertRead("/v2/inAppPurchases/1/relationships/iapPriceSchedule", (client, token) => client.GetPriceScheduleIdForInAppPurchaseAsync("1", token));
        await AssertRead("/v2/inAppPurchases/1/relationships/inAppPurchaseAvailability", (client, token) => client.GetAvailabilityIdForInAppPurchaseAsync("1", token));
        await AssertRead("/v2/inAppPurchases/1/relationships/promotedPurchase", (client, token) => client.GetPromotedPurchaseIdForInAppPurchaseAsync("1", token));
    }
}
