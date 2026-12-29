using System;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using Enjna.AppStoreConnectApi.Models;
using Enjna.AppStoreConnectApi.Models.Enums;
using Xunit;
using static Enjna.AppStoreConnectApi.Tests.TestUtilities;

namespace Enjna.AppStoreConnectApi.Tests;

public class CiBuildRunTests
{
    private const string BuildRunId = "56c512e6-111e-4067-8e88-640c28ce91a7";

    [Fact]
    public async Task ReadsABuild()
    {
        var (client, handler) = GetClientWithJson("models.ciBuildRunResponse.json");

        var response = await client.GetCiBuildRunAsync(
            BuildRunId,
            new AppStoreConnectQuery().Include("workflow", "sourceBranchOrTag"),
            TestContext.Current.CancellationToken);

        Assert.Equal(HttpMethod.Get, handler.CapturedRequest!.Method);
        Assert.Equal(BaseUrl + $"/v1/ciBuildRuns/{BuildRunId}?include=workflow,sourceBranchOrTag", handler.CapturedRequest.RequestUri!.ToString());
        Assert.Equal(BuildRunId, response.Data.Id);

        var attributes = response.Data.Attributes!;
        Assert.Equal(1, attributes.Number);
        Assert.Equal(DateTimeOffset.Parse("2021-08-17T17:48:11.806Z"), attributes.CreatedDate);
        Assert.Null(attributes.StartedDate);
        Assert.Null(attributes.FinishedDate);
        Assert.False(attributes.IsPullRequestBuild);
        Assert.Null(attributes.IssueCounts);
        Assert.Equal(CiExecutionProgress.Pending, attributes.ExecutionProgress);
        Assert.Null(attributes.CompletionStatus);
        Assert.Equal(CiBuildRunStartReason.Manual, attributes.StartReason);
        Assert.Null(attributes.CancelReason);

        var source = attributes.SourceCommit!;
        Assert.Equal("SHA", source.CommitSha);
        Assert.Equal("Summary Message.\n\nSome more details about the commit.", source.Message);
        Assert.Equal("Source Author", source.Author!.DisplayName);
        Assert.Equal("", source.Author.AvatarUrl);
        Assert.Equal("Source Committer", source.Committer!.DisplayName);
        Assert.Equal("https://example.com/commit/abc123", source.WebUrl);

        var destination = attributes.DestinationCommit!;
        Assert.Equal("A commit hash.", destination.CommitSha);
        Assert.Equal("BASE MESSAGE", destination.Message);
        Assert.Equal("https://example.com/user/avatar/author.png", destination.Author!.AvatarUrl);
        Assert.Equal("Base Committer", destination.Committer!.DisplayName);
        Assert.Equal("https://example.com/commit/xyz987", destination.WebUrl);
    }

    [Fact]
    public async Task ListsTheBuildsOfAWorkflowWithValuesItDoesNotKnow()
    {
        var (client, handler) = GetClientWithBody(
            """
            {"data":[
              {"type":"ciBuildRuns","id":"3","attributes":{"number":3,"startedDate":"2021-08-17T17:50:00Z","finishedDate":"2021-08-17T18:00:00Z",
               "issueCounts":{"analyzerWarnings":1,"errors":2,"testFailures":3,"warnings":4},"executionProgress":"COMPLETE",
               "completionStatus":"CANCELED","startReason":"SCHEDULE","cancelReason":"AUTOMATICALLY_BY_NEWER_BUILD"}},
              {"type":"ciBuildRuns","id":"2","attributes":{"number":2,"executionProgress":"PAUSED","completionStatus":"LOST","startReason":"MAGIC","cancelReason":"MOOD"}}
            ],"links":{"self":"https://api.appstoreconnect.apple.com/v1/ciWorkflows/1/buildRuns"}}
            """);

        var response = await client.ListBuildRunsForCiWorkflowAsync(
            "1",
            new AppStoreConnectQuery().Sort("-number").Limit(200),
            TestContext.Current.CancellationToken);

        Assert.Equal(HttpMethod.Get, handler.CapturedRequest!.Method);
        Assert.Equal(BaseUrl + "/v1/ciWorkflows/1/buildRuns?sort=-number&limit=200", handler.CapturedRequest.RequestUri!.ToString());

        var canceled = response.Data[0].Attributes!;
        Assert.Equal(DateTimeOffset.Parse("2021-08-17T17:50:00Z"), canceled.StartedDate);
        Assert.Equal(DateTimeOffset.Parse("2021-08-17T18:00:00Z"), canceled.FinishedDate);
        Assert.Equal((1, 2, 3, 4), (canceled.IssueCounts!.AnalyzerWarnings, canceled.IssueCounts.Errors, canceled.IssueCounts.TestFailures, canceled.IssueCounts.Warnings));
        Assert.Equal(CiExecutionProgress.Complete, canceled.ExecutionProgress);
        Assert.Equal(CiCompletionStatus.Canceled, canceled.CompletionStatus);
        Assert.Equal(CiBuildRunStartReason.Schedule, canceled.StartReason);
        Assert.Equal(CiBuildRunCancelReason.AutomaticallyByNewerBuild, canceled.CancelReason);

        var unknown = response.Data[1].Attributes!;
        Assert.Equal(2, unknown.Number);
        Assert.Equal(CiExecutionProgress._Unmapped, unknown.ExecutionProgress);
        Assert.Equal(CiCompletionStatus._Unmapped, unknown.CompletionStatus);
        Assert.Equal(CiBuildRunStartReason._Unmapped, unknown.StartReason);
        Assert.Equal(CiBuildRunCancelReason._Unmapped, unknown.CancelReason);
    }

