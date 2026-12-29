using System;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using Enjna.AppStoreConnectApi.Models;
using Enjna.AppStoreConnectApi.Models.Enums;
using Xunit;
using static Enjna.AppStoreConnectApi.Tests.TestUtilities;

namespace Enjna.AppStoreConnectApi.Tests;

public class AppEventTests
{
    [Fact]
    public async Task ListsTheEventsOfAnApp()
    {
        var (client, handler) = GetClientWithBody(
            """
            {"data":[{"type":"appEvents","id":"event-1","attributes":{"referenceName":"Winter challenge","badge":"CHALLENGE",
            "eventState":"PUBLISHED","deepLink":"https://example.com/winter","purchaseRequirement":"NO_COST_ASSOCIATED",
            "primaryLocale":"en-US","priority":"HIGH","purpose":"BRING_BACK_LAPSED_USERS",
            "territorySchedules":[{"territories":["USA","CAN"],"publishStart":"2027-01-03T09:00:00-08:00",
            "eventStart":"2027-01-10T09:00:00-08:00","eventEnd":"2027-01-24T09:00:00-08:00"}],
            "archivedTerritorySchedules":[{"territories":["USA"],"publishStart":"2026-01-03T09:00:00-08:00",
            "eventStart":"2026-01-10T09:00:00-08:00","eventEnd":"2026-01-24T09:00:00-08:00"}]},
            "relationships":{"localizations":{"data":[{"type":"appEventLocalizations","id":"localization-1"}]}}}],
            "links":{"self":"https://api.appstoreconnect.apple.com/v1/apps/1/appEvents"},"meta":{"paging":{"total":1,"limit":200}}}
            """);

        var response = await client.ListAppEventsForAppAsync(
            "1",
            new AppStoreConnectQuery().Filter("eventState", "PUBLISHED", "APPROVED").Limit(200),
            TestContext.Current.CancellationToken);

        Assert.Equal(HttpMethod.Get, handler.CapturedRequest!.Method);
        Assert.Equal(
            BaseUrl + "/v1/apps/1/appEvents?filter[eventState]=PUBLISHED,APPROVED&limit=200",
            handler.CapturedRequest.RequestUri!.ToString());

        var appEvent = Assert.Single(response.Data);
        Assert.Equal("appEvents", appEvent.Type);
        Assert.Equal("event-1", appEvent.Id);
        Assert.Equal("localization-1", Assert.Single(appEvent.Relationships!["localizations"].ToMany()).Id);

        var attributes = appEvent.Attributes!;
        Assert.Equal("Winter challenge", attributes.ReferenceName);
        Assert.Equal(AppEventBadge.Challenge, attributes.Badge);
        Assert.Equal(AppEventState.Published, attributes.EventState);
        Assert.Equal("https://example.com/winter", attributes.DeepLink);
        Assert.Equal("NO_COST_ASSOCIATED", attributes.PurchaseRequirement);
        Assert.Equal("en-US", attributes.PrimaryLocale);
        Assert.Equal(AppEventPriority.High, attributes.Priority);
        Assert.Equal(AppEventPurpose.BringBackLapsedUsers, attributes.Purpose);

        var schedule = Assert.Single(attributes.TerritorySchedules!);
        Assert.Equal(["USA", "CAN"], schedule.Territories!);
        Assert.Equal(DateTimeOffset.Parse("2027-01-03T09:00:00-08:00"), schedule.PublishStart);
        Assert.Equal(DateTimeOffset.Parse("2027-01-10T09:00:00-08:00"), schedule.EventStart);
        Assert.Equal(DateTimeOffset.Parse("2027-01-24T09:00:00-08:00"), schedule.EventEnd);

        var archived = Assert.Single(attributes.ArchivedTerritorySchedules!);
        Assert.Equal(["USA"], archived.Territories!);
        Assert.Equal(DateTimeOffset.Parse("2026-01-03T09:00:00-08:00"), archived.PublishStart);
        Assert.Equal(DateTimeOffset.Parse("2026-01-10T09:00:00-08:00"), archived.EventStart);
        Assert.Equal(DateTimeOffset.Parse("2026-01-24T09:00:00-08:00"), archived.EventEnd);
    }

