using System;
using System.Linq;
using System.Threading.Tasks;
using Enjna.AppStoreConnectApi.Models.Enums;
using Xunit;
using static Enjna.AppStoreConnectApi.Tests.TestUtilities;

namespace Enjna.AppStoreConnectApi.Tests;

/// <summary>
/// The fixtures are Apple's own examples. They send a granularity as a number of seconds and a Boolean result
/// as a Boolean, where its reference says that both are strings. The other tests use the form of the reference.
/// </summary>
public class GameCenterMatchmakingMetricTests
{
    [Fact]
    public async Task ReadsMetricsInTheFormOfApplesExamples()
    {
        var (client, handler) = GetClientWithJson("models.gameCenterMatchmakingAppRequestsMetricResponse.json");

        var response = await client.ListRuleBasedMatchmakingRequestMetricsForGameCenterDetailAsync(
            "8fb73d41-1ca1-1cbf-2538-9df424beb10b",
            GameCenterMatchmakingMetricGranularity.FifteenMinutes,
            cancellationToken: TestContext.Current.CancellationToken);

        Assert.Equal(response.Links.Self, handler.CapturedRequest!.RequestUri!.ToString());
        Assert.Equal(1, response.Meta!.Paging!.Total);

        var metric = Assert.Single(response.Data);
        Assert.Equal(GameCenterMatchmakingMetricGranularity.FifteenMinutes, metric.Granularity);
        Assert.Null(metric.Dimensions!.Result!.Data);
        Assert.EndsWith("?groupBy=result", metric.Dimensions.Result.Links!.GroupBy);

        var point = metric.DataPoints![0];
        Assert.Equal(new DateTimeOffset(2023, 10, 5, 4, 0, 0, TimeSpan.Zero), point.Start);
        Assert.Equal(new DateTimeOffset(2023, 10, 5, 4, 15, 0, TimeSpan.Zero), point.End);
        Assert.Equal(14, point.Values!.Count);
        Assert.Equal(2.9630714285714284, point.Values.AverageSecondsInQueue);
        Assert.Equal(3.36, point.Values.P50SecondsInQueue);
        Assert.Equal(3.838, point.Values.P95SecondsInQueue);
    }

    [Fact]
    public async Task ReadsRequestMetricsGroupedByResult()
    {
        var (client, handler) = GetClientWithJson("models.gameCenterMatchmakingQueueRequestsMetricResponse.json");

        var response = await client.ListRequestMetricsForGameCenterMatchmakingQueueAsync(
            "02a62ecf-addf-48dc-a483-db6db43c574c",
            GameCenterMatchmakingMetricGranularity.FifteenMinutes,
            new AppStoreConnectQuery().Parameter("groupBy", "result"),
            TestContext.Current.CancellationToken);

        Assert.Equal(
            BaseUrl + "/v1/gameCenterMatchmakingQueues/02a62ecf-addf-48dc-a483-db6db43c574c/metrics/matchmakingRequests"
                + "?groupBy=result&granularity=PT15M",
            handler.CapturedRequest!.RequestUri!.ToString());
        Assert.Equal(
            [GameCenterMatchmakingRequestResult.Canceled, GameCenterMatchmakingRequestResult.Expired, GameCenterMatchmakingRequestResult.Matched],
            response.Data.Select(metric => metric.Dimensions!.Result!.Data!.Value));
    }

    [Fact]
    public async Task ReadsBooleanResultsThatAppleSendsAsBooleans()
    {
        var (client, _) = GetClientWithJson("models.gameCenterMatchmakingBooleanRuleResultsMetricResponse.json");

        var response = await client.ListBooleanResultMetricsForGameCenterMatchmakingRuleAsync(
            "0f0fcbf9-43b6-429d-8c08-fcaf66a52872",
            GameCenterMatchmakingMetricGranularity.FifteenMinutes,
            new AppStoreConnectQuery().Parameter("groupBy", "result"),
            TestContext.Current.CancellationToken);

        Assert.Equal(["true", "false"], response.Data.Select(metric => metric.Dimensions!.Result!.Data));
    }

