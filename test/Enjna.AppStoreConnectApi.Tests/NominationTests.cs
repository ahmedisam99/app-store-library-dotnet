using System;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using Enjna.AppStoreConnectApi.Models;
using Enjna.AppStoreConnectApi.Models.Enums;
using Xunit;
using static Enjna.AppStoreConnectApi.Tests.TestUtilities;

namespace Enjna.AppStoreConnectApi.Tests;

public class NominationTests
{
    [Fact]
    public async Task ListsNominationsInTheRequiredStates()
    {
        var (client, handler) = GetClientWithBody(
            """
            {"data":[{"type":"nominations","id":"nomination-1","attributes":{"name":"Winter trails","type":"NEW_CONTENT","description":"Fifty snowy trails.",
            "createdDate":"2026-12-01T09:00:00Z","lastModifiedDate":"2026-12-02T09:00:00Z","submittedDate":"2026-12-03T09:00:00Z","state":"SUBMITTED",
            "publishStartDate":"2027-01-10T00:00:00Z","publishEndDate":"2027-01-20T00:00:00Z","deviceFamilies":["IPHONE","APPLE_WATCH"],
            "locales":["en-US","de-DE"],"supplementalMaterialsUris":["https://example.com/press"],"hasInAppEvents":true,
            "launchInSelectMarketsFirst":false,"notes":"Made by hikers.","preOrderEnabled":false},
            "relationships":{"relatedApps":{"data":[{"type":"apps","id":"app-1"}]}}}],
            "links":{"self":"https://api.appstoreconnect.apple.com/v1/nominations"},"meta":{"paging":{"total":1,"limit":200}}}
            """);

        var response = await client.ListNominationsAsync(
            [NominationState.Draft, NominationState.Submitted],
            new AppStoreConnectQuery().Filter("relatedApps", "app-1").Include("relatedApps").Limit(200),
            TestContext.Current.CancellationToken);

        Assert.Equal(HttpMethod.Get, handler.CapturedRequest!.Method);
        Assert.Equal(
            BaseUrl + "/v1/nominations?filter[relatedApps]=app-1&include=relatedApps&limit=200&filter[state]=DRAFT,SUBMITTED",
            handler.CapturedRequest.RequestUri!.ToString());

        var nomination = Assert.Single(response.Data);
        Assert.Equal("nominations", nomination.Type);
        Assert.Equal("nomination-1", nomination.Id);
        Assert.Equal("app-1", Assert.Single(nomination.Relationships!["relatedApps"].ToMany()!).Id);

        var attributes = nomination.Attributes!;
        Assert.Equal("Winter trails", attributes.Name);
        Assert.Equal(NominationType.NewContent, attributes.Type);
        Assert.Equal("Fifty snowy trails.", attributes.Description);
        Assert.Equal(NominationState.Submitted, attributes.State);
        Assert.Equal(DateTimeOffset.Parse("2026-12-01T09:00:00Z"), attributes.CreatedDate);
        Assert.Equal(DateTimeOffset.Parse("2026-12-02T09:00:00Z"), attributes.LastModifiedDate);
        Assert.Equal(DateTimeOffset.Parse("2026-12-03T09:00:00Z"), attributes.SubmittedDate);
        Assert.Equal(DateTimeOffset.Parse("2027-01-10T00:00:00Z"), attributes.PublishStartDate);
        Assert.Equal(DateTimeOffset.Parse("2027-01-20T00:00:00Z"), attributes.PublishEndDate);
        Assert.Equal([DeviceFamily.Iphone, DeviceFamily.AppleWatch], attributes.DeviceFamilies!);
        Assert.Equal(["en-US", "de-DE"], attributes.Locales!);
        Assert.Equal(["https://example.com/press"], attributes.SupplementalMaterialsUris!);
        Assert.True(attributes.HasInAppEvents);
        Assert.False(attributes.LaunchInSelectMarketsFirst);
        Assert.Equal("Made by hikers.", attributes.Notes);
        Assert.False(attributes.PreOrderEnabled);
    }

    [Fact]
    public async Task RefusesToListWithoutOneClearSetOfStates()
    {
        var (client, handler) = GetClientWithBody("{}");
        var token = TestContext.Current.CancellationToken;

        await Assert.ThrowsAsync<ArgumentNullException>(() => client.ListNominationsAsync(null!, null, token));
        await Assert.ThrowsAsync<ArgumentException>(() => client.ListNominationsAsync([], null, token));
        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => client.ListNominationsAsync([NominationState._Unmapped], null, token));
        await Assert.ThrowsAsync<ArgumentException>(
            () => client.ListNominationsAsync([NominationState.Draft], new AppStoreConnectQuery().Filter("state", "ARCHIVED"), token));

