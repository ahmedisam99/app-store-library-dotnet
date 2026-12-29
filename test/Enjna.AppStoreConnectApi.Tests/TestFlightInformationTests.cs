using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using Enjna.AppStoreConnectApi.Models;
using Enjna.AppStoreConnectApi.Models.Enums;
using Xunit;
using static Enjna.AppStoreConnectApi.Tests.TestUtilities;

namespace Enjna.AppStoreConnectApi.Tests;

public class TestFlightInformationTests
{
    [Fact]
    public async Task ListsWhatTestersReadAboutAnApp()
    {
        var (client, handler) = GetClientWithBody(
            """
            {"data":[{"type":"betaAppLocalizations","id":"318d7ad7-6d08-403d-84f4-1eb8d9ba9071","attributes":{
            "feedbackEmail":"beta@example.com","marketingUrl":"https://example.com/trails","privacyPolicyUrl":"https://example.com/privacy",
            "tvOsPrivacyPolicy":"We keep your trails to ourselves.","description":"Plan a hike with friends.","locale":"en-US"},
            "relationships":{"app":{"links":{
            "self":"https://api.appstoreconnect.apple.com/v1/betaAppLocalizations/318d7ad7-6d08-403d-84f4-1eb8d9ba9071/relationships/app",
            "related":"https://api.appstoreconnect.apple.com/v1/betaAppLocalizations/318d7ad7-6d08-403d-84f4-1eb8d9ba9071/app"}}}}],
            "links":{"self":"https://api.appstoreconnect.apple.com/v1/apps/6446998023/betaAppLocalizations"},
            "meta":{"paging":{"total":1,"limit":200}}}
            """);

        var response = await client.ListBetaAppLocalizationsForAppAsync(
            "6446998023",
            new AppStoreConnectQuery().Limit(200),
            TestContext.Current.CancellationToken);

        Assert.Equal(HttpMethod.Get, handler.CapturedRequest!.Method);
        Assert.Equal(BaseUrl + "/v1/apps/6446998023/betaAppLocalizations?limit=200", handler.CapturedRequest.RequestUri!.ToString());

        var localization = Assert.Single(response.Data);
        Assert.Equal("betaAppLocalizations", localization.Type);
        Assert.Equal("318d7ad7-6d08-403d-84f4-1eb8d9ba9071", localization.Id);
        Assert.EndsWith("/app", localization.Relationships!["app"].Links!.Related);

        var attributes = localization.Attributes!;
        Assert.Equal("beta@example.com", attributes.FeedbackEmail);
        Assert.Equal("https://example.com/trails", attributes.MarketingUrl);
        Assert.Equal("https://example.com/privacy", attributes.PrivacyPolicyUrl);
        Assert.Equal("We keep your trails to ourselves.", attributes.TvOsPrivacyPolicy);
        Assert.Equal("Plan a hike with friends.", attributes.Description);
        Assert.Equal("en-US", attributes.Locale);
    }

    [Fact]
    public async Task AddsALanguage()
    {
        var (client, handler) = GetClientWithBody(
            """{"data":{"type":"betaAppLocalizations","id":"localization-1","attributes":{"locale":"fr-FR","description":"Planifiez une randonnée."}}}""",
            HttpStatusCode.Created);

        var response = await client.CreateBetaAppLocalizationAsync(
            new BetaAppLocalizationCreateRequest
            {
                Data = new BetaAppLocalizationCreateRequestData
                {
                    Attributes = new BetaAppLocalizationCreateRequestDataAttributes
                    {
                        Locale = "fr-FR",
                        Description = "Planifiez une randonnée.",
                        FeedbackEmail = "beta@example.com",
                        MarketingUrl = "https://example.com/fr",
                        PrivacyPolicyUrl = "https://example.com/fr/privacy",
                        TvOsPrivacyPolicy = "Vos randonnées restent privées."
                    },
                    Relationships = new BetaAppLocalizationCreateRequestDataRelationships
                    {
                        App = RelationshipDeclaration.To("apps", "app-1")
                    }
                }
            },
            TestContext.Current.CancellationToken);

        AssertSentJson(
            handler,
            HttpMethod.Post,
            "/v1/betaAppLocalizations",
            """
            {"data":{"type":"betaAppLocalizations","attributes":{"locale":"fr-FR","description":"Planifiez une randonnée.",
            "feedbackEmail":"beta@example.com","marketingUrl":"https://example.com/fr","privacyPolicyUrl":"https://example.com/fr/privacy",
            "tvOsPrivacyPolicy":"Vos randonnées restent privées."},"relationships":{"app":{"data":{"type":"apps","id":"app-1"}}}}}
            """);
        Assert.Equal("localization-1", response.Data.Id);
        Assert.Equal("fr-FR", response.Data.Attributes!.Locale);
    }