    [Fact]
    public async Task CreatesAnEvent()
    {
        var (client, handler) = GetClientWithBody(
            """{"data":{"type":"appEvents","id":"event-1","attributes":{"referenceName":"Winter challenge","eventState":"DRAFT"}}}""",
            HttpStatusCode.Created);

        var response = await client.CreateAppEventAsync(
            new AppEventCreateRequest
            {
                Data = new AppEventCreateRequestData
                {
                    Attributes = new AppEventCreateRequestDataAttributes
                    {
                        ReferenceName = "Winter challenge",
                        Badge = AppEventBadge.LiveEvent,
                        DeepLink = "https://example.com/winter",
                        PurchaseRequirement = "IN_APP_PURCHASE",
                        PrimaryLocale = "en-US",
                        Priority = AppEventPriority.Normal,
                        Purpose = AppEventPurpose.AppropriateForAllUsers,
                        TerritorySchedules =
                        [
                            new AppEventCreateRequestDataAttributesTerritorySchedules
                            {
                                Territories = ["USA", "CAN"],
                                PublishStart = DateTimeOffset.Parse("2027-01-03T09:00:00-08:00"),
                                EventStart = DateTimeOffset.Parse("2027-01-10T09:00:00-08:00"),
                                EventEnd = DateTimeOffset.Parse("2027-01-24T09:00:00-08:00")
                            }
                        ]
                    },
                    Relationships = new AppEventCreateRequestDataRelationships { App = RelationshipDeclaration.To("apps", "app-1") }
                }
            },
            TestContext.Current.CancellationToken);

        AssertSentJson(
            handler,
            HttpMethod.Post,
            "/v1/appEvents",
            """
            {"data":{"type":"appEvents","attributes":{"referenceName":"Winter challenge","badge":"LIVE_EVENT",
            "deepLink":"https://example.com/winter","purchaseRequirement":"IN_APP_PURCHASE","primaryLocale":"en-US",
            "priority":"NORMAL","purpose":"APPROPRIATE_FOR_ALL_USERS",
            "territorySchedules":[{"territories":["USA","CAN"],"publishStart":"2027-01-03T09:00:00-08:00",
            "eventStart":"2027-01-10T09:00:00-08:00","eventEnd":"2027-01-24T09:00:00-08:00"}]},
            "relationships":{"app":{"data":{"type":"apps","id":"app-1"}}}}}
            """);
        Assert.Equal("event-1", response.Data.Id);
        Assert.Equal(AppEventState.Draft, response.Data.Attributes!.EventState);
    }

    [Fact]
    public async Task ChangesAnEventAndClearsItsDeepLink()
    {
        var (client, handler) = GetClientWithBody(
            """{"data":{"type":"appEvents","id":"event-1","attributes":{"badge":"SPECIAL_EVENT","deepLink":null}}}""");

        var response = await client.UpdateAppEventAsync(
            "event-1",
            new AppEventUpdateRequest
            {
                Data = new AppEventUpdateRequestData
                {
                    Id = "event-1",
                    Attributes = new AppEventUpdateRequestDataAttributes
                    {
                        ReferenceName = "Snow challenge",
                        Badge = AppEventBadge.SpecialEvent,
                        DeepLink = null,
                        PurchaseRequirement = "NO_COST_ASSOCIATED",
                        PrimaryLocale = "fr-FR",
                        Priority = AppEventPriority.High,
                        Purpose = AppEventPurpose.AttractNewUsers,
                        TerritorySchedules =
                        [
                            new AppEventUpdateRequestDataAttributesTerritorySchedules
                            {
                                Territories = ["FRA"],
                                PublishStart = DateTimeOffset.Parse("2027-01-04T09:00:00+01:00"),
                                EventStart = DateTimeOffset.Parse("2027-01-11T09:00:00+01:00"),
                                EventEnd = DateTimeOffset.Parse("2027-01-25T09:00:00+01:00")
                            }
                        ]
                    }
                }
            },
            TestContext.Current.CancellationToken);

        AssertSentJson(
            handler,
            HttpMethod.Patch,
            "/v1/appEvents/event-1",
            """
            {"data":{"type":"appEvents","id":"event-1","attributes":{"referenceName":"Snow challenge","badge":"SPECIAL_EVENT",
            "deepLink":null,"purchaseRequirement":"NO_COST_ASSOCIATED","primaryLocale":"fr-FR","priority":"HIGH",
            "purpose":"ATTRACT_NEW_USERS","territorySchedules":[{"territories":["FRA"],"publishStart":"2027-01-04T09:00:00+01:00",
            "eventStart":"2027-01-11T09:00:00+01:00","eventEnd":"2027-01-25T09:00:00+01:00"}]}}}
            """);
        Assert.Equal(AppEventBadge.SpecialEvent, response.Data.Attributes!.Badge);
        Assert.Null(response.Data.Attributes.DeepLink);
    }

