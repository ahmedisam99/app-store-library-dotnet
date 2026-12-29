using System;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Enjna.AppStoreConnectApi.Models;
using Enjna.AppStoreConnectApi.Models.Enums;
using Xunit;
using static Enjna.AppStoreConnectApi.Tests.TestUtilities;

namespace Enjna.AppStoreConnectApi.Tests;

public class ProfileTests
{
    [Fact]
    public async Task ListsTheProfilesAndKeepsOneWithAStateAppleDoesNotDocument()
    {
        var (client, handler) = GetClientWithBody(
            """
            {"data":[{"type":"profiles","id":"profile-1","attributes":{"name":"Trails App Store","platform":"IOS","profileType":"IOS_APP_STORE",
            "profileState":"ACTIVE","profileContent":"bWFkZSB1cA==","uuid":"00000000-0000-0000-0000-000000000001",
            "createdDate":"2026-12-29T10:00:00.000+00:00","expirationDate":"2027-12-29T10:00:00.000+00:00"},
            "relationships":{"bundleId":{"data":{"type":"bundleIds","id":"bundle-1"}},
            "certificates":{"data":[{"type":"certificates","id":"certificate-1"}]},"devices":{"data":[{"type":"devices","id":"device-1"}]}}},
            {"type":"profiles","id":"profile-2","attributes":{"name":"Trails old","profileType":"SOMETHING_NEW","profileState":"EXPIRED"}}],
            "included":[{"type":"bundleIds","id":"bundle-1","attributes":{"identifier":"com.example.trails"}},
            {"type":"certificates","id":"certificate-1","attributes":{"certificateType":"DISTRIBUTION"}},
            {"type":"devices","id":"device-1","attributes":{"name":"Test device 1"}}],
            "links":{"self":"https://api.appstoreconnect.apple.com/v1/profiles"},"meta":{"paging":{"total":2,"limit":200}}}
            """);

        var response = await client.ListProfilesAsync(
            new AppStoreConnectQuery().Filter("name", "Trails").Include("bundleId", "certificates", "devices").Limit("devices", 50).Limit(200),
            TestContext.Current.CancellationToken);

        Assert.Equal(HttpMethod.Get, handler.CapturedRequest!.Method);
        Assert.Equal(
            BaseUrl + "/v1/profiles?filter[name]=Trails&include=bundleId,certificates,devices&limit[devices]=50&limit=200",
            handler.CapturedRequest.RequestUri!.ToString());
        Assert.Equal(2, response.Data.Length);

        var profile = response.Data[0];
        Assert.Equal("profiles", profile.Type);
        Assert.Equal("profile-1", profile.Id);
        Assert.Equal("Trails App Store", profile.Attributes!.Name);
        Assert.Equal(BundleIdPlatform.Ios, profile.Attributes.Platform);
        Assert.Equal(ProfileType.IosAppStore, profile.Attributes.ProfileType);
        Assert.Equal(ProfileState.Active, profile.Attributes.ProfileState);
        Assert.Equal("made up", Encoding.UTF8.GetString(Convert.FromBase64String(profile.Attributes.ProfileContent!)));
        Assert.Equal("00000000-0000-0000-0000-000000000001", profile.Attributes.Uuid);
        Assert.Equal(DateTimeOffset.Parse("2026-12-29T10:00:00Z"), profile.Attributes.CreatedDate);
        Assert.Equal(DateTimeOffset.Parse("2027-12-29T10:00:00Z"), profile.Attributes.ExpirationDate);

        Assert.True(response.TryGetIncluded<BundleId>("bundleIds", profile.Relationships!["bundleId"].ToOne()!.Id, out var bundleId));
        Assert.Equal("com.example.trails", bundleId.Attributes!.Identifier);
        Assert.True(response.TryGetIncluded<Certificate>("certificates", profile.Relationships["certificates"].ToMany()[0].Id, out var certificate));
        Assert.Equal(CertificateType.Distribution, certificate.Attributes!.CertificateType);
        Assert.True(response.TryGetIncluded<Device>("devices", profile.Relationships["devices"].ToMany()[0].Id, out var device));
        Assert.Equal("Test device 1", device.Attributes!.Name);

        var expired = response.Data[1].Attributes!;
        Assert.Equal("Trails old", expired.Name);
        Assert.Equal(ProfileType._Unmapped, expired.ProfileType);
        Assert.Equal(ProfileState._Unmapped, expired.ProfileState);
    }