    [Theory]
    [InlineData("900", GameCenterMatchmakingMetricGranularity.FifteenMinutes)]
    [InlineData("3600", GameCenterMatchmakingMetricGranularity.OneHour)]
    [InlineData("86400", GameCenterMatchmakingMetricGranularity.OneDay)]
    [InlineData("60", GameCenterMatchmakingMetricGranularity._Unmapped)]
    [InlineData("\"PT15M\"", GameCenterMatchmakingMetricGranularity.FifteenMinutes)]
    [InlineData("\"PT1M\"", GameCenterMatchmakingMetricGranularity._Unmapped)]
    [InlineData("null", null)]
    public async Task ReadsAGranularityInSecondsOrAsADuration(string granularity, GameCenterMatchmakingMetricGranularity? expected)
    {
        var (client, _) = GetClientWithBody(
            """{"data":[{"granularity":""" + granularity + """}],"links":{"self":"https://api.appstoreconnect.apple.com/v1/self"}}""");

        var response = await client.ListSessionMetricsForGameCenterMatchmakingQueueAsync(
            "1",
            GameCenterMatchmakingMetricGranularity.OneDay,
            cancellationToken: TestContext.Current.CancellationToken);

        Assert.Equal(expected, response.Data[0].Granularity);
    }

    [Fact]
    public async Task MeasuresClassicRequests()
    {
        var (client, handler) = GetClientWithBody(
            """
            {"data":[{"dataPoints":[{"start":"2026-10-05T04:00:00Z","end":"2026-10-05T05:00:00Z",
            "values":{"count":14,"averageSecondsInQueue":2.5,"p50SecondsInQueue":3.25,"p95SecondsInQueue":4.75}}],"dimensions":{"result":{"links":{"groupBy":"https://api.appstoreconnect.apple.com/v1/by-result"},"data":"MATCHED"}},
            "granularity":"PT1H"}],
            "links":{"self":"https://api.appstoreconnect.apple.com/v1/self"}}
            """);

        var response = await client.ListClassicMatchmakingRequestMetricsForGameCenterDetailAsync(
            "1",
            GameCenterMatchmakingMetricGranularity.OneHour,
            new AppStoreConnectQuery().Limit(5),
            TestContext.Current.CancellationToken);

        Assert.Equal(BaseUrl + "/v1/gameCenterDetails/1/metrics/classicMatchmakingRequests?limit=5&granularity=PT1H", handler.CapturedRequest!.RequestUri!.ToString());

        var metric = Assert.Single(response.Data);
        Assert.Equal(GameCenterMatchmakingMetricGranularity.OneHour, metric.Granularity);

        var point = Assert.Single(metric.DataPoints!);
        Assert.Equal(new DateTimeOffset(2026, 10, 5, 4, 0, 0, TimeSpan.Zero), point.Start);
        Assert.Equal(new DateTimeOffset(2026, 10, 5, 5, 0, 0, TimeSpan.Zero), point.End);
        Assert.Equal(14, point.Values!.Count);
        Assert.Equal(2.5, point.Values.AverageSecondsInQueue);
        Assert.Equal(3.25, point.Values.P50SecondsInQueue);
        Assert.Equal(4.75, point.Values.P95SecondsInQueue);
        Assert.Equal(GameCenterMatchmakingRequestResult.Matched, metric.Dimensions!.Result!.Data);
        Assert.Equal("https://api.appstoreconnect.apple.com/v1/by-result", metric.Dimensions.Result.Links!.GroupBy);
    }

    [Fact]
    public async Task MeasuresExperimentRequests()
    {
        var (client, handler) = GetClientWithBody(
            """
            {"data":[{"dataPoints":[{"start":"2026-10-05T04:00:00Z","end":"2026-10-05T05:00:00Z",
            "values":{"count":14,"averageSecondsInQueue":2.5,"p50SecondsInQueue":3.25,"p95SecondsInQueue":4.75}}],"dimensions":{"result":{"links":{"groupBy":"https://api.appstoreconnect.apple.com/v1/by-result"},"data":"SOMETHING_NEW"},
            "gameCenterDetail":{"links":{"groupBy":"https://api.appstoreconnect.apple.com/v1/by-gameCenterDetail","related":"https://api.appstoreconnect.apple.com/v1/detail"},"data":{"type":"gameCenterDetails","id":"detail-1"}}},
            "granularity":"PT1H"}],
            "links":{"self":"https://api.appstoreconnect.apple.com/v1/self"}}
            """);

        var response = await client.ListExperimentRequestMetricsForGameCenterMatchmakingQueueAsync(
            "1",
            GameCenterMatchmakingMetricGranularity.OneHour,
            new AppStoreConnectQuery().Limit(5),
            TestContext.Current.CancellationToken);

        Assert.Equal(BaseUrl + "/v1/gameCenterMatchmakingQueues/1/metrics/experimentMatchmakingRequests?limit=5&granularity=PT1H", handler.CapturedRequest!.RequestUri!.ToString());

        var metric = Assert.Single(response.Data);
        Assert.Equal(GameCenterMatchmakingMetricGranularity.OneHour, metric.Granularity);

        var point = Assert.Single(metric.DataPoints!);
        Assert.Equal(new DateTimeOffset(2026, 10, 5, 4, 0, 0, TimeSpan.Zero), point.Start);
        Assert.Equal(new DateTimeOffset(2026, 10, 5, 5, 0, 0, TimeSpan.Zero), point.End);
        Assert.Equal(14, point.Values!.Count);
        Assert.Equal(2.5, point.Values.AverageSecondsInQueue);
        Assert.Equal(3.25, point.Values.P50SecondsInQueue);
        Assert.Equal(4.75, point.Values.P95SecondsInQueue);
        Assert.Equal(GameCenterMatchmakingRequestResult._Unmapped, metric.Dimensions!.Result!.Data);
        Assert.Equal("https://api.appstoreconnect.apple.com/v1/by-result", metric.Dimensions.Result.Links!.GroupBy);
        Assert.Equal("detail-1", metric.Dimensions.GameCenterDetail!.Data);
        Assert.Equal("https://api.appstoreconnect.apple.com/v1/by-gameCenterDetail", metric.Dimensions.GameCenterDetail.Links!.GroupBy);
        Assert.Equal("https://api.appstoreconnect.apple.com/v1/detail", metric.Dimensions.GameCenterDetail.Links.Related);
    }

