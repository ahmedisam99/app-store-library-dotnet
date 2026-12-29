using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using Enjna.AppStoreConnectApi.Models;
using Enjna.AppStoreConnectApi.Models.Enums;
using Xunit;
using static Enjna.AppStoreConnectApi.Tests.TestUtilities;

namespace Enjna.AppStoreConnectApi.Tests;

public class BundleIdTests
{
    [Fact]
    public async Task ListsTheBundleIdsWithTheirCapabilities()
    {
        var (client, handler) = GetClientWithBody(
            """
            {"data":[{"type":"bundleIds","id":"bundle-1","attributes":{"name":"Trails","platform":"UNIVERSAL",
            "identifier":"com.example.trails","seedId":"TEAMID1234"},
            "relationships":{"bundleIdCapabilities":{"data":[{"type":"bundleIdCapabilities","id":"capability-1"}]}}}],
            "included":[{"type":"bundleIdCapabilities","id":"capability-1","attributes":{"capabilityType":"MAPS","settings":null}}],
            "links":{"self":"https://api.appstoreconnect.apple.com/v1/bundleIds"},"meta":{"paging":{"total":1,"limit":200}}}
            """);

        var response = await client.ListBundleIdsAsync(
            new AppStoreConnectQuery().Filter("identifier", "com.example.trails").Include("bundleIdCapabilities").Limit(200),
            TestContext.Current.CancellationToken);

        Assert.Equal(HttpMethod.Get, handler.CapturedRequest!.Method);
        Assert.Equal(
            BaseUrl + "/v1/bundleIds?filter[identifier]=com.example.trails&include=bundleIdCapabilities&limit=200",
            handler.CapturedRequest.RequestUri!.ToString());

        var bundleId = Assert.Single(response.Data);
        Assert.Equal("bundleIds", bundleId.Type);
        Assert.Equal("bundle-1", bundleId.Id);
        Assert.Equal("Trails", bundleId.Attributes!.Name);
        Assert.Equal(BundleIdPlatform.Universal, bundleId.Attributes.Platform);
        Assert.Equal("com.example.trails", bundleId.Attributes.Identifier);
        Assert.Equal("TEAMID1234", bundleId.Attributes.SeedId);

        var linkage = Assert.Single(bundleId.Relationships!["bundleIdCapabilities"].ToMany());
        Assert.True(response.TryGetIncluded<BundleIdCapability>(linkage.Type, linkage.Id, out var capability));
        Assert.Equal(CapabilityType.Maps, capability.Attributes!.CapabilityType);
        Assert.Null(capability.Attributes.Settings);
    }

    [Fact]
    public async Task ReadsABundleIdOfAPlatformAppleDoesNotDocument()
    {
        var (client, handler) = GetClientWithBody(
            """{"data":{"type":"bundleIds","id":"bundle-1","attributes":{"name":"Trails","platform":"SERVICES","identifier":"com.example.trails"}}}""");

        var response = await client.GetBundleIdAsync(
            "bundle-1",
            new AppStoreConnectQuery().Fields("bundleIds", "name", "platform", "identifier"),
            TestContext.Current.CancellationToken);

        Assert.Equal(HttpMethod.Get, handler.CapturedRequest!.Method);
        Assert.Equal(BaseUrl + "/v1/bundleIds/bundle-1?fields[bundleIds]=name,platform,identifier", handler.CapturedRequest.RequestUri!.ToString());
        Assert.Equal(BundleIdPlatform._Unmapped, response.Data.Attributes!.Platform);
        Assert.Equal("com.example.trails", response.Data.Attributes.Identifier);
    }

    [Fact]
    public async Task RegistersABundleId()
    {
        var (client, handler) = GetClientWithBody(
            """{"data":{"type":"bundleIds","id":"bundle-1","attributes":{"name":"Trails","platform":"UNIVERSAL","identifier":"com.example.trails"}}}""",
            HttpStatusCode.Created);

        var response = await client.CreateBundleIdAsync(
            new BundleIdCreateRequest
            {
                Data = new BundleIdCreateRequestData
                {
                    Attributes = new BundleIdCreateRequestDataAttributes
                    {
                        Name = "Trails",
                        Platform = BundleIdPlatform.Ios,
                        Identifier = "com.example.trails",
                        SeedId = "TEAMID1234"
                    }
                }
            },
            TestContext.Current.CancellationToken);

        AssertSentJson(
            handler,
            HttpMethod.Post,
            "/v1/bundleIds",
            """
            {"data":{"type":"bundleIds","attributes":{"name":"Trails","platform":"IOS","identifier":"com.example.trails","seedId":"TEAMID1234"}}}
            """);
        Assert.Equal("bundle-1", response.Data.Id);
        Assert.Equal(BundleIdPlatform.Universal, response.Data.Attributes!.Platform);
    }

