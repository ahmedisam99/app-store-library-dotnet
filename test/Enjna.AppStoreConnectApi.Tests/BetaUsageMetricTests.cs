using System;
using System.Net.Http;
using System.Threading.Tasks;
using Enjna.AppStoreConnectApi.Models;
using Xunit;
using static Enjna.AppStoreConnectApi.Tests.TestUtilities;

namespace Enjna.AppStoreConnectApi.Tests;

/// <summary>
/// Apple's reference says that a dimension is a string and a time is a date and time. Its examples
/// send an object and a date. Each form has a test.
/// </summary>
public class BetaUsageMetricTests
{
    [Fact]
    public async Task ReadsAppMetricsInTheFormOfApplesExamples()
    {
        var (client, handler) = GetClientWithBody(
            """
            {"data":[{"type":"appsBetaTesterUsages","dataPoints":[{"start":"2022-10-05","end":"2023-10-05",
            "values":{"crashCount":5,"sessionCount":21,"feedbackCount":1}}],
            "dimensions":{"betaTesters":{"data":{"type":"betaTesters","id":"8fa019c6-a92a-4563-ab06-577daa03c5d1"},"links":{
            "related":"https://api.appstoreconnect.apple.com/v1/betaTesters/8fa019c6-a92a-4563-ab06-577daa03c5d1",
            "groupBy":"https://api.appstoreconnect.apple.com/v1/apps/6447306070/metrics/betaTesterUsages?groupBy=betaTesters"}}}}],
            "links":{"self":"https://api.appstoreconnect.apple.com/v1/apps/6447306070/metrics/betaTesterUsages?period=P365D&limit=5&groupBy=betaTesters",
            "next":"https://api.appstoreconnect.apple.com/v1/apps/6447306070/metrics/betaTesterUsages?cursor=BQ.TGQPUQ&period=PT8760H&limit=5&groupBy=betaTesters"},
            "meta":{"paging":{"total":931,"limit":5}}}
            """);

        var response = await client.ListBetaTesterUsageMetricsForAppAsync(
            "6447306070",
            new AppStoreConnectQuery().Parameter("period", "P365D").Limit(5).Parameter("groupBy", "betaTesters"),
            TestContext.Current.CancellationToken);

        Assert.Equal(HttpMethod.Get, handler.CapturedRequest!.Method);
        Assert.Equal(response.Links.Self, handler.CapturedRequest.RequestUri!.ToString());
        Assert.Contains("cursor=BQ.TGQPUQ", response.Links.Next);
        Assert.Equal(931, response.Meta!.Paging!.Total);

        var metric = Assert.Single(response.Data);
        Assert.Equal("8fa019c6-a92a-4563-ab06-577daa03c5d1", metric.Dimensions!.BetaTesters!.Data);
        Assert.EndsWith("/betaTesters/8fa019c6-a92a-4563-ab06-577daa03c5d1", metric.Dimensions.BetaTesters.Links!.Related);
        Assert.EndsWith("?groupBy=betaTesters", metric.Dimensions.BetaTesters.Links.GroupBy);

        var point = Assert.Single(metric.DataPoints!);
        Assert.Equal(new DateTimeOffset(2022, 10, 5, 0, 0, 0, TimeSpan.Zero), point.Start);
        Assert.Equal(TimeSpan.Zero, point.Start!.Value.Offset);
        Assert.Equal(new DateTimeOffset(2023, 10, 5, 0, 0, 0, TimeSpan.Zero), point.End);
        Assert.Equal(5, point.Values!.CrashCount);
        Assert.Equal(21, point.Values.SessionCount);
        Assert.Equal(1, point.Values.FeedbackCount);
    }