    [Fact]
    public async Task CreatesAProfileForTheAppStore()
    {
        var (client, handler) = GetClientWithBody(
            """{"data":{"type":"profiles","id":"profile-1","attributes":{"profileState":"ACTIVE","profileContent":"bWFkZSB1cA=="}}}""",
            HttpStatusCode.Created);

        var response = await client.CreateProfileAsync(
            Request("Trails App Store", ProfileType.IosAppStore, null),
            TestContext.Current.CancellationToken);

        AssertSentJson(
            handler,
            HttpMethod.Post,
            "/v1/profiles",
            """
            {"data":{"type":"profiles","attributes":{"name":"Trails App Store","profileType":"IOS_APP_STORE"},
            "relationships":{"bundleId":{"data":{"type":"bundleIds","id":"bundle-1"}},
            "certificates":{"data":[{"type":"certificates","id":"certificate-1"}]}}}}
            """);
        Assert.Equal("profile-1", response.Data.Id);
        Assert.Equal("bWFkZSB1cA==", response.Data.Attributes!.ProfileContent);
    }

    [Fact]
    public async Task CreatesAProfileWithDevices()
    {
        var (client, handler) = GetClientWithBody("""{"data":{"type":"profiles","id":"profile-1"}}""", HttpStatusCode.Created);

        await client.CreateProfileAsync(
            Request("Trails ad hoc", ProfileType.IosAppAdHoc, RelationshipDeclarationList.To("devices", "device-1", "device-2")),
            TestContext.Current.CancellationToken);

        AssertSentJson(
            handler,
            HttpMethod.Post,
            "/v1/profiles",
            """
            {"data":{"type":"profiles","attributes":{"name":"Trails ad hoc","profileType":"IOS_APP_ADHOC"},
            "relationships":{"bundleId":{"data":{"type":"bundleIds","id":"bundle-1"}},
            "certificates":{"data":[{"type":"certificates","id":"certificate-1"}]},
            "devices":{"data":[{"type":"devices","id":"device-1"},{"type":"devices","id":"device-2"}]}}}}
            """);
    }

    [Fact]
    public async Task ReadsAProfileAndWhatIsInIt()
    {
        var query = new AppStoreConnectQuery().Limit(5);

        await AssertRead(
            "/v1/profiles/1?include=certificates&limit[certificates]=50",
            (client, token) => client.GetProfileAsync("1", new AppStoreConnectQuery().Include("certificates").Limit("certificates", 50), token));
        await AssertRead(
            "/v1/profiles/1/bundleId?fields[bundleIds]=identifier",
            (client, token) => client.GetBundleIdForProfileAsync("1", new AppStoreConnectQuery().Fields("bundleIds", "identifier"), token));
        await AssertList("/v1/profiles/1/certificates", (client, token) => client.ListCertificatesForProfileAsync("1", query, token));
        await AssertList("/v1/profiles/1/devices", (client, token) => client.ListDevicesForProfileAsync("1", query, token));
        await AssertList("/v1/bundleIds/1/profiles", (client, token) => client.ListProfilesForBundleIdAsync("1", query, token));
    }

    [Fact]
    public async Task DeletesAProfile()
    {
        await AssertDelete("/v1/profiles/1", (client, token) => client.DeleteProfileAsync("1", token));
    }

    private static ProfileCreateRequest Request(string name, ProfileType type, RelationshipDeclarationList? devices)
    {
        return new ProfileCreateRequest
        {
            Data = new ProfileCreateRequestData
            {
                Attributes = new ProfileCreateRequestDataAttributes { Name = name, ProfileType = type },
                Relationships = new ProfileCreateRequestDataRelationships
                {
                    BundleId = RelationshipDeclaration.To("bundleIds", "bundle-1"),
                    Certificates = RelationshipDeclarationList.To("certificates", "certificate-1"),
                    Devices = devices
                }
            }
        };
    }
}