    [Fact]
    public async Task RenamesABundleId()
    {
        var (client, handler) = GetClientWithBody(
            """{"data":{"type":"bundleIds","id":"bundle-1","attributes":{"name":"Trails 2"}}}""");

        var response = await client.UpdateBundleIdAsync(
            "bundle-1",
            new BundleIdUpdateRequest
            {
                Data = new BundleIdUpdateRequestData
                {
                    Id = "bundle-1",
                    Attributes = new BundleIdUpdateRequestDataAttributes { Name = "Trails 2" }
                }
            },
            TestContext.Current.CancellationToken);

        AssertSentJson(
            handler,
            HttpMethod.Patch,
            "/v1/bundleIds/bundle-1",
            """{"data":{"type":"bundleIds","id":"bundle-1","attributes":{"name":"Trails 2"}}}""");
        Assert.Equal("Trails 2", response.Data.Attributes!.Name);
    }

    [Fact]
    public async Task ReadsTheAppOfABundleId()
    {
        var (client, handler) = GetClientWithBody(
            """{"data":{"type":"apps","id":"123456789","attributes":{"name":"Trails","bundleId":"com.example.trails"}}}""");

        var response = await client.GetAppForBundleIdAsync(
            "bundle-1",
            new AppStoreConnectQuery().Fields("apps", "name", "bundleId"),
            TestContext.Current.CancellationToken);

        Assert.Equal(HttpMethod.Get, handler.CapturedRequest!.Method);
        Assert.Equal(BaseUrl + "/v1/bundleIds/bundle-1/app?fields[apps]=name,bundleId", handler.CapturedRequest.RequestUri!.ToString());
        Assert.Equal("123456789", response.Data.Id);
        Assert.Equal("com.example.trails", response.Data.Attributes!.BundleId);
    }

    [Fact]
    public async Task ListsTheCapabilitiesOfABundleIdWithTheirSettings()
    {
        var (client, handler) = GetClientWithBody(
            """
            {"data":[{"type":"bundleIdCapabilities","id":"capability-1","attributes":{"capabilityType":"ICLOUD","settings":[
            {"key":"ICLOUD_VERSION","name":"iCloud version","description":"The kind of support.","enabledByDefault":true,"visible":true,
            "allowedInstances":"SINGLE","minInstances":1,"options":[
            {"key":"XCODE_5","name":"Xcode 5","description":"Without CloudKit.","enabledByDefault":false,"enabled":false,"supportsWildcard":true},
            {"key":"XCODE_6"}]}]}},
            {"type":"bundleIdCapabilities","id":"capability-2","attributes":{"capabilityType":"APP_ATTEST","settings":[
            {"key":"SOMETHING_NEW","allowedInstances":"SOMETHING_NEW","options":[{"key":"SOMETHING_NEW","enabled":true}]}]}}],
            "links":{"self":"https://api.appstoreconnect.apple.com/v1/bundleIds/bundle-1/bundleIdCapabilities"}}
            """);

        var response = await client.ListCapabilitiesForBundleIdAsync(
            "bundle-1",
            new AppStoreConnectQuery().Fields("bundleIdCapabilities", "capabilityType", "settings"),
            TestContext.Current.CancellationToken);

        Assert.Equal(HttpMethod.Get, handler.CapturedRequest!.Method);
        Assert.Equal(
            BaseUrl + "/v1/bundleIds/bundle-1/bundleIdCapabilities?fields[bundleIdCapabilities]=capabilityType,settings",
            handler.CapturedRequest.RequestUri!.ToString());
        Assert.Equal(2, response.Data.Length);

        var icloud = response.Data[0];
        Assert.Equal("bundleIdCapabilities", icloud.Type);
        Assert.Equal("capability-1", icloud.Id);
        Assert.Equal(CapabilityType.Icloud, icloud.Attributes!.CapabilityType);

        var setting = Assert.Single(icloud.Attributes.Settings!);
        Assert.Equal(CapabilitySettingKey.IcloudVersion, setting.Key);
        Assert.Equal("iCloud version", setting.Name);
        Assert.Equal("The kind of support.", setting.Description);
        Assert.True(setting.EnabledByDefault);
        Assert.True(setting.Visible);
        Assert.Equal(CapabilitySettingAllowedInstances.Single, setting.AllowedInstances);
        Assert.Equal(1, setting.MinInstances);

        Assert.Equal(2, setting.Options!.Length);
        Assert.Equal(CapabilityOptionKey.Xcode5, setting.Options[0].Key);
        Assert.Equal("Xcode 5", setting.Options[0].Name);
        Assert.Equal("Without CloudKit.", setting.Options[0].Description);
        Assert.False(setting.Options[0].EnabledByDefault);
        Assert.False(setting.Options[0].Enabled);
        Assert.True(setting.Options[0].SupportsWildcard);
        Assert.Equal(CapabilityOptionKey.Xcode6, setting.Options[1].Key);
        Assert.Null(setting.Options[1].Enabled);

        var unknown = response.Data[1].Attributes!;
        Assert.Equal(CapabilityType._Unmapped, unknown.CapabilityType);
        Assert.Equal(CapabilitySettingKey._Unmapped, unknown.Settings![0].Key);
        Assert.Equal(CapabilitySettingAllowedInstances._Unmapped, unknown.Settings[0].AllowedInstances);
        Assert.Equal(CapabilityOptionKey._Unmapped, unknown.Settings[0].Options![0].Key);
    }