    [Fact]
    public async Task StartsABuildOfABranchWhoseCommitAppleDoesNotKnowYet()
    {
        // The response as a caller of the live API reported it.
        var (client, handler) = GetClientWithBody(
            """
            {"data":{"type":"ciBuildRuns","id":"574f26a1-193c-409e-98ab-33ed4105a2ff","attributes":{"number":27802,"createdDate":"2025-01-19T02:33:23.957Z",
            "startedDate":null,"finishedDate":null,"sourceCommit":{"commitSha":"","message":"","author":{"displayName":"","avatarUrl":""},
            "committer":{"displayName":"","avatarUrl":""},"webUrl":""},"destinationCommit":null,"isPullRequestBuild":false,"issueCounts":null,
            "executionProgress":"PENDING","completionStatus":null,"startReason":"MANUAL","cancelReason":null}}}
            """,
            HttpStatusCode.Created);

        var response = await client.CreateCiBuildRunAsync(
            new CiBuildRunCreateRequest
            {
                Data = new CiBuildRunCreateRequestData
                {
                    Attributes = new CiBuildRunCreateRequestDataAttributes { Clean = true },
                    Relationships = new CiBuildRunCreateRequestDataRelationships
                    {
                        Workflow = RelationshipDeclaration.To("ciWorkflows", "workflow"),
                        SourceBranchOrTag = RelationshipDeclaration.To("scmGitReferences", "branch")
                    }
                }
            },
            TestContext.Current.CancellationToken);

        AssertSentJson(handler, HttpMethod.Post, "/v1/ciBuildRuns", """
            {"data":{"type":"ciBuildRuns","attributes":{"clean":true},"relationships":{
            "workflow":{"data":{"type":"ciWorkflows","id":"workflow"}},
            "sourceBranchOrTag":{"data":{"type":"scmGitReferences","id":"branch"}}}}}
            """);
        Assert.Equal(27802, response.Data.Attributes!.Number);
        Assert.Equal("", response.Data.Attributes.SourceCommit!.CommitSha);
        Assert.Equal("", response.Data.Attributes.SourceCommit.WebUrl);
        Assert.Equal("", response.Data.Attributes.SourceCommit.Author!.AvatarUrl);
    }

    [Fact]
    public async Task StartsABuildOfAPullRequestWithoutABranch()
    {
        var (client, handler) = GetClientWithJson("models.ciBuildRunResponse.json", HttpStatusCode.Created);

        await client.CreateCiBuildRunAsync(
            Start(new CiBuildRunCreateRequestDataRelationships
            {
                Workflow = RelationshipDeclaration.To("ciWorkflows", "workflow"),
                SourceBranchOrTag = null,
                PullRequest = RelationshipDeclaration.To("scmPullRequests", "pull-request")
            }),
            TestContext.Current.CancellationToken);

        AssertSentJson(handler, HttpMethod.Post, "/v1/ciBuildRuns", """
            {"data":{"type":"ciBuildRuns","relationships":{
            "workflow":{"data":{"type":"ciWorkflows","id":"workflow"}},
            "pullRequest":{"data":{"type":"scmPullRequests","id":"pull-request"}}}}}
            """);
    }

    [Fact]
    public async Task RunsAnEarlierBuildAgain()
    {
        var (client, handler) = GetClientWithJson("models.ciBuildRunResponse.json", HttpStatusCode.Created);

        await client.CreateCiBuildRunAsync(
            Start(new CiBuildRunCreateRequestDataRelationships
            {
                Workflow = RelationshipDeclaration.To("ciWorkflows", "workflow"),
                SourceBranchOrTag = null,
                BuildRun = RelationshipDeclaration.To("ciBuildRuns", BuildRunId)
            }),
            TestContext.Current.CancellationToken);

        AssertSentJson(handler, HttpMethod.Post, "/v1/ciBuildRuns", """
            {"data":{"type":"ciBuildRuns","relationships":{
            "workflow":{"data":{"type":"ciWorkflows","id":"workflow"}},
            "buildRun":{"data":{"type":"ciBuildRuns","id":"56c512e6-111e-4067-8e88-640c28ce91a7"}}}}}
            """);
    }

    [Fact]
    public async Task ListsWhatBelongsToABuild()
    {
        var query = new AppStoreConnectQuery().Limit(5);

        await AssertList("/v1/ciProducts/1/buildRuns", (client, token) => client.ListBuildRunsForCiProductAsync("1", query, token));
        await AssertList("/v1/ciBuildRuns/1/actions", (client, token) => client.ListActionsForCiBuildRunAsync("1", query, token));
        await AssertList("/v1/ciBuildRuns/1/builds", (client, token) => client.ListBuildsForCiBuildRunAsync("1", query, token));
    }

    private static CiBuildRunCreateRequest Start(CiBuildRunCreateRequestDataRelationships relationships) => new()
    {
        Data = new CiBuildRunCreateRequestData { Relationships = relationships }
    };
}
