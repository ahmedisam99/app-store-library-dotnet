using System;
using System.Net.Http;
using System.Threading.Tasks;
using Enjna.AppStoreConnectApi.Models;
using Enjna.AppStoreConnectApi.Models.Enums;
using Xunit;
using static Enjna.AppStoreConnectApi.Tests.TestUtilities;

namespace Enjna.AppStoreConnectApi.Tests;

public class CiBuildActionTests
{
    private const string ActionId = "6034552c-6cc0-4ac3-ad18-c3d24970882d";

    [Fact]
    public async Task ReadsAnActionWithItsBuild()
    {
        var (client, handler) = GetClientWithJson("models.ciBuildActionResponse.json");

        var response = await client.GetCiBuildActionAsync(
            ActionId,
            new AppStoreConnectQuery().Include("buildRun"),
            TestContext.Current.CancellationToken);

        Assert.Equal(HttpMethod.Get, handler.CapturedRequest!.Method);
        Assert.Equal(BaseUrl + $"/v1/ciBuildActions/{ActionId}?include=buildRun", handler.CapturedRequest.RequestUri!.ToString());
        Assert.Equal(ActionId, response.Data.Id);
        Assert.Equal("archive", response.Data.Attributes!.Name);
        Assert.Equal(CiActionType.Archive, response.Data.Attributes.ActionType);
        Assert.Equal(CiExecutionProgress.Pending, response.Data.Attributes.ExecutionProgress);
        Assert.Null(response.Data.Attributes.CompletionStatus);
        Assert.True(response.Data.Attributes.IsRequiredToPass);

        var buildRunId = response.Data.Relationships!["buildRun"].ToOne()!.Id;
        Assert.True(response.TryGetIncluded<CiBuildRun>("ciBuildRuns", buildRunId, out var buildRun));
        Assert.Equal(1, buildRun.Attributes!.Number);
    }

    [Fact]
    public async Task ReadsTheResultOfAnAction()
    {
        var (client, handler) = GetClientWithBody(
            """
            {"data":[{"type":"ciBuildActions","id":"1","attributes":{"name":"Test iOS","actionType":"TEST","startedDate":"2021-08-17T17:50:00Z",
            "finishedDate":"2021-08-17T18:00:00Z","issueCounts":{"analyzerWarnings":0,"errors":0,"testFailures":3,"warnings":0},
            "executionProgress":"COMPLETE","completionStatus":"FAILED","isRequiredToPass":false}}],
            "links":{"self":"https://api.appstoreconnect.apple.com/v1/ciBuildRuns/1/actions"}}
            """);

        var response = await client.ListActionsForCiBuildRunAsync("1", cancellationToken: TestContext.Current.CancellationToken);

        Assert.Equal(BaseUrl + "/v1/ciBuildRuns/1/actions", handler.CapturedRequest!.RequestUri!.ToString());

        var attributes = Assert.Single(response.Data).Attributes!;
        Assert.Equal(DateTimeOffset.Parse("2021-08-17T17:50:00Z"), attributes.StartedDate);
        Assert.Equal(DateTimeOffset.Parse("2021-08-17T18:00:00Z"), attributes.FinishedDate);
        Assert.Equal(3, attributes.IssueCounts!.TestFailures);
        Assert.Equal(CiCompletionStatus.Failed, attributes.CompletionStatus);
        Assert.False(attributes.IsRequiredToPass);
    }

    [Fact]
    public async Task ReadsAnArtifact()
    {
        var (client, handler) = GetClientWithJson("models.ciArtifactResponse.json");

        var response = await client.GetCiArtifactAsync(
            "73be0e4e-6da2-471a-b652-47bd99885dbc",
            new AppStoreConnectQuery().Fields("ciArtifacts", "fileType", "fileName", "fileSize", "downloadUrl"),
            TestContext.Current.CancellationToken);

        Assert.Equal(HttpMethod.Get, handler.CapturedRequest!.Method);
        Assert.Equal(
            BaseUrl + "/v1/ciArtifacts/73be0e4e-6da2-471a-b652-47bd99885dbc?fields[ciArtifacts]=fileType,fileName,fileSize,downloadUrl",
            handler.CapturedRequest.RequestUri!.ToString());
        Assert.Equal("73be0e4e-6da2-471a-b652-47bd99885dbc", response.Data.Id);
        Assert.Equal(CiArtifactFileType.LogBundle, response.Data.Attributes!.FileType);
        Assert.Equal("exampleName", response.Data.Attributes.FileName);
        Assert.Equal(19, response.Data.Attributes.FileSize);
        Assert.Equal("https://example.com/url-to-artifact", response.Data.Attributes.DownloadUrl);
    }