    [Fact]
    public async Task TurnsOnACapabilityWithASetting()
    {
        var (client, handler) = GetClientWithBody(
            """{"data":{"type":"bundleIdCapabilities","id":"capability-1","attributes":{"capabilityType":"APPLE_ID_AUTH"}}}""",
            HttpStatusCode.Created);

        var response = await client.CreateBundleIdCapabilityAsync(
            new BundleIdCapabilityCreateRequest
            {
                Data = new BundleIdCapabilityCreateRequestData
                {
                    Attributes = new BundleIdCapabilityCreateRequestDataAttributes
                    {
                        CapabilityType = CapabilityType.AppleIdAuth,
                        Settings =
                        [
                            new CapabilitySetting
                            {
                                Key = CapabilitySettingKey.AppleIdAuthAppConsent,
                                Options = [new CapabilityOption { Key = CapabilityOptionKey.PrimaryAppConsent, Enabled = true }]
                            }
                        ]
                    },
                    Relationships = new BundleIdCapabilityCreateRequestDataRelationships
                    {
                        BundleId = RelationshipDeclaration.To("bundleIds", "bundle-1")
                    }
                }
            },
            TestContext.Current.CancellationToken);

        AssertSentJson(
            handler,
            HttpMethod.Post,
            "/v1/bundleIdCapabilities",
            """
            {"data":{"type":"bundleIdCapabilities","attributes":{"capabilityType":"APPLE_ID_AUTH","settings":[
            {"key":"APPLE_ID_AUTH_APP_CONSENT","options":[{"key":"PRIMARY_APP_CONSENT","enabled":true}]}]},
            "relationships":{"bundleId":{"data":{"type":"bundleIds","id":"bundle-1"}}}}}
            """);
        Assert.Equal("capability-1", response.Data.Id);
        Assert.Equal(CapabilityType.AppleIdAuth, response.Data.Attributes!.CapabilityType);
    }

    [Fact]
    public async Task ChangesTheSettingsOfACapability()
    {
        var (client, handler) = GetClientWithBody(
            """{"data":{"type":"bundleIdCapabilities","id":"capability-1","attributes":{"capabilityType":"DATA_PROTECTION"}}}""");

        var response = await client.UpdateBundleIdCapabilityAsync(
            "capability-1",
            new BundleIdCapabilityUpdateRequest
            {
                Data = new BundleIdCapabilityUpdateRequestData
                {
                    Id = "capability-1",
                    Attributes = new BundleIdCapabilityUpdateRequestDataAttributes
                    {
                        CapabilityType = CapabilityType.DataProtection,
                        Settings =
                        [
                            new CapabilitySetting
                            {
                                Key = CapabilitySettingKey.DataProtectionPermissionLevel,
                                Options = [new CapabilityOption { Key = CapabilityOptionKey.CompleteProtection, Enabled = true }]
                            }
                        ]
                    }
                }
            },
            TestContext.Current.CancellationToken);

        AssertSentJson(
            handler,
            HttpMethod.Patch,
            "/v1/bundleIdCapabilities/capability-1",
            """
            {"data":{"type":"bundleIdCapabilities","id":"capability-1","attributes":{"capabilityType":"DATA_PROTECTION","settings":[
            {"key":"DATA_PROTECTION_PERMISSION_LEVEL","options":[{"key":"COMPLETE_PROTECTION","enabled":true}]}]}}}
            """);
        Assert.Equal(CapabilityType.DataProtection, response.Data.Attributes!.CapabilityType);
    }

    [Fact]
    public async Task DeletesABundleIdAndACapability()
    {
        await AssertDelete("/v1/bundleIds/1", (client, token) => client.DeleteBundleIdAsync("1", token));
        await AssertDelete("/v1/bundleIdCapabilities/1", (client, token) => client.DeleteBundleIdCapabilityAsync("1", token));
    }
}