    [Fact]
    public async Task ChangesOnlyTheTextThatIsSet()
    {
        var (client, handler) = GetClientWithBody(
            """{"data":{"type":"betaAppLocalizations","id":"localization-1","attributes":{"locale":"en-US","description":"Now with maps."}}}""");

        var response = await client.UpdateBetaAppLocalizationAsync(
            "localization-1",
            new BetaAppLocalizationUpdateRequest
            {
                Data = new BetaAppLocalizationUpdateRequestData
                {
                    Id = "localization-1",
                    Attributes = new BetaAppLocalizationUpdateRequestDataAttributes
                    {
                        Description = "Now with maps.",
                        FeedbackEmail = "maps@example.com"
                    }
                }
            },
            TestContext.Current.CancellationToken);

        AssertSentJson(
            handler,
            HttpMethod.Patch,
            "/v1/betaAppLocalizations/localization-1",
            """
            {"data":{"type":"betaAppLocalizations","id":"localization-1",
            "attributes":{"description":"Now with maps.","feedbackEmail":"maps@example.com"}}}
            """);
        Assert.Equal("Now with maps.", response.Data.Attributes!.Description);
    }

    [Fact]
    public async Task ReadsWhatAppReviewHasToKnow()
    {
        var (client, handler) = GetClientWithBody(
            """
            {"data":{"type":"betaAppReviewDetails","id":"6446998023","attributes":{"contactFirstName":"Johnny","contactLastName":"Appleseed",
            "contactPhone":"+1 555 0100","contactEmail":"johnny@example.com","demoAccountName":"demo@example.com",
            "demoAccountPassword":"not-a-password","demoAccountRequired":true,"notes":"Start on the Trails tab."}},
            "links":{"self":"https://api.appstoreconnect.apple.com/v1/apps/6446998023/betaAppReviewDetail"}}
            """);

        var response = await client.GetBetaAppReviewDetailForAppAsync(
            "6446998023",
            new AppStoreConnectQuery().Fields("betaAppReviewDetails", "contactEmail", "notes"),
            TestContext.Current.CancellationToken);

        Assert.Equal(HttpMethod.Get, handler.CapturedRequest!.Method);
        Assert.Equal(
            BaseUrl + "/v1/apps/6446998023/betaAppReviewDetail?fields[betaAppReviewDetails]=contactEmail,notes",
            handler.CapturedRequest.RequestUri!.ToString());

        Assert.Equal("6446998023", response.Data.Id);

        var attributes = response.Data.Attributes!;
        Assert.Equal("Johnny", attributes.ContactFirstName);
        Assert.Equal("Appleseed", attributes.ContactLastName);
        Assert.Equal("+1 555 0100", attributes.ContactPhone);
        Assert.Equal("johnny@example.com", attributes.ContactEmail);
        Assert.Equal("demo@example.com", attributes.DemoAccountName);
        Assert.Equal("not-a-password", attributes.DemoAccountPassword);
        Assert.True(attributes.DemoAccountRequired);
        Assert.Equal("Start on the Trails tab.", attributes.Notes);
    }