    [Fact]
    public async Task AddsALanguage()
    {
        var (client, handler) = GetClientWithBody(
            """
            {"data":{"type":"appEventLocalizations","id":"localization-1","attributes":{"locale":"en-US","name":"Winter Trail Challenge",
            "shortDescription":"Hike five snowy trails.","longDescription":"Hike five snowy trails before the end of January, and earn a badge."}}}
            """,
            HttpStatusCode.Created);

        var response = await client.CreateAppEventLocalizationAsync(
            new AppEventLocalizationCreateRequest
            {
                Data = new AppEventLocalizationCreateRequestData
                {
                    Attributes = new AppEventLocalizationCreateRequestDataAttributes
                    {
                        Locale = "en-US",
                        Name = "Winter Trail Challenge",
                        ShortDescription = "Hike five snowy trails.",
                        LongDescription = "Hike five snowy trails before the end of January, and earn a badge."
                    },
                    Relationships = new AppEventLocalizationCreateRequestDataRelationships
                    {
                        AppEvent = RelationshipDeclaration.To("appEvents", "event-1"),
                        Placements = RelationshipDeclarationList.To("appAssetLibraryPlacements", "placement-1", "placement-2")
                    }
                }
            },
            TestContext.Current.CancellationToken);

        AssertSentJson(
            handler,
            HttpMethod.Post,
            "/v1/appEventLocalizations",
            """
            {"data":{"type":"appEventLocalizations","attributes":{"locale":"en-US","name":"Winter Trail Challenge",
            "shortDescription":"Hike five snowy trails.","longDescription":"Hike five snowy trails before the end of January, and earn a badge."},
            "relationships":{"appEvent":{"data":{"type":"appEvents","id":"event-1"}},
            "placements":{"data":[{"type":"appAssetLibraryPlacements","id":"placement-1"},{"type":"appAssetLibraryPlacements","id":"placement-2"}]}}}}
            """);
        Assert.Equal("localization-1", response.Data.Id);
        Assert.Equal("en-US", response.Data.Attributes!.Locale);
        Assert.Equal("Winter Trail Challenge", response.Data.Attributes.Name);
        Assert.Equal("Hike five snowy trails.", response.Data.Attributes.ShortDescription);
        Assert.Equal("Hike five snowy trails before the end of January, and earn a badge.", response.Data.Attributes.LongDescription);
    }

    [Fact]
    public async Task ChangesTheTextOfALanguage()
    {
        var (client, handler) = GetClientWithBody(
            """{"data":{"type":"appEventLocalizations","id":"localization-1","attributes":{"locale":"en-US","name":"Snow Challenge"}}}""");

        var response = await client.UpdateAppEventLocalizationAsync(
            "localization-1",
            new AppEventLocalizationUpdateRequest
            {
                Data = new AppEventLocalizationUpdateRequestData
                {
                    Id = "localization-1",
                    Attributes = new AppEventLocalizationUpdateRequestDataAttributes
                    {
                        Name = "Snow Challenge",
                        ShortDescription = "Hike six trails.",
                        LongDescription = "Hike six snowy trails."
                    }
                }
            },
            TestContext.Current.CancellationToken);

        AssertSentJson(
            handler,
            HttpMethod.Patch,
            "/v1/appEventLocalizations/localization-1",
            """
            {"data":{"type":"appEventLocalizations","id":"localization-1","attributes":{"name":"Snow Challenge",
            "shortDescription":"Hike six trails.","longDescription":"Hike six snowy trails."}}}
            """);
        Assert.Equal("Snow Challenge", response.Data.Attributes!.Name);
    }

    [Fact]
    public async Task ReadsEveryRouteWithItsQuery()
    {
        var query = new AppStoreConnectQuery().Limit(5);

        await AssertList("/v1/apps/1/relationships/appEvents", (client, token) => client.ListAppEventIdsForAppAsync("1", query, token));
        await AssertList("/v1/appEvents/1/localizations", (client, token) => client.ListLocalizationsForAppEventAsync("1", query, token));
        await AssertList("/v1/appEvents/1/relationships/localizations", (client, token) => client.ListLocalizationIdsForAppEventAsync("1", query, token));

        await AssertRead("/v1/appEvents/1?include=localizations", (client, token) => client.GetAppEventAsync("1", new AppStoreConnectQuery().Include("localizations"), token));
        await AssertRead("/v1/appEventLocalizations/1?fields[appEventLocalizations]=name", (client, token) => client.GetAppEventLocalizationAsync("1", new AppStoreConnectQuery().Fields("appEventLocalizations", "name"), token));
    }

    [Fact]
    public async Task DeletesWithoutABody()
    {
        await AssertDelete("/v1/appEvents/1", (client, token) => client.DeleteAppEventAsync("1", token));
        await AssertDelete("/v1/appEventLocalizations/1", (client, token) => client.DeleteAppEventLocalizationAsync("1", token));
    }
}