    [Fact]
    public async Task ReadsGroupMetricsInTheFormOfApplesReference()
    {
        var (client, handler) = GetClientWithBody(
            """
            {"data":[{"dataPoints":[{"start":"2026-11-01T00:00:00-07:00","end":"2026-12-01T00:00:00-08:00","values":{"sessionCount":48}}],
            "dimensions":{"betaTesters":{"data":"tester-1"}}}],
            "included":[{"type":"betaTesters","id":"tester-1","attributes":{"firstName":"Anne"}}],
            "links":{"self":"https://api.appstoreconnect.apple.com/v1/betaGroups/group-1/metrics/betaTesterUsages"}}
            """);

        var response = await client.ListBetaTesterUsageMetricsForBetaGroupAsync(
            "group-1",
            new AppStoreConnectQuery().Filter("betaTesters", "tester-1"),
            TestContext.Current.CancellationToken);

        Assert.Equal(
            BaseUrl + "/v1/betaGroups/group-1/metrics/betaTesterUsages?filter[betaTesters]=tester-1",
            handler.CapturedRequest!.RequestUri!.ToString());

        var metric = Assert.Single(response.Data);
        Assert.True(response.TryGetIncluded<BetaTester>("betaTesters", metric.Dimensions!.BetaTesters!.Data!, out var tester));
        Assert.Equal("Anne", tester.Attributes!.FirstName);

        var point = Assert.Single(metric.DataPoints!);
        Assert.Equal(DateTimeOffset.Parse("2026-11-01T00:00:00-07:00"), point.Start);
        Assert.Equal(DateTimeOffset.Parse("2026-12-01T00:00:00-08:00"), point.End);
        Assert.Equal(48, point.Values!.SessionCount);
        Assert.Null(point.Values.CrashCount);
    }

    [Fact]
    public async Task ReadsATesterInOneApp()
    {
        var (client, handler) = GetClientWithBody(
            """
            {"data":[{"type":"betaTesterUsages","dataPoints":[{"start":"2023-07-07","end":"2023-10-05",
            "values":{"crashCount":11,"sessionCount":9,"feedbackCount":21}}],
            "dimensions":{"apps":{"data":{"type":"apps","id":"6447306070"},"links":{
            "related":"https://api.appstoreconnect.apple.com/v1/apps/6447306070","groupBy":"https://example.com/group"}}}}],
            "links":{"self":"https://api.appstoreconnect.apple.com/v1/betaTesters/tester-1/metrics/betaTesterUsages"}}
            """);

        var response = await client.ListUsageMetricsForBetaTesterAsync(
            "tester-1",
            "6447306070",
            new AppStoreConnectQuery().Parameter("period", "P90D"),
            TestContext.Current.CancellationToken);

        Assert.Equal(
            BaseUrl + "/v1/betaTesters/tester-1/metrics/betaTesterUsages?period=P90D&filter[apps]=6447306070",
            handler.CapturedRequest!.RequestUri!.ToString());

        var metric = Assert.Single(response.Data);
        Assert.Equal("6447306070", metric.Dimensions!.Apps!.Data);
        Assert.EndsWith("/apps/6447306070", metric.Dimensions.Apps.Links!.Related);
        Assert.Equal("https://example.com/group", metric.Dimensions.Apps.Links.GroupBy);

        var point = Assert.Single(metric.DataPoints!);
        Assert.Equal(new DateTimeOffset(2023, 7, 7, 0, 0, 0, TimeSpan.Zero), point.Start);
        Assert.Equal(new DateTimeOffset(2023, 10, 5, 0, 0, 0, TimeSpan.Zero), point.End);
        Assert.Equal(11, point.Values!.CrashCount);
        Assert.Equal(9, point.Values.SessionCount);
        Assert.Equal(21, point.Values.FeedbackCount);
    }

    [Fact]
    public async Task ReadsABuild()
    {
        var (client, handler) = GetClientWithBody(
            """
            {"data":[{"type":"betaBuildUsages","dataPoints":[{"start":"2022-10-05","end":"2023-10-05",
            "values":{"installCount":2,"crashCount":3,"sessionCount":4,"inviteCount":5,"feedbackCount":6}}]}],
            "links":{"self":"https://api.appstoreconnect.apple.com/v1/builds/build-1/metrics/betaBuildUsages"}}
            """);

        var response = await client.ListBetaUsageMetricsForBuildAsync(
            "build-1",
            new AppStoreConnectQuery().Limit(200),
            TestContext.Current.CancellationToken);

        Assert.Equal(BaseUrl + "/v1/builds/build-1/metrics/betaBuildUsages?limit=200", handler.CapturedRequest!.RequestUri!.ToString());

        var point = Assert.Single(Assert.Single(response.Data).DataPoints!);
        Assert.Equal(new DateTimeOffset(2022, 10, 5, 0, 0, 0, TimeSpan.Zero), point.Start);
        Assert.Equal(new DateTimeOffset(2023, 10, 5, 0, 0, 0, TimeSpan.Zero), point.End);
        Assert.Equal(2, point.Values!.InstallCount);
        Assert.Equal(3, point.Values.CrashCount);
        Assert.Equal(4, point.Values.SessionCount);
        Assert.Equal(5, point.Values.InviteCount);
        Assert.Equal(6, point.Values.FeedbackCount);
    }