    [Fact]
    public async Task ChangesTheContactAndClearsTheDemoAccount()
    {
        var (client, handler) = GetClientWithBody(
            """{"data":{"type":"betaAppReviewDetails","id":"6446998023","attributes":{"contactFirstName":"Anne","demoAccountRequired":false}}}""");

        var response = await client.UpdateBetaAppReviewDetailAsync(
            "6446998023",
            new BetaAppReviewDetailUpdateRequest
            {
                Data = new BetaAppReviewDetailUpdateRequestData
                {
                    Id = "6446998023",
                    Attributes = new BetaAppReviewDetailUpdateRequestDataAttributes
                    {
                        ContactFirstName = "Anne",
                        ContactLastName = "Johnson",
                        ContactPhone = "+1 555 0101",
                        ContactEmail = "anne@example.com",
                        DemoAccountName = null,
                        DemoAccountPassword = null,
                        DemoAccountRequired = false,
                        Notes = "No account needed."
                    }
                }
            },
            TestContext.Current.CancellationToken);

        AssertSentJson(
            handler,
            HttpMethod.Patch,
            "/v1/betaAppReviewDetails/6446998023",
            """
            {"data":{"type":"betaAppReviewDetails","id":"6446998023","attributes":{"contactFirstName":"Anne","contactLastName":"Johnson",
            "contactPhone":"+1 555 0101","contactEmail":"anne@example.com","demoAccountName":null,"demoAccountPassword":null,
            "demoAccountRequired":false,"notes":"No account needed."}}}
            """);
        Assert.Equal("Anne", response.Data.Attributes!.ContactFirstName);
        Assert.False(response.Data.Attributes.DemoAccountRequired);
    }

    [Fact]
    public async Task ReadsTheLicenseAgreementOfAnApp()
    {
        var (client, handler) = GetClientWithBody(
            """
            {"data":{"type":"betaLicenseAgreements","id":"66237ae8-4920-497d-90f5-3f9acc76ec95",
            "attributes":{"agreementText":"You are testing a pre-release version of this app."}},
            "links":{"self":"https://api.appstoreconnect.apple.com/v1/apps/6446998023/betaLicenseAgreement"}}
            """);

        var response = await client.GetBetaLicenseAgreementForAppAsync(
            "6446998023",
            cancellationToken: TestContext.Current.CancellationToken);

        Assert.Equal(response.Links.Self, handler.CapturedRequest!.RequestUri!.ToString());
        Assert.Equal("66237ae8-4920-497d-90f5-3f9acc76ec95", response.Data.Id);
        Assert.Equal("You are testing a pre-release version of this app.", response.Data.Attributes!.AgreementText);
    }

    [Fact]
    public async Task ChangesTheLicenseAgreement()
    {
        var (client, handler) = GetClientWithBody(
            """{"data":{"type":"betaLicenseAgreements","id":"agreement-1","attributes":{"agreementText":"Please don't share this beta."}}}""");

        var response = await client.UpdateBetaLicenseAgreementAsync(
            "agreement-1",
            new BetaLicenseAgreementUpdateRequest
            {
                Data = new BetaLicenseAgreementUpdateRequestData
                {
                    Id = "agreement-1",
                    Attributes = new BetaLicenseAgreementUpdateRequestDataAttributes { AgreementText = "Please don't share this beta." }
                }
            },
            TestContext.Current.CancellationToken);

        AssertSentJson(
            handler,
            HttpMethod.Patch,
            "/v1/betaLicenseAgreements/agreement-1",
            """{"data":{"type":"betaLicenseAgreements","id":"agreement-1","attributes":{"agreementText":"Please don't share this beta."}}}""");
        Assert.Equal("Please don't share this beta.", response.Data.Attributes!.AgreementText);
    }

