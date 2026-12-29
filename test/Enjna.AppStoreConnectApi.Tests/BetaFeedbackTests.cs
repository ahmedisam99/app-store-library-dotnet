using System;
using System.Net.Http;
using System.Threading.Tasks;
using Enjna.AppStoreConnectApi.Models;
using Enjna.AppStoreConnectApi.Models.Enums;
using Xunit;
using static Enjna.AppStoreConnectApi.Tests.TestUtilities;

namespace Enjna.AppStoreConnectApi.Tests;

public class BetaFeedbackTests
{
    // Everything a crash and a screenshot have in common.
    private const string Attributes =
        """
        "createdDate":"2026-12-01T09:30:00.123Z","comment":"It closed when I opened the map.","email":"hiker@example.com",
        "deviceModel":"iPhone18_1","osVersion":"26.1","locale":"en-US","timeZone":"America/Los_Angeles","architecture":"arm64e",
        "connectionType":"MOBILE_DATA","pairedAppleWatch":"Watch7_1, watchOS 26.1","appUptimeInMilliseconds":4200000000,
        "diskBytesAvailable":81000000000,"diskBytesTotal":255000000000,"batteryPercentage":64,"screenWidthInPoints":402,
        "screenHeightInPoints":874,"appPlatform":"IOS","devicePlatform":"VISION_OS","deviceFamily":"IPHONE","buildBundleId":"com.example.trails"
        """;

    [Fact]
    public async Task ListsCrashesWithTheirTesters()
    {
        var (client, handler) = GetClientWithBody(
            """{"data":[{"type":"betaFeedbackCrashSubmissions","id":"crash-1","attributes":{""" + Attributes + """
            },"relationships":{"crashLog":{"links":{"related":"https://api.appstoreconnect.apple.com/v1/betaFeedbackCrashSubmissions/crash-1/crashLog"}},
            "tester":{"data":{"type":"betaTesters","id":"tester-1"}}}}],
            "included":[{"type":"betaTesters","id":"tester-1","attributes":{"firstName":"Anne"}}],
            "links":{"self":"https://api.appstoreconnect.apple.com/v1/apps/1/betaFeedbackCrashSubmissions"},"meta":{"paging":{"total":1,"limit":200}}}
            """);

        var response = await client.ListBetaFeedbackCrashSubmissionsForAppAsync(
            "1",
            new AppStoreConnectQuery().Filter("appPlatform", "IOS").Sort("-createdDate").Include("tester").Limit(200),
            TestContext.Current.CancellationToken);

        Assert.Equal(HttpMethod.Get, handler.CapturedRequest!.Method);
        Assert.Equal(
            BaseUrl + "/v1/apps/1/betaFeedbackCrashSubmissions?filter[appPlatform]=IOS&sort=-createdDate&include=tester&limit=200",
            handler.CapturedRequest.RequestUri!.ToString());

        var crash = Assert.Single(response.Data);
        Assert.Equal("betaFeedbackCrashSubmissions", crash.Type);
        Assert.Equal("crash-1", crash.Id);
        Assert.EndsWith("/crashLog", crash.Relationships!["crashLog"].Links!.Related);
        Assert.True(response.TryGetIncluded<BetaTester>("betaTesters", crash.Relationships["tester"].ToOne()!.Id, out var tester));
        Assert.Equal("Anne", tester.Attributes!.FirstName);

        var attributes = crash.Attributes!;
        Assert.Equal(DateTimeOffset.Parse("2026-12-01T09:30:00.123Z"), attributes.CreatedDate);
        Assert.Equal("It closed when I opened the map.", attributes.Comment);
        Assert.Equal("hiker@example.com", attributes.Email);
        Assert.Equal("iPhone18_1", attributes.DeviceModel);
        Assert.Equal("26.1", attributes.OsVersion);
        Assert.Equal("en-US", attributes.Locale);
        Assert.Equal("America/Los_Angeles", attributes.TimeZone);
        Assert.Equal("arm64e", attributes.Architecture);
        Assert.Equal(DeviceConnectionType.MobileData, attributes.ConnectionType);
        Assert.Equal("Watch7_1, watchOS 26.1", attributes.PairedAppleWatch);
        Assert.Equal(4200000000, attributes.AppUptimeInMilliseconds);
        Assert.Equal(81000000000, attributes.DiskBytesAvailable);
        Assert.Equal(255000000000, attributes.DiskBytesTotal);
        Assert.Equal(64, attributes.BatteryPercentage);
        Assert.Equal(402, attributes.ScreenWidthInPoints);
        Assert.Equal(874, attributes.ScreenHeightInPoints);
        Assert.Equal(Platform.Ios, attributes.AppPlatform);
        Assert.Equal(Platform.VisionOs, attributes.DevicePlatform);
        Assert.Equal(DeviceFamily.Iphone, attributes.DeviceFamily);
        Assert.Equal("com.example.trails", attributes.BuildBundleId);
    }