    [Fact]
    public async Task ReadsAPublicLink()
    {
        var (client, handler) = GetClientWithBody(
            """
            {"data":[{"dataPoints":[{"start":"2026-11-01","end":"2026-12-01","values":{"viewCount":100,"acceptedCount":60,"didNotAcceptCount":10,
            "didNotMeetCriteriaCount":30,"notRelevantRatio":0.5,"notClearRatio":0.3,"notInterestingRatio":0.2}}]}],
            "links":{"self":"https://api.appstoreconnect.apple.com/v1/betaGroups/group-1/metrics/publicLinkUsages"}}
            """);

        var response = await client.ListPublicLinkUsageMetricsForBetaGroupAsync(
            "group-1",
            cancellationToken: TestContext.Current.CancellationToken);

        Assert.Equal(BaseUrl + "/v1/betaGroups/group-1/metrics/publicLinkUsages", handler.CapturedRequest!.RequestUri!.ToString());

        var point = Assert.Single(Assert.Single(response.Data).DataPoints!);
        Assert.Equal(new DateTimeOffset(2026, 11, 1, 0, 0, 0, TimeSpan.Zero), point.Start);
        Assert.Equal(new DateTimeOffset(2026, 12, 1, 0, 0, 0, TimeSpan.Zero), point.End);
        Assert.Equal(100, point.Values!.ViewCount);
        Assert.Equal(60, point.Values.AcceptedCount);
        Assert.Equal(10, point.Values.DidNotAcceptCount);
        Assert.Equal(30, point.Values.DidNotMeetCriteriaCount);
        Assert.Equal(0.5, point.Values.NotRelevantRatio);
        Assert.Equal(0.3, point.Values.NotClearRatio);
        Assert.Equal(0.2, point.Values.NotInterestingRatio);
    }

    [Fact]
    public async Task ReadsADimensionAndTimesThatAreNull()
    {
        var (client, _) = GetClientWithBody(
            """
            {"data":[{"dataPoints":[{"start":null,"end":null}],"dimensions":{"betaTesters":{"data":null}}}],
            "links":{"self":"https://api.appstoreconnect.apple.com/v1/betaGroups/group-1/metrics/betaTesterUsages"}}
            """);

        var response = await client.ListBetaTesterUsageMetricsForBetaGroupAsync(
            "group-1",
            cancellationToken: TestContext.Current.CancellationToken);

        var metric = Assert.Single(response.Data);
        Assert.Null(metric.Dimensions!.BetaTesters!.Data);
        Assert.Null(Assert.Single(metric.DataPoints!).Start);
    }

    [Fact]
    public async Task RefusesAnAppRequestWithoutAQuery()
    {
        var (client, handler) = GetClientWithJson(null);

        await Assert.ThrowsAsync<ArgumentNullException>(() => client.ListBetaTesterUsageMetricsForAppAsync(
            "app-1",
            null!,
            TestContext.Current.CancellationToken));
        Assert.Empty(handler.CapturedRequests);
    }

    [Fact]
    public async Task RefusesAQueryForAnotherApp()
    {
        var (client, handler) = GetClientWithJson(null);

        await Assert.ThrowsAsync<ArgumentException>(() => client.ListUsageMetricsForBetaTesterAsync(
            "tester-1",
            "app-1",
            new AppStoreConnectQuery().Filter("apps", "app-2"),
            TestContext.Current.CancellationToken));
        Assert.Empty(handler.CapturedRequests);
    }
}
