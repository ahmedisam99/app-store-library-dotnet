using System;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using Enjna.AppStoreConnectApi.Models;
using Enjna.AppStoreConnectApi.Models.Enums;
using Xunit;
using static Enjna.AppStoreConnectApi.Tests.TestUtilities;

namespace Enjna.AppStoreConnectApi.Tests;

public class BetaRecruitmentCriterionTests
{
    [Fact]
    public async Task ReadsWhatThePublicLinkOfAGroupAccepts()
    {
        var (client, handler) = GetClientWithBody(
            """
            {"data":{"type":"betaRecruitmentCriteria","id":"criteria-1","attributes":{"lastModifiedDate":"2026-12-01T09:30:00Z",
            "deviceFamilyOsVersionFilters":[{"deviceFamily":"IPHONE","minimumOsInclusive":"18.0","maximumOsInclusive":"26.1"},{"deviceFamily":"VISION"}]}}}
            """);

        var response = await client.GetBetaRecruitmentCriterionForBetaGroupAsync(
            "group-1",
            new AppStoreConnectQuery().Fields("betaRecruitmentCriteria", "deviceFamilyOsVersionFilters", "lastModifiedDate"),
            TestContext.Current.CancellationToken);

        Assert.Equal(HttpMethod.Get, handler.CapturedRequest!.Method);
        Assert.Equal(
            BaseUrl + "/v1/betaGroups/group-1/betaRecruitmentCriteria?fields[betaRecruitmentCriteria]=deviceFamilyOsVersionFilters,lastModifiedDate",
            handler.CapturedRequest.RequestUri!.ToString());

        Assert.Equal("criteria-1", response.Data.Id);
        Assert.Equal(DateTimeOffset.Parse("2026-12-01T09:30:00Z"), response.Data.Attributes!.LastModifiedDate);

        var filters = response.Data.Attributes.DeviceFamilyOsVersionFilters!;
        Assert.Equal(2, filters.Length);
        Assert.Equal(DeviceFamily.Iphone, filters[0].DeviceFamily);
        Assert.Equal("18.0", filters[0].MinimumOsInclusive);
        Assert.Equal("26.1", filters[0].MaximumOsInclusive);
        Assert.Equal(DeviceFamily.Vision, filters[1].DeviceFamily);
        Assert.Null(filters[1].MinimumOsInclusive);
    }

    [Fact]
    public async Task LimitsThePublicLinkOfAGroup()
    {
        var (client, handler) = GetClientWithBody(
            """{"data":{"type":"betaRecruitmentCriteria","id":"criteria-1"}}""",
            HttpStatusCode.Created);

        var response = await client.CreateBetaRecruitmentCriterionAsync(
            new BetaRecruitmentCriterionCreateRequest
            {
                Data = new BetaRecruitmentCriterionCreateRequestData
                {
                    Attributes = new BetaRecruitmentCriterionCreateRequestDataAttributes
                    {
                        DeviceFamilyOsVersionFilters =
                        [
                            new DeviceFamilyOsVersionFilter { DeviceFamily = DeviceFamily.Iphone, MinimumOsInclusive = "18.0" },
                            new DeviceFamilyOsVersionFilter { DeviceFamily = DeviceFamily.Ipad, MinimumOsInclusive = "18.0", MaximumOsInclusive = "26.1" }
                        ]
                    },
                    Relationships = new BetaRecruitmentCriterionCreateRequestDataRelationships
                    {
                        BetaGroup = RelationshipDeclaration.To("betaGroups", "group-1")
                    }
                }
            },
            TestContext.Current.CancellationToken);

        AssertSentJson(
            handler,
            HttpMethod.Post,
            "/v1/betaRecruitmentCriteria",
            """
            {"data":{"type":"betaRecruitmentCriteria","attributes":{"deviceFamilyOsVersionFilters":[
            {"deviceFamily":"IPHONE","minimumOsInclusive":"18.0"},
            {"deviceFamily":"IPAD","minimumOsInclusive":"18.0","maximumOsInclusive":"26.1"}]},
            "relationships":{"betaGroup":{"data":{"type":"betaGroups","id":"group-1"}}}}}
            """);
        Assert.Equal("criteria-1", response.Data.Id);
    }