    [Fact]
    public async Task NotifiesTheTestersOfABuild()
    {
        var (client, handler) = GetClientWithBody(
            """
            {"data":{"type":"buildBetaNotifications","id":"notification-1",
            "links":{"self":"https://api.appstoreconnect.apple.com/v1/buildBetaNotifications/notification-1"}}}
            """,
            HttpStatusCode.Created);

        var response = await client.CreateBuildBetaNotificationAsync(
            new BuildBetaNotificationCreateRequest
            {
                Data = new BuildBetaNotificationCreateRequestData
                {
                    Relationships = new BuildBetaNotificationCreateRequestDataRelationships
                    {
                        Build = RelationshipDeclaration.To("builds", "build-1")
                    }
                }
            },
            TestContext.Current.CancellationToken);

        AssertSentJson(
            handler,
            HttpMethod.Post,
            "/v1/buildBetaNotifications",
            """{"data":{"type":"buildBetaNotifications","relationships":{"build":{"data":{"type":"builds","id":"build-1"}}}}}""");
        Assert.Equal("buildBetaNotifications", response.Data.Type);
        Assert.Equal("notification-1", response.Data.Id);
        Assert.EndsWith("/notification-1", response.Data.Links!.Self);
    }

    [Fact]
    public async Task ListsTheIconsOfABuild()
    {
        var (client, handler) = GetClientWithBody(
            """
            {"data":[{"type":"buildIcons","id":"icon-1","attributes":{"iconAsset":{
            "templateUrl":"https://example.com/Icon-83.5@2x.png/{w}x{h}bb.{f}","width":167,"height":167},
            "iconType":"APP_STORE","masked":true,"name":"AppIcon"}},
            {"type":"buildIcons","id":"icon-2","attributes":{"iconType":"SOMETHING_NEW"}}],
            "links":{"self":"https://api.appstoreconnect.apple.com/v1/builds/build-1/icons"}}
            """);

        var response = await client.ListIconsForBuildAsync(
            "build-1",
            new AppStoreConnectQuery().Limit(200),
            TestContext.Current.CancellationToken);

        Assert.Equal(BaseUrl + "/v1/builds/build-1/icons?limit=200", handler.CapturedRequest!.RequestUri!.ToString());

        var attributes = response.Data[0].Attributes!;
        Assert.Equal("https://example.com/Icon-83.5@2x.png/{w}x{h}bb.{f}", attributes.IconAsset!.TemplateUrl);
        Assert.Equal(167, attributes.IconAsset.Width);
        Assert.Equal(167, attributes.IconAsset.Height);
        Assert.Equal(IconAssetType.AppStore, attributes.IconType);
        Assert.True(attributes.Masked);
        Assert.Equal("AppIcon", attributes.Name);
        Assert.Equal(IconAssetType._Unmapped, response.Data[1].Attributes!.IconType);
    }