        Assert.Empty(handler.CapturedRequests);
    }

    [Fact]
    public async Task CreatesANomination()
    {
        var (client, handler) = GetClientWithBody(
            """{"data":{"type":"nominations","id":"nomination-1","attributes":{"state":"DRAFT"}}}""",
            HttpStatusCode.Created);

        var response = await client.CreateNominationAsync(
            new NominationCreateRequest
            {
                Data = new NominationCreateRequestData
                {
                    Attributes = new NominationCreateRequestDataAttributes
                    {
                        Submitted = false,
                        Name = "Winter trails",
                        Type = NominationType.AppEnhancements,
                        Description = "Fifty snowy trails.",
                        PublishStartDate = new DateTimeOffset(2027, 1, 10, 0, 0, 0, TimeSpan.Zero),
                        PublishEndDate = new DateTimeOffset(2027, 1, 20, 0, 0, 0, TimeSpan.Zero),
                        DeviceFamilies = [DeviceFamily.Iphone],
                        Locales = ["en-US"],
                        HasInAppEvents = true,
                        LaunchInSelectMarketsFirst = true,
                        PreOrderEnabled = false,
                        SupplementalMaterialsUris = ["https://example.com/press"],
                        Notes = "Made by hikers."
                    },
                    Relationships = new NominationCreateRequestDataRelationships
                    {
                        RelatedApps = RelationshipDeclarationList.To("apps", "app-1", "app-2"),
                        InAppEvents = RelationshipDeclarationList.To("appEvents", "event-1"),
                        SupportedTerritories = RelationshipDeclarationList.To("territories", "CAN")
                    }
                }
            },
            TestContext.Current.CancellationToken);

        AssertSentJson(
            handler,
            HttpMethod.Post,
            "/v1/nominations",
            """
            {"data":{"type":"nominations","attributes":{"submitted":false,"name":"Winter trails","type":"APP_ENHANCEMENTS","description":"Fifty snowy trails.",
            "publishStartDate":"2027-01-10T00:00:00+00:00","publishEndDate":"2027-01-20T00:00:00+00:00","deviceFamilies":["IPHONE"],"locales":["en-US"],
            "hasInAppEvents":true,"launchInSelectMarketsFirst":true,"preOrderEnabled":false,"supplementalMaterialsUris":["https://example.com/press"],
            "notes":"Made by hikers."},"relationships":{"relatedApps":{"data":[{"type":"apps","id":"app-1"},{"type":"apps","id":"app-2"}]},
            "inAppEvents":{"data":[{"type":"appEvents","id":"event-1"}]},"supportedTerritories":{"data":[{"type":"territories","id":"CAN"}]}}}}
            """);
        Assert.Equal("nomination-1", response.Data.Id);
        Assert.Equal(NominationState.Draft, response.Data.Attributes!.State);
    }

    [Fact]
    public async Task SubmitsADraft()
    {
        var (client, handler) = GetClientWithBody("""{"data":{"type":"nominations","id":"nomination-1","attributes":{"state":"SUBMITTED"}}}""");

        var response = await client.UpdateNominationAsync(
            "nomination-1",
            UpdateRequest(new NominationUpdateRequestDataAttributes { Submitted = true }),
            TestContext.Current.CancellationToken);

        AssertSentJson(
            handler,
            HttpMethod.Patch,
            "/v1/nominations/nomination-1",
            """{"data":{"type":"nominations","id":"nomination-1","attributes":{"submitted":true}}}""");
        Assert.Equal(NominationState.Submitted, response.Data.Attributes!.State);
    }

    [Fact]
    public async Task ChangesEverythingAboutANomination()
    {
        var (client, handler) = GetClientWithBody("""{"data":{"type":"nominations","id":"nomination-1"}}""");

        await client.UpdateNominationAsync(
            "nomination-1",
            UpdateRequest(
                new NominationUpdateRequestDataAttributes
                {
                    Archived = false,
                    Name = "Winter trails",
                    Type = NominationType.AppLaunch,
                    Description = "Fifty snowy trails.",
                    PublishStartDate = new DateTimeOffset(2027, 1, 10, 0, 0, 0, TimeSpan.Zero),
                    PublishEndDate = null,
                    DeviceFamilies = [DeviceFamily.Mac],
                    Locales = ["en-US"],
                    HasInAppEvents = false,
                    LaunchInSelectMarketsFirst = false,
                    PreOrderEnabled = true,
                    SupplementalMaterialsUris = ["https://example.com/press"],
                    Notes = "Made by hikers."
                },
                new NominationUpdateRequestDataRelationships
                {
                    RelatedApps = RelationshipDeclarationList.To("apps", "app-1"),
                    InAppEvents = RelationshipDeclarationList.To("appEvents"),
                    SupportedTerritories = RelationshipDeclarationList.To("territories", "CAN")
                }),
            TestContext.Current.CancellationToken);

        AssertSentJson(
            handler,
            HttpMethod.Patch,
            "/v1/nominations/nomination-1",
            """
            {"data":{"type":"nominations","id":"nomination-1","attributes":{"archived":false,"name":"Winter trails","type":"APP_LAUNCH",
            "description":"Fifty snowy trails.","publishStartDate":"2027-01-10T00:00:00+00:00","publishEndDate":null,"deviceFamilies":["MAC"],"locales":["en-US"],
            "hasInAppEvents":false,"launchInSelectMarketsFirst":false,"preOrderEnabled":true,"supplementalMaterialsUris":["https://example.com/press"],
            "notes":"Made by hikers."},"relationships":{"relatedApps":{"data":[{"type":"apps","id":"app-1"}]},"inAppEvents":{"data":[]},
            "supportedTerritories":{"data":[{"type":"territories","id":"CAN"}]}}}}
            """);
    }

    [Fact]
    public async Task ReadsANomination()
    {
        await AssertRead(
            "/v1/nominations/1?include=inAppEvents&limit[inAppEvents]=50",
            (client, token) => client.GetNominationAsync("1", new AppStoreConnectQuery().Include("inAppEvents").Limit("inAppEvents", 50), token));
    }

    [Fact]
    public async Task DeletesANominationWithoutABody()
    {
        await AssertDelete("/v1/nominations/1", (client, token) => client.DeleteNominationAsync("1", token));
    }

    private static NominationUpdateRequest UpdateRequest(
        NominationUpdateRequestDataAttributes attributes,
        NominationUpdateRequestDataRelationships? relationships = null)
    {
        return new NominationUpdateRequest
        {
            Data = new NominationUpdateRequestData
            {
                Id = "nomination-1",
                Attributes = attributes,
                Relationships = relationships
            }
        };
    }
}