    [Fact]
    public async Task ChangesWhatThePublicLinkAccepts()
    {
        var (client, handler) = GetClientWithBody(
            """
            {"data":{"type":"betaRecruitmentCriteria","id":"criteria-1",
            "attributes":{"deviceFamilyOsVersionFilters":[{"deviceFamily":"MAC","minimumOsInclusive":"26.0"}]}}}
            """);

        var response = await client.UpdateBetaRecruitmentCriterionAsync(
            "criteria-1",
            new BetaRecruitmentCriterionUpdateRequest
            {
                Data = new BetaRecruitmentCriterionUpdateRequestData
                {
                    Id = "criteria-1",
                    Attributes = new BetaRecruitmentCriterionUpdateRequestDataAttributes
                    {
                        DeviceFamilyOsVersionFilters = [new DeviceFamilyOsVersionFilter { DeviceFamily = DeviceFamily.Mac, MinimumOsInclusive = "26.0" }]
                    }
                }
            },
            TestContext.Current.CancellationToken);

        AssertSentJson(
            handler,
            HttpMethod.Patch,
            "/v1/betaRecruitmentCriteria/criteria-1",
            """
            {"data":{"type":"betaRecruitmentCriteria","id":"criteria-1",
            "attributes":{"deviceFamilyOsVersionFilters":[{"deviceFamily":"MAC","minimumOsInclusive":"26.0"}]}}}
            """);
        Assert.Equal(DeviceFamily.Mac, Assert.Single(response.Data.Attributes!.DeviceFamilyOsVersionFilters!).DeviceFamily);
    }

    [Fact]
    public async Task ListsTheDevicesToChooseFrom()
    {
        var (client, handler) = GetClientWithBody(
            """
            {"data":[{"type":"betaRecruitmentCriterionOptions","id":"options-1","attributes":{"deviceFamilyOsVersions":[
            {"deviceFamily":"APPLE_TV","osVersions":["18.0","26.0"]}]}}],
            "links":{"self":"https://api.appstoreconnect.apple.com/v1/betaRecruitmentCriterionOptions"}}
            """);

        var response = await client.ListBetaRecruitmentCriterionOptionsAsync(
            new AppStoreConnectQuery().Limit(200),
            TestContext.Current.CancellationToken);

        Assert.Equal(BaseUrl + "/v1/betaRecruitmentCriterionOptions?limit=200", handler.CapturedRequest!.RequestUri!.ToString());

        var versions = Assert.Single(Assert.Single(response.Data).Attributes!.DeviceFamilyOsVersions!);
        Assert.Equal(DeviceFamily.AppleTv, versions.DeviceFamily);
        Assert.Equal(["18.0", "26.0"], versions.OsVersions!);
    }

    [Fact]
    public async Task ChecksForABuildThatWorks()
    {
        var (client, handler) = GetClientWithBody(
            """{"data":{"type":"betaRecruitmentCriterionCompatibleBuildChecks","id":"check-1","attributes":{"hasCompatibleBuild":false}}}""");

        var response = await client.GetCompatibleBuildCheckForBetaGroupAsync(
            "group-1",
            new AppStoreConnectQuery().Fields("betaRecruitmentCriterionCompatibleBuildChecks", "hasCompatibleBuild"),
            TestContext.Current.CancellationToken);

        Assert.Equal(
            BaseUrl + "/v1/betaGroups/group-1/betaRecruitmentCriterionCompatibleBuildCheck"
                + "?fields[betaRecruitmentCriterionCompatibleBuildChecks]=hasCompatibleBuild",
            handler.CapturedRequest!.RequestUri!.ToString());
        Assert.Equal("check-1", response.Data.Id);
        Assert.False(response.Data.Attributes!.HasCompatibleBuild);
    }

    [Fact]
    public async Task ReadsIdsAndDeletes()
    {
        await AssertRead("/v1/betaGroups/1/relationships/betaRecruitmentCriteria", (client, token) => client.GetBetaRecruitmentCriterionIdForBetaGroupAsync("1", token));
        await AssertRead("/v1/betaGroups/1/relationships/betaRecruitmentCriterionCompatibleBuildCheck", (client, token) => client.GetCompatibleBuildCheckIdForBetaGroupAsync("1", token));
        await AssertDelete("/v1/betaRecruitmentCriteria/1", (client, token) => client.DeleteBetaRecruitmentCriterionAsync("1", token));
    }
}