    [Fact]
    public async Task ReadsABundleThatABuildIncludes()
    {
        var (client, _) = GetClientWithBody(
            """
            {"data":{"type":"builds","id":"build-1","relationships":{"buildBundles":{"data":[{"type":"buildBundles","id":"bundle-1"}]}}},
            "included":[{"type":"buildBundles","id":"bundle-1","attributes":{"bundleId":"com.example.Clip","bundleType":"APP_CLIP",
            "sdkBuild":"23A339","platformBuild":"25A353","fileName":"Clip.app","hasSirikit":false,"hasOnDemandResources":true,
            "hasPrerenderedIcon":false,"usesLocationServices":true,"isIosBuildMacAppStoreCompatible":false,"includesSymbols":true,
            "dSYMUrl":"https://example.com/Clip.dSYM.zip","supportedArchitectures":["arm64"],"requiredCapabilities":["arm64"],
            "deviceProtocols":["com.example.compass"],"locales":["en","fr"],
            "entitlements":{"Clip.app/Clip":{"application-identifier":"ABCDE12345.com.example.Clip"}},
            "baDownloadAllowance":3000000000,"baMaxInstallSize":4000000000,"minimumOsVersion":"17.0"}}]}
            """);

        var response = await client.GetBuildAsync(
            "build-1",
            new AppStoreConnectQuery().Include("buildBundles"),
            TestContext.Current.CancellationToken);

        var identifier = Assert.Single(response.Data.Relationships!["buildBundles"].ToMany());
        Assert.True(response.TryGetIncluded<BuildBundle>(identifier.Type, identifier.Id, out var bundle));

        var attributes = bundle.Attributes!;
        Assert.Equal("com.example.Clip", attributes.BundleId);
        Assert.Equal(BuildBundleType.AppClip, attributes.BundleType);
        Assert.Equal("23A339", attributes.SdkBuild);
        Assert.Equal("25A353", attributes.PlatformBuild);
        Assert.Equal("Clip.app", attributes.FileName);
        Assert.False(attributes.HasSirikit);
        Assert.True(attributes.HasOnDemandResources);
        Assert.False(attributes.HasPrerenderedIcon);
        Assert.True(attributes.UsesLocationServices);
        Assert.False(attributes.IsIosBuildMacAppStoreCompatible);
        Assert.True(attributes.IncludesSymbols);
        Assert.Equal("https://example.com/Clip.dSYM.zip", attributes.DSymUrl);
        Assert.Equal(["arm64"], attributes.SupportedArchitectures!);
        Assert.Equal(["arm64"], attributes.RequiredCapabilities!);
        Assert.Equal(["com.example.compass"], attributes.DeviceProtocols!);
        Assert.Equal(["en", "fr"], attributes.Locales!);
        Assert.Equal("ABCDE12345.com.example.Clip", attributes.Entitlements!["Clip.app/Clip"]["application-identifier"]);
        Assert.Equal(3000000000, attributes.BaDownloadAllowance);
        Assert.Equal(4000000000, attributes.BaMaxInstallSize);
        Assert.Equal("17.0", attributes.MinimumOsVersion);
    }

    [Fact]
    public async Task ListsFileSizesThatDoNotFitAnInt()
    {
        var (client, handler) = GetClientWithBody(
            """
            {"data":[{"type":"buildBundleFileSizes","id":"size-1","attributes":{"deviceModel":"iPhone18,1","osVersion":"26.0",
            "downloadBytes":2500000000,"installBytes":3900000000}}],
            "links":{"self":"https://api.appstoreconnect.apple.com/v1/buildBundles/bundle-1/buildBundleFileSizes"}}
            """);

        var response = await client.ListFileSizesForBuildBundleAsync(
            "bundle-1",
            new AppStoreConnectQuery().Limit(200),
            TestContext.Current.CancellationToken);

        Assert.Equal(BaseUrl + "/v1/buildBundles/bundle-1/buildBundleFileSizes?limit=200", handler.CapturedRequest!.RequestUri!.ToString());

        var attributes = Assert.Single(response.Data).Attributes!;
        Assert.Equal("iPhone18,1", attributes.DeviceModel);
        Assert.Equal("26.0", attributes.OsVersion);
        Assert.Equal(2500000000, attributes.DownloadBytes);
        Assert.Equal(3900000000, attributes.InstallBytes);
    }

    [Fact]
    public async Task TakesATesterOffApps()
    {
        await AssertLinkage(
            HttpMethod.Delete,
            "/v1/betaTesters/tester-1/relationships/apps",
            """{"data":[{"type":"apps","id":"app-1"},{"type":"apps","id":"app-2"}]}""",
            (client, token) => client.RemoveAppsFromBetaTesterAsync("tester-1", ["app-1", "app-2"], token));
    }

