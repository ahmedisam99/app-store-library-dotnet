using System;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Enjna.AppStoreConnectApi.Models;
using Enjna.AppStoreConnectApi.Models.Enums;
using Xunit;

namespace Enjna.AppStoreConnectApi.Tests;

public class PerformanceTests
{
    private const string MetricsMediaType = "application/vnd.apple.xcode-metrics+json";
    private const string OverviewMediaType = "application/vnd.apple.xcode-overview+json";
    private const string LogsMediaType = "application/vnd.apple.diagnostic-logs+json";

    private const string BuildId = "43d3a970-273c-4bc9-88ee-aa5c05610ac1";
    private const string SignatureId = "012a219872fe2aa3ca056df08dc9161007a26879a1c1475ca2e2712f7d0aefd7b4";

    [Fact]
    public async Task ReadsThePerfPowerMetricsOfAnApp()
    {
        var json = TestUtilities.ReadResourceAsString("models.performanceAppMetricsResponse.json");
        var (client, handler) = GetClient(json, MetricsMediaType);

        var query = new AppStoreConnectQuery()
            .Filter("deviceType", "all_iphones")
            .Filter("metricType", "LAUNCH", "HANG")
            .Filter("platform", "IOS");

        var metrics = await client.GetPerfPowerMetricsForAppAsync(
            "161309721",
            query,
            TestContext.Current.CancellationToken);

        AssertRequest(
            handler,
            "/v1/apps/161309721/perfPowerMetrics",
            "?filter[deviceType]=all_iphones&filter[metricType]=LAUNCH,HANG&filter[platform]=IOS",
            MetricsMediaType);
        AssertKeepsEveryField(json, metrics);

        Assert.Equal("1.0.0", metrics.Version);
        Assert.Empty(metrics.Insights!.TrendingUp!);

        var insight = Assert.Single(metrics.Insights.Regressions!);
        Assert.Equal(MetricCategory.Launch, insight.MetricCategory);
        Assert.Equal("launchTime", insight.Metric);
        Assert.Equal("2.0", insight.LatestVersion);
        Assert.Equal(2014.3, insight.MaxLatestVersionValue);
        Assert.Equal(["1.0", "1.1", "1.2", "1.3"], insight.ReferenceVersions!);

        var population = insight.Populations![1];
        Assert.Equal("all_iphones", population.Device);
        Assert.Equal("percentile.ninety", population.Percentile);
        Assert.Equal(13, population.DeltaPercentage);
        Assert.Equal(1777.88, population.ReferenceAverageValue);
        Assert.Equal(2014.3, population.LatestVersionValue);

        var product = Assert.Single(metrics.ProductData!);
        Assert.Equal("iOS", product.Platform);

        var category = Assert.Single(product.MetricCategories!);
        Assert.Equal(MetricCategory.Launch, category.Identifier);

        var metric = Assert.Single(category.Metrics!);
        Assert.Equal("launchTime", metric.Identifier);
        Assert.Equal("milliseconds", metric.Unit!.Identifier);
        Assert.Equal("ms", metric.Unit.DisplayName);

        var dataset = metric.Datasets![0];
        Assert.Equal("all_iphones", dataset.FilterCriteria!.Device);
        Assert.Equal("All iPhones", dataset.FilterCriteria.DeviceMarketingName);
        Assert.Equal("percentile.fifty", dataset.FilterCriteria.Percentile);
        Assert.Equal(5, dataset.Points!.Length);
        Assert.Equal("1.0", dataset.Points[0].Version);
        Assert.Equal(768.7, dataset.Points[0].Value);
    }

    [Fact]
    public async Task ReadsThePerfPowerMetricsOfABuild()
    {
        var json = TestUtilities.ReadResourceAsString("models.performanceBuildMetricsResponse.json");
        var (client, handler) = GetClient(json, MetricsMediaType);

        var metrics = await client.GetPerfPowerMetricsForBuildAsync(
            BuildId,
            cancellationToken: TestContext.Current.CancellationToken);

        AssertRequest(handler, $"/v1/builds/{BuildId}/perfPowerMetrics", "", MetricsMediaType);
        Assert.Null(metrics.Insights);

        var category = metrics.ProductData![0].MetricCategories![0];
        Assert.Equal(MetricCategory.Animation, category.Identifier);
        Assert.Equal(["fair", "poor"], category.Metrics![0].Datasets!.Select(dataset => dataset.Points![0].Goal!));
    }