    [Fact]
    public async Task MeasuresTheSizeOfAQueue()
    {
        var (client, handler) = GetClientWithBody(
            """
            {"data":[{"dataPoints":[{"start":"2026-10-05T04:00:00Z","end":"2026-10-05T05:00:00Z",
            "values":{"count":14,"averageNumberOfRequests":2.5,"p50NumberOfRequests":3.0,"p95NumberOfRequests":4.75}}],"granularity":"PT1H"}],
            "links":{"self":"https://api.appstoreconnect.apple.com/v1/self"}}
            """);

        var response = await client.ListQueueSizeMetricsForGameCenterMatchmakingQueueAsync(
            "1",
            GameCenterMatchmakingMetricGranularity.OneHour,
            new AppStoreConnectQuery().Limit(5),
            TestContext.Current.CancellationToken);

        Assert.Equal(BaseUrl + "/v1/gameCenterMatchmakingQueues/1/metrics/matchmakingQueueSizes?limit=5&granularity=PT1H", handler.CapturedRequest!.RequestUri!.ToString());

        var metric = Assert.Single(response.Data);
        Assert.Equal(GameCenterMatchmakingMetricGranularity.OneHour, metric.Granularity);

        var point = Assert.Single(metric.DataPoints!);
        Assert.Equal(new DateTimeOffset(2026, 10, 5, 4, 0, 0, TimeSpan.Zero), point.Start);
        Assert.Equal(new DateTimeOffset(2026, 10, 5, 5, 0, 0, TimeSpan.Zero), point.End);
        Assert.Equal(14, point.Values!.Count);
        Assert.Equal(2.5, point.Values.AverageNumberOfRequests);
        Assert.Equal(3.0, point.Values.P50NumberOfRequests);
        Assert.Equal(4.75, point.Values.P95NumberOfRequests);
    }

    [Fact]
    public async Task MeasuresTheSizeOfAnExperimentQueue()
    {
        var (client, handler) = GetClientWithBody(
            """
            {"data":[{"dataPoints":[{"start":"2026-10-05T04:00:00Z","end":"2026-10-05T05:00:00Z",
            "values":{"count":14}}],"granularity":"PT1H"}],
            "links":{"self":"https://api.appstoreconnect.apple.com/v1/self"}}
            """);

        await client.ListExperimentQueueSizeMetricsForGameCenterMatchmakingQueueAsync(
            "1",
            GameCenterMatchmakingMetricGranularity.OneHour,
            new AppStoreConnectQuery().Limit(5),
            TestContext.Current.CancellationToken);

        Assert.Equal(BaseUrl + "/v1/gameCenterMatchmakingQueues/1/metrics/experimentMatchmakingQueueSizes?limit=5&granularity=PT1H", handler.CapturedRequest!.RequestUri!.ToString());
    }