    [Fact]
    public async Task ListsTheReviewDetailsOfSomeApps()
    {
        var (client, handler) = GetClientWithBody("""{"data":[]}""");

        await client.ListBetaAppReviewDetailsAsync(["app-1", "app-2"], new AppStoreConnectQuery().Limit(5), TestContext.Current.CancellationToken);

        Assert.Equal(BaseUrl + "/v1/betaAppReviewDetails?limit=5&filter[app]=app-1,app-2", handler.CapturedRequest!.RequestUri!.ToString());
    }

    [Fact]
    public async Task ReadsEveryRouteWithItsQuery()
    {
        var query = new AppStoreConnectQuery().Limit(5);

        await AssertList("/v1/betaAppLocalizations", (client, token) => client.ListBetaAppLocalizationsAsync(query, token));
        await AssertList("/v1/betaLicenseAgreements", (client, token) => client.ListBetaLicenseAgreementsAsync(query, token));

        await AssertRead("/v1/betaAppLocalizations/1?include=app", (client, token) => client.GetBetaAppLocalizationAsync("1", new AppStoreConnectQuery().Include("app"), token));
        await AssertRead("/v1/betaAppLocalizations/1/app?fields[apps]=name", (client, token) => client.GetAppForBetaAppLocalizationAsync("1", new AppStoreConnectQuery().Fields("apps", "name"), token));
        await AssertRead("/v1/betaAppReviewDetails/1?include=app", (client, token) => client.GetBetaAppReviewDetailAsync("1", new AppStoreConnectQuery().Include("app"), token));
        await AssertRead("/v1/betaAppReviewDetails/1/app?fields[apps]=name", (client, token) => client.GetAppForBetaAppReviewDetailAsync("1", new AppStoreConnectQuery().Fields("apps", "name"), token));
        await AssertRead("/v1/betaLicenseAgreements/1?include=app", (client, token) => client.GetBetaLicenseAgreementAsync("1", new AppStoreConnectQuery().Include("app"), token));
        await AssertRead("/v1/betaLicenseAgreements/1/app?fields[apps]=name", (client, token) => client.GetAppForBetaLicenseAgreementAsync("1", new AppStoreConnectQuery().Fields("apps", "name"), token));
        await AssertRead("/v1/betaAppReviewSubmissions/1/build?fields[builds]=version", (client, token) => client.GetBuildForBetaAppReviewSubmissionAsync("1", new AppStoreConnectQuery().Fields("builds", "version"), token));
        await AssertRead("/v1/betaBuildLocalizations/1/build?fields[builds]=version", (client, token) => client.GetBuildForBetaBuildLocalizationAsync("1", new AppStoreConnectQuery().Fields("builds", "version"), token));
        await AssertRead("/v1/buildBetaDetails/1/build?include=app", (client, token) => client.GetBuildForBuildBetaDetailAsync("1", new AppStoreConnectQuery().Include("app"), token));
        await AssertRead("/v1/preReleaseVersions/1/app?fields[apps]=name", (client, token) => client.GetAppForPrereleaseVersionAsync("1", new AppStoreConnectQuery().Fields("apps", "name"), token));
    }