    [Fact]
    public async Task ReadsTheMetricFieldsAppleLeavesOutOfItsExamples()
    {
        const string json = """
            {
              "insights": {
                "trendingUp": [
                  { "metricCategory": "BATTERY", "subSystemLabel": "Display", "highImpact": true }
                ]
              },
              "productData": [
                {
                  "metricCategories": [
                    {
                      "identifier": "BATTERY",
                      "metrics": [
                        {
                          "datasets": [
                            {
                              "points": [
                                {
                                  "value": 0.5,
                                  "errorMargin": 0.1,
                                  "percentageBreakdown": [
                                    { "value": 60, "subSystemLabel": "Processing" },
                                    { "value": 40, "subSystemLabel": "Networking" }
                                  ]
                                }
                              ],
                              "recommendedMetricGoal": { "value": 0.4, "detail": "Based on similar apps." }
                            }
                          ]
                        }
                      ]
                    }
                  ]
                }
              ]
            }
            """;
        var (client, _) = GetClient(json, MetricsMediaType);

        var metrics = await client.GetPerfPowerMetricsForAppAsync(
            "161309721",
            cancellationToken: TestContext.Current.CancellationToken);

        AssertKeepsEveryField(json, metrics);
        Assert.True(metrics.Insights!.TrendingUp![0].HighImpact);
        Assert.Equal("Display", metrics.Insights.TrendingUp[0].SubSystemLabel);

        var dataset = metrics.ProductData![0].MetricCategories![0].Metrics![0].Datasets![0];
        Assert.Equal(0.4, dataset.RecommendedMetricGoal!.Value);
        Assert.Equal(0.1, dataset.Points![0].ErrorMargin);
        Assert.Equal(60, dataset.Points[0].PercentageBreakdown![0].Value);
        Assert.Equal("Networking", dataset.Points[0].PercentageBreakdown![1].SubSystemLabel);
    }

    [Fact]
    public async Task ReadsTheSingleValuesAppleDocumentsWhereItSendsLists()
    {
        const string json = """
            {
              "insights": { "regressions": [{ "referenceVersions": "1.0" }, { "referenceVersions": null }] },
              "productData": [
                {
                  "metricCategories": [
                    {
                      "metrics": [
                        {
                          "datasets": [
                            { "points": [{ "percentageBreakdown": { "value": 60, "subSystemLabel": "Processing" } }] }
                          ]
                        }
                      ]
                    }
                  ]
                }
              ]
            }
            """;
        var (client, _) = GetClient(json, MetricsMediaType);

        var metrics = await client.GetPerfPowerMetricsForAppAsync(
            "161309721",
            cancellationToken: TestContext.Current.CancellationToken);

        Assert.Equal(["1.0"], metrics.Insights!.Regressions![0].ReferenceVersions!);
        Assert.Null(metrics.Insights.Regressions[1].ReferenceVersions);

        var point = metrics.ProductData![0].MetricCategories![0].Metrics![0].Datasets![0].Points![0];
        var breakdown = Assert.Single(point.PercentageBreakdown!);
        Assert.Equal(60, breakdown.Value);
        Assert.Equal("Processing", breakdown.SubSystemLabel);
    }

    // The live API has other names than Apple's reference for these three, as a real response shows.
    [Fact]
    public async Task ReadsAnOverviewWithTheNamesOfTheLiveApi()
    {
        var (client, _) = GetClient(
            """
            {"insights":{"regressions":[{"metric":"onScreen","label":"Display"}]},
            "categories":[{"sections":[{"datasets":[{"points":[{"version":"1.3.0","summary":0.22,"rawSummary":0.37,"low_sample_count":true,"error_margin":5,
            "percentageBreakdown":[{"label":"Display","value":30},{"label":"Networking","value":70}]}]}]}]}]}
            """,
            OverviewMediaType);

        var overview = await client.GetPerformanceOverviewForAppAsync("1234567890", cancellationToken: TestContext.Current.CancellationToken);

        var point = Assert.Single(overview.Categories![0].Sections![0].Datasets![0].Points!);
        Assert.Equal(0.22, point.Value);
        Assert.Equal(5, point.ErrorMargin);
        Assert.Equal(["Display", "Networking"], point.PercentageBreakdown!.Select(part => part.SubSystemLabel));
        Assert.Equal("Display", Assert.Single(overview.Insights!.Regressions!).SubSystemLabel);
    }