    [Fact]
    public async Task MeasuresSessions()
    {
        var (client, handler) = GetClientWithBody(
            """
            {"data":[{"dataPoints":[{"start":"2026-10-05T04:00:00Z","end":"2026-10-05T05:00:00Z",
            "values":{"count":14,"averagePlayerCount":2.5,"p50PlayerCount":3.0,"p95PlayerCount":4.75}}],"granularity":"PT1H"}],
            "links":{"self":"https://api.appstoreconnect.apple.com/v1/self"}}
            """);

        var response = await client.ListSessionMetricsForGameCenterMatchmakingQueueAsync(
            "1",
            GameCenterMatchmakingMetricGranularity.OneHour,
            new AppStoreConnectQuery().Limit(5),
            TestContext.Current.CancellationToken);

        Assert.Equal(BaseUrl + "/v1/gameCenterMatchmakingQueues/1/metrics/matchmakingSessions?limit=5&granularity=PT1H", handler.CapturedRequest!.RequestUri!.ToString());

        var metric = Assert.Single(response.Data);
        Assert.Equal(GameCenterMatchmakingMetricGranularity.OneHour, metric.Granularity);

        var point = Assert.Single(metric.DataPoints!);
        Assert.Equal(new DateTimeOffset(2026, 10, 5, 4, 0, 0, TimeSpan.Zero), point.Start);
        Assert.Equal(new DateTimeOffset(2026, 10, 5, 5, 0, 0, TimeSpan.Zero), point.End);
        Assert.Equal(14, point.Values!.Count);
        Assert.Equal(2.5, point.Values.AveragePlayerCount);
        Assert.Equal(3.0, point.Values.P50PlayerCount);
        Assert.Equal(4.75, point.Values.P95PlayerCount);
    }

    [Fact]
    public async Task CountsBooleanResults()
    {
        var (client, handler) = GetClientWithBody(
            """
            {"data":[{"dataPoints":[{"start":"2026-10-05T04:00:00Z","end":"2026-10-05T05:00:00Z",
            "values":{"count":14}}],"dimensions":{"result":{"links":{"groupBy":"https://api.appstoreconnect.apple.com/v1/by-result"},"data":"true"},
            "gameCenterMatchmakingQueue":{"links":{"groupBy":"https://api.appstoreconnect.apple.com/v1/by-gameCenterMatchmakingQueue","related":"https://api.appstoreconnect.apple.com/v1/queue"},"data":{"type":"gameCenterMatchmakingQueues","id":"queue-1"}}},
            "granularity":"PT1H"}],
            "links":{"self":"https://api.appstoreconnect.apple.com/v1/self"}}
            """);

        var response = await client.ListBooleanResultMetricsForGameCenterMatchmakingRuleAsync(
            "1",
            GameCenterMatchmakingMetricGranularity.OneHour,
            new AppStoreConnectQuery().Limit(5),
            TestContext.Current.CancellationToken);

        Assert.Equal(BaseUrl + "/v1/gameCenterMatchmakingRules/1/metrics/matchmakingBooleanRuleResults?limit=5&granularity=PT1H", handler.CapturedRequest!.RequestUri!.ToString());

        var metric = Assert.Single(response.Data);
        Assert.Equal(GameCenterMatchmakingMetricGranularity.OneHour, metric.Granularity);

        var point = Assert.Single(metric.DataPoints!);
        Assert.Equal(new DateTimeOffset(2026, 10, 5, 4, 0, 0, TimeSpan.Zero), point.Start);
        Assert.Equal(new DateTimeOffset(2026, 10, 5, 5, 0, 0, TimeSpan.Zero), point.End);
        Assert.Equal(14, point.Values!.Count);
        Assert.Equal("true", metric.Dimensions!.Result!.Data);
        Assert.Equal("https://api.appstoreconnect.apple.com/v1/by-result", metric.Dimensions.Result.Links!.GroupBy);

        var queue = metric.Dimensions.GameCenterMatchmakingQueue!;
        Assert.Equal("queue-1", queue.Data);
        Assert.Equal("https://api.appstoreconnect.apple.com/v1/by-gameCenterMatchmakingQueue", queue.Links!.GroupBy);
        Assert.Equal("https://api.appstoreconnect.apple.com/v1/queue", queue.Links.Related);
    }