    [Fact]
    public async Task ReadsScreenshots()
    {
        var (client, handler) = GetClientWithBody(
            """{"data":{"type":"betaFeedbackScreenshotSubmissions","id":"screenshot-1","attributes":{""" + Attributes + """
            ,"screenshots":[{"url":"https://example.com/screenshot.jpg","width":1206,"height":2622,"expirationDate":"2026-12-02T09:30:00Z"}]}}}
            """);

        var response = await client.GetBetaFeedbackScreenshotSubmissionAsync(
            "screenshot-1",
            new AppStoreConnectQuery().Include("build"),
            TestContext.Current.CancellationToken);

        Assert.Equal(BaseUrl + "/v1/betaFeedbackScreenshotSubmissions/screenshot-1?include=build", handler.CapturedRequest!.RequestUri!.ToString());

        var attributes = response.Data.Attributes!;
        Assert.Equal(DateTimeOffset.Parse("2026-12-01T09:30:00.123Z"), attributes.CreatedDate);
        Assert.Equal("It closed when I opened the map.", attributes.Comment);
        Assert.Equal("hiker@example.com", attributes.Email);
        Assert.Equal("iPhone18_1", attributes.DeviceModel);
        Assert.Equal("26.1", attributes.OsVersion);
        Assert.Equal("en-US", attributes.Locale);
        Assert.Equal("America/Los_Angeles", attributes.TimeZone);
        Assert.Equal("arm64e", attributes.Architecture);
        Assert.Equal(DeviceConnectionType.MobileData, attributes.ConnectionType);
        Assert.Equal("Watch7_1, watchOS 26.1", attributes.PairedAppleWatch);
        Assert.Equal(4200000000, attributes.AppUptimeInMilliseconds);
        Assert.Equal(81000000000, attributes.DiskBytesAvailable);
        Assert.Equal(255000000000, attributes.DiskBytesTotal);
        Assert.Equal(64, attributes.BatteryPercentage);
        Assert.Equal(402, attributes.ScreenWidthInPoints);
        Assert.Equal(874, attributes.ScreenHeightInPoints);
        Assert.Equal(Platform.Ios, attributes.AppPlatform);
        Assert.Equal(Platform.VisionOs, attributes.DevicePlatform);
        Assert.Equal(DeviceFamily.Iphone, attributes.DeviceFamily);
        Assert.Equal("com.example.trails", attributes.BuildBundleId);

        var screenshot = Assert.Single(attributes.Screenshots!);
        Assert.Equal("https://example.com/screenshot.jpg", screenshot.Url);
        Assert.Equal(1206, screenshot.Width);
        Assert.Equal(2622, screenshot.Height);
        Assert.Equal(DateTimeOffset.Parse("2026-12-02T09:30:00Z"), screenshot.ExpirationDate);
    }

    [Fact]
    public async Task ReadsTheLogOfACrash()
    {
        var (client, handler) = GetClientWithBody(
            """{"data":{"type":"betaCrashLogs","id":"log-1","attributes":{"logText":"Incident Identifier: 00000000\nException Type: EXC_CRASH (SIGABRT)"}}}""");

        var response = await client.GetCrashLogForBetaFeedbackCrashSubmissionAsync(
            "crash-1",
            cancellationToken: TestContext.Current.CancellationToken);

        Assert.Equal(BaseUrl + "/v1/betaFeedbackCrashSubmissions/crash-1/crashLog", handler.CapturedRequest!.RequestUri!.ToString());
        Assert.Equal("betaCrashLogs", response.Data.Type);
        Assert.Equal("log-1", response.Data.Id);
        Assert.Equal("Incident Identifier: 00000000\nException Type: EXC_CRASH (SIGABRT)", response.Data.Attributes!.LogText);
    }

    [Fact]
    public async Task ReadsEveryRouteWithItsQuery()
    {
        var query = new AppStoreConnectQuery().Limit(5);

        await AssertList("/v1/apps/1/relationships/betaFeedbackCrashSubmissions", (client, token) => client.ListBetaFeedbackCrashSubmissionIdsForAppAsync("1", query, token));
        await AssertList("/v1/apps/1/betaFeedbackScreenshotSubmissions", (client, token) => client.ListBetaFeedbackScreenshotSubmissionsForAppAsync("1", query, token));
        await AssertList("/v1/apps/1/relationships/betaFeedbackScreenshotSubmissions", (client, token) => client.ListBetaFeedbackScreenshotSubmissionIdsForAppAsync("1", query, token));

        await AssertRead("/v1/betaFeedbackCrashSubmissions/1?include=build,tester", (client, token) => client.GetBetaFeedbackCrashSubmissionAsync("1", new AppStoreConnectQuery().Include("build", "tester"), token));
        await AssertRead("/v1/betaFeedbackCrashSubmissions/1/relationships/crashLog", (client, token) => client.GetCrashLogIdForBetaFeedbackCrashSubmissionAsync("1", token));
        await AssertRead("/v1/betaCrashLogs/1?fields[betaCrashLogs]=logText", (client, token) => client.GetBetaCrashLogAsync("1", new AppStoreConnectQuery().Fields("betaCrashLogs", "logText"), token));
    }

    [Fact]
    public async Task DeletesFeedbackWithoutABody()
    {
        await AssertDelete("/v1/betaFeedbackCrashSubmissions/1", (client, token) => client.DeleteBetaFeedbackCrashSubmissionAsync("1", token));
        await AssertDelete("/v1/betaFeedbackScreenshotSubmissions/1", (client, token) => client.DeleteBetaFeedbackScreenshotSubmissionAsync("1", token));
    }
}