    [Fact]
    public async Task ReadsThePerformanceOverviewOfAnApp()
    {
        var json = TestUtilities.ReadResourceAsString("models.performanceOverviewResponse.json");
        var (client, handler) = GetClient(json, OverviewMediaType);

        var overview = await client.GetPerformanceOverviewForAppAsync(
            "1234567890",
            new AppStoreConnectQuery().Filter("deviceType", "all_iphones"),
            TestContext.Current.CancellationToken);

        AssertRequest(
            handler,
            "/v1/apps/1234567890/performanceOverviews",
            "?filter[deviceType]=all_iphones",
            OverviewMediaType);
        AssertKeepsEveryField(json, overview);

        Assert.Equal("com.example.app", overview.AppMetadata!.BundleId);
        Assert.Equal("1234567890", overview.AppMetadata.AppId);
        Assert.Equal("7d1c9f2e-3b52-4f0c-9d0a-8a1f5a1f7c11", overview.TelemetryIdentifier);
        Assert.Equal(MetricCategory.Battery, overview.Insights!.Regressions![0].MetricCategory);
        Assert.Equal(MetricCategory.Hang, overview.Insights.TrendingUp![0].MetricCategory);

        var category = Assert.Single(overview.Categories!);
        Assert.Equal("batteryUsage", category.Identifier);
        Assert.Equal("Battery Usage", category.DisplayName);

        var section = Assert.Single(category.Sections!);
        Assert.Equal("onScreen", section.Identifier);
        Assert.Equal(0.75, section.RelevanceScore);
        Assert.Equal(8, section.SortOrder);
        Assert.Equal("%", section.Unit!.DisplayName);

        var dataset = Assert.Single(section.Datasets!);
        Assert.Equal("percentile.fifty", dataset.FilterCriteria!.Percentile);
        Assert.Equal(0.2, dataset.RecommendedMetricGoal!.Value);

        var point = Assert.Single(dataset.Points!);
        Assert.Equal(0.24, point.Value);
        Assert.Equal(0.05, point.ErrorMargin);
        Assert.Equal(["Display", "Networking"], point.PercentageBreakdown!.Select(part => part.SubSystemLabel!));

        var hang = Assert.Single(overview.Signatures!.TopHangPoint!);
        Assert.Equal("hang-1", hang.SignatureId);
        Assert.Equal("ExampleApp: -[Feed reload] + 23", hang.Signature);
        Assert.Equal(42, hang.Count);
        Assert.Equal(0.61, hang.Weight);
        Assert.Equal("Feed.m", hang.SourceFile);
        Assert.Equal(120, hang.LineNumber);
        Assert.Equal(DiagnosticInsightDirection.Up, hang.TrendInfo);
        Assert.Equal("1.9", hang.MetricsSummary!.ReferenceVersions![0].Version);
        Assert.Equal(0.4, hang.MetricsSummary.ReferenceVersions[0].Value);
        Assert.Equal(DiagnosticInsightDirection.Down, overview.Signatures.TopLaunchPoint![0].TrendInfo);
        Assert.Equal(DiagnosticInsightDirection.Undefined, overview.Signatures.TopDiskWritePoint![0].TrendInfo);
    }