    [Fact]
    public async Task MeasuresNumberResults()
    {
        var (client, handler) = GetClientWithBody(
            """
            {"data":[{"dataPoints":[{"start":"2026-10-05T04:00:00Z","end":"2026-10-05T05:00:00Z",
            "values":{"count":14,"averageResult":0.5,"p50Result":0.25,"p95Result":0.75}}],"dimensions":{"gameCenterMatchmakingQueue":{"links":{"groupBy":"https://api.appstoreconnect.apple.com/v1/by-gameCenterMatchmakingQueue","related":"https://api.appstoreconnect.apple.com/v1/queue"},"data":"queue-1"}},
            "granularity":"PT1H"}],
            "links":{"self":"https://api.appstoreconnect.apple.com/v1/self"}}
            """);

        var response = await client.ListNumberResultMetricsForGameCenterMatchmakingRuleAsync(
            "1",
            GameCenterMatchmakingMetricGranularity.OneHour,
            new AppStoreConnectQuery().Limit(5),
            TestContext.Current.CancellationToken);

        Assert.Equal(BaseUrl + "/v1/gameCenterMatchmakingRules/1/metrics/matchmakingNumberRuleResults?limit=5&granularity=PT1H", handler.CapturedRequest!.RequestUri!.ToString());

        var metric = Assert.Single(response.Data);
        Assert.Equal(GameCenterMatchmakingMetricGranularity.OneHour, metric.Granularity);

        var point = Assert.Single(metric.DataPoints!);
        Assert.Equal(new DateTimeOffset(2026, 10, 5, 4, 0, 0, TimeSpan.Zero), point.Start);
        Assert.Equal(new DateTimeOffset(2026, 10, 5, 5, 0, 0, TimeSpan.Zero), point.End);
        Assert.Equal(14, point.Values!.Count);
        Assert.Equal(0.5, point.Values.AverageResult);
        Assert.Equal(0.25, point.Values.P50Result);
        Assert.Equal(0.75, point.Values.P95Result);

        var queue = metric.Dimensions!.GameCenterMatchmakingQueue!;
        Assert.Equal("queue-1", queue.Data);
        Assert.Equal("https://api.appstoreconnect.apple.com/v1/by-gameCenterMatchmakingQueue", queue.Links!.GroupBy);
        Assert.Equal("https://api.appstoreconnect.apple.com/v1/queue", queue.Links.Related);
    }

    [Fact]
    public async Task CountsRuleErrors()
    {
        var (client, handler) = GetClientWithBody(
            """
            {"data":[{"dataPoints":[{"start":"2026-10-05T04:00:00Z","end":"2026-10-05T05:00:00Z",
            "values":{"count":14}}],"dimensions":{"gameCenterMatchmakingQueue":{"links":{"groupBy":"https://api.appstoreconnect.apple.com/v1/by-gameCenterMatchmakingQueue","related":"https://api.appstoreconnect.apple.com/v1/queue"},"data":{"type":"gameCenterMatchmakingQueues","id":"queue-1"}}},
            "granularity":"PT1H"}],
            "links":{"self":"https://api.appstoreconnect.apple.com/v1/self"}}
            """);

        var response = await client.ListErrorMetricsForGameCenterMatchmakingRuleAsync(
            "1",
            GameCenterMatchmakingMetricGranularity.OneHour,
            new AppStoreConnectQuery().Limit(5),
            TestContext.Current.CancellationToken);

        Assert.Equal(BaseUrl + "/v1/gameCenterMatchmakingRules/1/metrics/matchmakingRuleErrors?limit=5&granularity=PT1H", handler.CapturedRequest!.RequestUri!.ToString());

        var metric = Assert.Single(response.Data);
        Assert.Equal(GameCenterMatchmakingMetricGranularity.OneHour, metric.Granularity);

        var point = Assert.Single(metric.DataPoints!);
        Assert.Equal(new DateTimeOffset(2026, 10, 5, 4, 0, 0, TimeSpan.Zero), point.Start);
        Assert.Equal(new DateTimeOffset(2026, 10, 5, 5, 0, 0, TimeSpan.Zero), point.End);
        Assert.Equal(14, point.Values!.Count);

        var queue = metric.Dimensions!.GameCenterMatchmakingQueue!;
        Assert.Equal("queue-1", queue.Data);
        Assert.Equal("https://api.appstoreconnect.apple.com/v1/by-gameCenterMatchmakingQueue", queue.Links!.GroupBy);
        Assert.Equal("https://api.appstoreconnect.apple.com/v1/queue", queue.Links.Related);
    }

    [Fact]
    public async Task RefusesAGranularityItCannotSend()
    {
        var client = CreateClient(new TestHttpMessageHandler());

        await Assert.ThrowsAsync<ArgumentException>(() => client.ListQueueSizeMetricsForGameCenterMatchmakingQueueAsync(
            "1",
            GameCenterMatchmakingMetricGranularity.OneDay,
            new AppStoreConnectQuery().Parameter("granularity", "PT1H"),
            TestContext.Current.CancellationToken));
        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => client.ListQueueSizeMetricsForGameCenterMatchmakingQueueAsync(
            "1",
            GameCenterMatchmakingMetricGranularity._Unmapped,
            cancellationToken: TestContext.Current.CancellationToken));
    }
}