    [Fact]
    public async Task ListsTheIssuesOfAnAction()
    {
        var (client, handler) = GetClientWithJson("models.ciIssuesResponse.json");

        var response = await client.ListIssuesForCiBuildActionAsync(
            "2488c5ec-ee0c-425e-902b-41c1e88208ca",
            new AppStoreConnectQuery().Limit(200),
            TestContext.Current.CancellationToken);

        Assert.Equal(HttpMethod.Get, handler.CapturedRequest!.Method);
        Assert.Equal(BaseUrl + "/v1/ciBuildActions/2488c5ec-ee0c-425e-902b-41c1e88208ca/issues?limit=200", handler.CapturedRequest.RequestUri!.ToString());

        var issue = Assert.Single(response.Data);
        Assert.Equal("b5ed3706-96e4-4111-be17-049fb365b72e", issue.Id);
        Assert.Equal(CiIssueType.Error, issue.Attributes!.IssueType);
        Assert.Equal("An example message.", issue.Attributes.Message);
        Assert.Equal("/path/to/the/file/that/contains/the/issue", issue.Attributes.FileSource!.Path);
        Assert.Equal(42, issue.Attributes.FileSource.LineNumber);
        Assert.Null(issue.Attributes.Category);
    }

    [Fact]
    public async Task ReadsAnIssueWithoutALine()
    {
        var (client, handler) = GetClientWithBody(
            """{"data":{"type":"ciIssues","id":"1","attributes":{"issueType":"NOTE","message":"It broke.","fileSource":{"path":"","lineNumber":9223372036854775807},"category":"Run Script"}}}""");

        var response = await client.GetCiIssueAsync("1", cancellationToken: TestContext.Current.CancellationToken);

        Assert.Equal(BaseUrl + "/v1/ciIssues/1", handler.CapturedRequest!.RequestUri!.ToString());
        Assert.Equal(CiIssueType._Unmapped, response.Data.Attributes!.IssueType);
        Assert.Equal("It broke.", response.Data.Attributes.Message);
        Assert.Equal(long.MaxValue, response.Data.Attributes.FileSource!.LineNumber);
        Assert.Equal("Run Script", response.Data.Attributes.Category);
    }

    [Fact]
    public async Task ListsTheTestResultsOfAnAction()
    {
        var (client, handler) = GetClientWithJson("models.ciTestResultsResponse.json");

        var response = await client.ListTestResultsForCiBuildActionAsync(
            "d871dabb-2c2c-4012-aff5-abb427bcb3a3",
            new AppStoreConnectQuery().Limit(200),
            TestContext.Current.CancellationToken);

        Assert.Equal(HttpMethod.Get, handler.CapturedRequest!.Method);
        Assert.Equal(BaseUrl + "/v1/ciBuildActions/d871dabb-2c2c-4012-aff5-abb427bcb3a3/testResults?limit=200", handler.CapturedRequest.RequestUri!.ToString());

        var attributes = Assert.Single(response.Data).Attributes!;
        Assert.Equal("TestClass", attributes.ClassName);
        Assert.Equal("TestName", attributes.Name);
        Assert.Equal(CiTestStatus.Success, attributes.Status);
        Assert.Equal("path", attributes.FileSource!.Path);
        Assert.Equal(100, attributes.FileSource.LineNumber);
        Assert.Null(attributes.Message);

        var device = Assert.Single(attributes.DestinationTestResults!);
        Assert.Equal("8d1bff05-2b9c-4cc4-9225-e2cd41dee260", device.Uuid);
        Assert.Equal("iPhone X", device.DeviceName);
        Assert.Equal("11.4.1", device.OsVersion);
        Assert.Equal(CiTestStatus.Success, device.Status);
        Assert.Equal(6.600471973, device.Duration);
    }

    [Fact]
    public async Task ListsAndReadsTheRestOfAnAction()
    {
        await AssertList("/v1/ciBuildActions/1/artifacts", (client, token) => client.ListArtifactsForCiBuildActionAsync("1", new AppStoreConnectQuery().Limit(5), token));
        await AssertRead("/v1/ciBuildActions/1/buildRun?include=workflow", (client, token) => client.GetBuildRunForCiBuildActionAsync("1", new AppStoreConnectQuery().Include("workflow"), token));
        await AssertRead("/v1/ciTestResults/1", (client, token) => client.GetCiTestResultAsync("1", cancellationToken: token));
    }
}