    [Fact]
    public async Task ListsTheDiagnosticSignaturesOfABuild()
    {
        var json = TestUtilities.ReadResourceAsString("models.performanceDiagnosticSignaturesResponse.json");
        var (client, handler) = TestUtilities.GetClientWithBody(json);

        var response = await client.ListDiagnosticSignaturesForBuildAsync(
            BuildId,
            new AppStoreConnectQuery().Filter("diagnosticType", "DISK_WRITES").Limit(2),
            TestContext.Current.CancellationToken);

        AssertRequest(
            handler,
            $"/v1/builds/{BuildId}/diagnosticSignatures",
            "?filter[diagnosticType]=DISK_WRITES&limit=2",
            "application/json");
        AssertKeepsEveryField(json, response);

        Assert.Equal(2, response.Data.Length);
        Assert.Equal(4, response.Meta?.Paging.Total);

        var signature = response.Data[0];
        Assert.Equal("35fd8da9ea3dd8d2a64cb3d458fa59b2b41e66115f7ca5fa34df25a9419c5216dd", signature.Id);
        Assert.Equal(DiagnosticType.DiskWrites, signature.Attributes!.DiagnosticType);
        Assert.Equal(
            "ExampleApp: -[DatabaseConnection executeSQL:enumerateRowsWithBlock:] + 23",
            signature.Attributes.Signature);
        Assert.Equal(0.85, signature.Attributes.Weight);
        Assert.Null(signature.Attributes.Insight);
        Assert.EndsWith("/logs", signature.Relationships!["logs"].Links!.Related);
    }

    [Fact]
    public async Task ReadsTheInsightOfADiagnosticSignature()
    {
        var (client, _) = TestUtilities.GetClientWithBody(
            """
            {
              "data": [
                {
                  "type": "diagnosticSignatures",
                  "id": "1",
                  "attributes": {
                    "diagnosticType": "LAUNCHES",
                    "insight": {
                      "insightType": "TREND",
                      "direction": "UP",
                      "referenceVersions": [{ "version": "1.0", "value": 0.2 }, { "version": "1.1", "value": 0.35 }]
                    }
                  }
                }
              ],
              "links": { "self": "https://api.appstoreconnect.apple.com/v1/builds/1/diagnosticSignatures" }
            }
            """);

        var response = await client.ListDiagnosticSignaturesForBuildAsync(
            BuildId,
            cancellationToken: TestContext.Current.CancellationToken);

        var attributes = response.Data[0].Attributes!;
        Assert.Equal(DiagnosticType.Launches, attributes.DiagnosticType);
        Assert.Equal(DiagnosticInsightType.Trend, attributes.Insight!.InsightType);
        Assert.Equal(DiagnosticInsightDirection.Up, attributes.Insight.Direction);
        Assert.Equal("1.1", attributes.Insight.ReferenceVersions![1].Version);
        Assert.Equal(0.35, attributes.Insight.ReferenceVersions[1].Value);
    }

    [Fact]
    public async Task ListsTheDiagnosticSignatureIdsOfABuild()
    {
        var (client, handler) = TestUtilities.GetClientWithBody(
            $$"""
            {
              "data": [{ "type": "diagnosticSignatures", "id": "{{SignatureId}}" }],
              "links": { "self": "https://api.appstoreconnect.apple.com/v1/builds/1/relationships/diagnosticSignatures" }
            }
            """);

        var response = await client.ListDiagnosticSignatureIdsForBuildAsync(
            BuildId,
            new AppStoreConnectQuery().Limit(200),
            TestContext.Current.CancellationToken);

        AssertRequest(
            handler,
            $"/v1/builds/{BuildId}/relationships/diagnosticSignatures",
            "?limit=200",
            "application/json");

        var identifier = Assert.Single(response.Data);
        Assert.Equal("diagnosticSignatures", identifier.Type);
        Assert.Equal(SignatureId, identifier.Id);
    }