    [Fact]
    public async Task ReadsTheIdsOfEveryRelationship()
    {
        var query = new AppStoreConnectQuery().Limit(5);

        await AssertList("/v1/apps/1/relationships/betaAppLocalizations", (client, token) => client.ListBetaAppLocalizationIdsForAppAsync("1", query, token));
        await AssertList("/v1/apps/1/relationships/betaGroups", (client, token) => client.ListBetaGroupIdsForAppAsync("1", query, token));
        await AssertList("/v1/apps/1/relationships/builds", (client, token) => client.ListBuildIdsForAppAsync("1", query, token));
        await AssertList("/v1/apps/1/relationships/preReleaseVersions", (client, token) => client.ListPrereleaseVersionIdsForAppAsync("1", query, token));
        await AssertList("/v1/betaGroups/1/relationships/betaTesters", (client, token) => client.ListBetaTesterIdsForBetaGroupAsync("1", query, token));
        await AssertList("/v1/betaGroups/1/relationships/builds", (client, token) => client.ListBuildIdsForBetaGroupAsync("1", query, token));
        await AssertList("/v1/betaTesters/1/relationships/apps", (client, token) => client.ListAppIdsForBetaTesterAsync("1", query, token));
        await AssertList("/v1/betaTesters/1/relationships/betaGroups", (client, token) => client.ListBetaGroupIdsForBetaTesterAsync("1", query, token));
        await AssertList("/v1/betaTesters/1/relationships/builds", (client, token) => client.ListBuildIdsForBetaTesterAsync("1", query, token));
        await AssertList("/v1/buildBundles/1/relationships/buildBundleFileSizes", (client, token) => client.ListFileSizeIdsForBuildBundleAsync("1", query, token));
        await AssertList("/v1/builds/1/relationships/betaBuildLocalizations", (client, token) => client.ListBetaBuildLocalizationIdsForBuildAsync("1", query, token));
        await AssertList("/v1/builds/1/relationships/icons", (client, token) => client.ListIconIdsForBuildAsync("1", query, token));
        await AssertList("/v1/builds/1/relationships/individualTesters", (client, token) => client.ListIndividualTesterIdsForBuildAsync("1", query, token));
        await AssertList("/v1/preReleaseVersions/1/relationships/builds", (client, token) => client.ListBuildIdsForPrereleaseVersionAsync("1", query, token));

        await AssertRead("/v1/apps/1/relationships/betaAppReviewDetail", (client, token) => client.GetBetaAppReviewDetailIdForAppAsync("1", token));
        await AssertRead("/v1/apps/1/relationships/betaLicenseAgreement", (client, token) => client.GetBetaLicenseAgreementIdForAppAsync("1", token));
        await AssertRead("/v1/betaAppLocalizations/1/relationships/app", (client, token) => client.GetAppIdForBetaAppLocalizationAsync("1", token));
        await AssertRead("/v1/betaAppReviewDetails/1/relationships/app", (client, token) => client.GetAppIdForBetaAppReviewDetailAsync("1", token));
        await AssertRead("/v1/betaAppReviewSubmissions/1/relationships/build", (client, token) => client.GetBuildIdForBetaAppReviewSubmissionAsync("1", token));
        await AssertRead("/v1/betaBuildLocalizations/1/relationships/build", (client, token) => client.GetBuildIdForBetaBuildLocalizationAsync("1", token));
        await AssertRead("/v1/betaGroups/1/relationships/app", (client, token) => client.GetAppIdForBetaGroupAsync("1", token));
        await AssertRead("/v1/betaLicenseAgreements/1/relationships/app", (client, token) => client.GetAppIdForBetaLicenseAgreementAsync("1", token));
        await AssertRead("/v1/buildBetaDetails/1/relationships/build", (client, token) => client.GetBuildIdForBuildBetaDetailAsync("1", token));
        await AssertRead("/v1/builds/1/relationships/app", (client, token) => client.GetAppIdForBuildAsync("1", token));
        await AssertRead("/v1/builds/1/relationships/betaAppReviewSubmission", (client, token) => client.GetBetaAppReviewSubmissionIdForBuildAsync("1", token));
        await AssertRead("/v1/builds/1/relationships/buildBetaDetail", (client, token) => client.GetBetaDetailIdForBuildAsync("1", token));
        await AssertRead("/v1/builds/1/relationships/preReleaseVersion", (client, token) => client.GetPrereleaseVersionIdForBuildAsync("1", token));
        await AssertRead("/v1/preReleaseVersions/1/relationships/app", (client, token) => client.GetAppIdForPrereleaseVersionAsync("1", token));
    }

    [Fact]
    public async Task DeletesALanguageWithoutABody()
    {
        await AssertDelete("/v1/betaAppLocalizations/1", (client, token) => client.DeleteBetaAppLocalizationAsync("1", token));
    }
}