    [Fact]
    public async Task ReadsTheLogsOfADiagnosticSignature()
    {
        var json = TestUtilities.ReadResourceAsString("models.performanceDiagnosticLogsResponse.json");
        var (client, handler) = GetClient(json, LogsMediaType);

        var logs = await client.GetLogsForDiagnosticSignatureAsync(
            SignatureId,
            new AppStoreConnectQuery().Limit(1),
            TestContext.Current.CancellationToken);

        AssertRequest(handler, $"/v1/diagnosticSignatures/{SignatureId}/logs", "?limit=1", LogsMediaType);
        AssertKeepsEveryField(json, logs);

        var product = Assert.Single(logs.ProductData!);
        Assert.Equal(SignatureId, product.SignatureId);

        var insight = Assert.Single(product.DiagnosticInsights!);
        Assert.Equal("SQLiteSpill", insight.InsightsCategory);
        Assert.StartsWith("doc://com.apple.documentation/", insight.InsightsUrl);
        Assert.StartsWith("SQLite spill file detected.", insight.InsightsString);

        var log = Assert.Single(product.DiagnosticLogs!);
        Assert.Equal("disk writes", log.DiagnosticMetaData!.Event);
        Assert.Equal("1073.76 MB", log.DiagnosticMetaData.WritesCaused);
        Assert.Equal("iPhone13_3", log.DiagnosticMetaData.DeviceType);

        var tree = Assert.Single(log.CallStackTree!);
        Assert.False(tree.CallStackPerThread);

        var root = Assert.Single(tree.CallStacks![0].CallStackRootFrames!);
        Assert.Equal("_dispatch_call_block_and_release", root.SymbolName);
        Assert.False(root.IsBlameFrame);

        var blamed = Assert.Single(root.SubFrames!);
        Assert.True(blamed.IsBlameFrame);
        Assert.Equal("+[TaskHandler updateNames]", blamed.SymbolName);
        Assert.Equal("ExampleApp", blamed.BinaryName);
        Assert.Equal("2BE5B0BD-0977-3220-B5CB-EBDB66DC3200", blamed.BinaryUuid);
        Assert.Equal("TaskHandler.m", blamed.FileName);
        Assert.Equal("2381", blamed.LineNumber);
        Assert.Equal("112", blamed.OffsetIntoSymbol);
        Assert.Equal("", blamed.OffsetIntoBinaryTextSegment);
        Assert.Equal("0x102f48b78", blamed.Address);
        Assert.Equal(51, blamed.SampleCount);
    }

    [Fact]
    public async Task ReadsADeepCallStack()
    {
        const int depth = 400;

        var json = new StringBuilder(
            """{ "productData": [{ "diagnosticLogs": [{ "callStackTree": [{ "callStacks": [{ "callStackRootFrames": [""");
        json.Insert(json.Length, """{ "symbolName": "frame", "subFrames": [""", depth);
        json.Insert(json.Length, "]}", depth);
        json.Append("]}]}]}]}]}");

        var (client, _) = GetClient(json.ToString(), LogsMediaType);

        var logs = await client.GetLogsForDiagnosticSignatureAsync(
            SignatureId,
            cancellationToken: TestContext.Current.CancellationToken);

        var frames = logs.ProductData![0].DiagnosticLogs![0].CallStackTree![0].CallStacks![0].CallStackRootFrames!;
        var read = 0;

        while (frames.Length > 0)
        {
            read++;
            frames = frames[0].SubFrames!;
        }

        Assert.Equal(depth, read);
    }

    private static (AppStoreConnectAPIClient Client, TestHttpMessageHandler Handler) GetClient(string json, string mediaType)
    {
        var handler = new TestHttpMessageHandler();
        handler.EnqueueBytes(Encoding.UTF8.GetBytes(json), mediaType);

        return (TestUtilities.CreateClient(handler), handler);
    }

    private static void AssertRequest(TestHttpMessageHandler handler, string path, string query, string accept)
    {
        var request = Assert.Single(handler.CapturedRequests);
        Assert.Equal(HttpMethod.Get, request.Method);
        Assert.Equal(path, request.RequestUri!.AbsolutePath);
        Assert.Equal(query, Uri.UnescapeDataString(request.RequestUri.Query));
        Assert.Equal(accept, request.Headers.Accept.ToString());
        Assert.Null(handler.CapturedRequestBody);
    }

    /// <summary>
    /// Asserts that writing a response back gives the JSON it was read from, so a field without a
    /// property to hold it fails the test.
    /// </summary>
    private static void AssertKeepsEveryField<T>(string json, T response)
    {
        TestUtilities.AssertJsonEquivalent(
            json,
            JsonSerializer.Serialize(response, AppStoreConnectAPIClient.JsonOptions));
    }
}
