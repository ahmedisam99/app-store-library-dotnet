using System;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Threading.Tasks;
using Enjna.AppStoreConnectApi.Models;
using Enjna.AppStoreConnectApi.Models.Enums;
using Xunit;
using static Enjna.AppStoreConnectApi.Tests.TestUtilities;

namespace Enjna.AppStoreConnectApi.Tests;

public class CiWorkflowTests
{
    private const string WorkflowId = "3fa0575f-4de0-44cb-bf0f-9aa2651c2f1f";

    [Fact]
    public async Task ReadsAWorkflow()
    {
        var (client, handler) = GetClientWithJson("models.ciWorkflowResponse.json");

        var response = await client.GetCiWorkflowAsync(
            WorkflowId,
            new AppStoreConnectQuery().Include("product", "repository", "xcodeVersion", "macOsVersion"),
            TestContext.Current.CancellationToken);

        Assert.Equal(HttpMethod.Get, handler.CapturedRequest!.Method);
        Assert.Equal(
            BaseUrl + $"/v1/ciWorkflows/{WorkflowId}?include=product,repository,xcodeVersion,macOsVersion",
            handler.CapturedRequest.RequestUri!.ToString());
        Assert.Equal(WorkflowId, response.Data.Id);
        Assert.Equal("Xcode12E507:stable", response.Data.Relationships!["xcodeVersion"].ToOne()!.Id);

        var attributes = response.Data.Attributes!;
        Assert.Equal("My Workflow", attributes.Name);
        Assert.Equal("", attributes.Description);
        Assert.False(attributes.BranchStartCondition!.Source!.IsAllMatch);
        Assert.Equal("main", Assert.Single(attributes.BranchStartCondition.Source.Patterns!).Pattern);
        Assert.False(attributes.BranchStartCondition.Source.Patterns![0].IsPrefix);
        Assert.Equal(CiFilesAndFoldersRuleMode.StartIfAnyFileMatches, attributes.BranchStartCondition.FilesAndFoldersRule!.Mode);
        Assert.Empty(attributes.BranchStartCondition.FilesAndFoldersRule.Matchers!);
        Assert.True(attributes.BranchStartCondition.AutoCancel);
        Assert.Null(attributes.TagStartCondition);
        Assert.Null(attributes.PullRequestStartCondition);
        Assert.Null(attributes.ScheduledStartCondition);
        Assert.True(attributes.IsEnabled);
        Assert.False(attributes.IsLockedForEditing);
        Assert.False(attributes.Clean);
        Assert.Equal("MyXcodeProject.xcodeproj", attributes.ContainerFilePath);
        Assert.Null(attributes.LastModifiedDate);

        var action = Assert.Single(attributes.Actions!);
        Assert.Equal("Archive iOS", action.Name);
        Assert.Equal(CiActionType.Archive, action.ActionType);
        Assert.Null(action.Destination);
        Assert.Null(action.BuildDistributionAudience);
        Assert.Null(action.TestConfiguration);
        Assert.Equal("MyApp", action.Scheme);
        Assert.Equal(CiActionPlatform.Ios, action.Platform);
        Assert.True(action.IsRequiredToPass);
    }

    [Fact]
    public async Task CreatesTheWorkflowOfApplesExample()
    {
        var (client, handler) = GetClientWithJson("models.ciWorkflowResponse.json", HttpStatusCode.Created);

        var response = await client.CreateCiWorkflowAsync(
            CreateRequest(attributes =>
            {
                attributes.IsLockedForEditing = false;
                attributes.BranchStartCondition = new CiBranchStartCondition
                {
                    Source = Only("main"),
                    FilesAndFoldersRule = new CiFilesAndFoldersRule
                    {
                        Mode = CiFilesAndFoldersRuleMode.StartIfAnyFileMatches,
                        Matchers = []
                    },
                    AutoCancel = true
                };
            }),
            TestContext.Current.CancellationToken);

        AssertSent(handler, HttpMethod.Post, "/v1/ciWorkflows", "models.ciWorkflowCreateRequest.json");
        Assert.Equal(WorkflowId, response.Data.Id);
    }

    [Fact]
    public async Task CreatesAWorkflowThatStartsOnlyByHandWithNoOtherStartCondition()
    {
        var (client, handler) = GetClientWithJson("models.ciWorkflowResponse.json", HttpStatusCode.Created);

        await client.CreateCiWorkflowAsync(
            CreateRequest(attributes => attributes.ManualBranchStartCondition = new CiManualBranchStartCondition { Source = Only("main") }),
            TestContext.Current.CancellationToken);

        var attributes = JsonNode.Parse(handler.CapturedRequestBody!)!["data"]!["attributes"]!.AsObject();
        var condition = Assert.Single(attributes, attribute => attribute.Key.EndsWith("StartCondition", StringComparison.Ordinal));
        Assert.Equal("manualBranchStartCondition", condition.Key);
        Assert.Equal("""{"source":{"isAllMatch":false,"patterns":[{"pattern":"main","isPrefix":false}]}}""", condition.Value!.ToJsonString());
    }

    [Fact]
    public async Task ChangesOnlyWhatIsAssigned()
    {
        var (client, handler) = GetClientWithJson("models.ciWorkflowResponse.json");

        var response = await client.UpdateCiWorkflowAsync(
            WorkflowId,
            Update(new CiWorkflowUpdateRequestDataAttributes
            {
                Name = "Nightly",
                Description = "",
                IsEnabled = false,
                IsLockedForEditing = true,
                Clean = true,
                ContainerFilePath = "MyApp.xcworkspace"
            }),
            TestContext.Current.CancellationToken);

        AssertSentJson(handler, HttpMethod.Patch, $"/v1/ciWorkflows/{WorkflowId}", """
            {"data":{"type":"ciWorkflows","id":"3fa0575f-4de0-44cb-bf0f-9aa2651c2f1f","attributes":{"name":"Nightly","description":"","isEnabled":false,
            "isLockedForEditing":true,"clean":true,"containerFilePath":"MyApp.xcworkspace"}}}
            """);
        Assert.Equal(WorkflowId, response.Data.Id);
    }

    [Fact]
    public async Task MovesAWorkflowToAnotherXcodeVersion()
    {
        var (client, handler) = GetClientWithJson("models.ciWorkflowResponse.json");

        await client.UpdateCiWorkflowAsync(
            WorkflowId,
            new CiWorkflowUpdateRequest
            {
                Data = new CiWorkflowUpdateRequestData
                {
                    Id = WorkflowId,
                    Relationships = new CiWorkflowUpdateRequestDataRelationships
                    {
                        XcodeVersion = RelationshipDeclaration.To("ciXcodeVersions", "Xcode12E507:stable"),
                        MacOsVersion = RelationshipDeclaration.To("ciMacOsVersions", "20G95")
                    }
                }
            },
            TestContext.Current.CancellationToken);

        AssertSentJson(handler, HttpMethod.Patch, $"/v1/ciWorkflows/{WorkflowId}", """
            {"data":{"type":"ciWorkflows","id":"3fa0575f-4de0-44cb-bf0f-9aa2651c2f1f","relationships":{
            "xcodeVersion":{"data":{"type":"ciXcodeVersions","id":"Xcode12E507:stable"}},
            "macOsVersion":{"data":{"type":"ciMacOsVersions","id":"20G95"}}}}}
            """);
    }

    [Fact]
    public async Task RemovesTheStartConditionsThatAreSetToNull()
    {
        var (client, handler) = GetClientWithJson("models.ciWorkflowResponse.json");

        await client.UpdateCiWorkflowAsync(
            WorkflowId,
            Update(new CiWorkflowUpdateRequestDataAttributes
            {
                BranchStartCondition = null,
                TagStartCondition = null,
                PullRequestStartCondition = null,
                ScheduledStartCondition = null,
                ManualTagStartCondition = new CiManualTagStartCondition { Source = new CiTagPatterns { IsAllMatch = true } }
            }),
            TestContext.Current.CancellationToken);

        AssertSentJson(handler, HttpMethod.Patch, $"/v1/ciWorkflows/{WorkflowId}", """
            {"data":{"type":"ciWorkflows","id":"3fa0575f-4de0-44cb-bf0f-9aa2651c2f1f","attributes":{"branchStartCondition":null,"tagStartCondition":null,
            "pullRequestStartCondition":null,"scheduledStartCondition":null,"manualTagStartCondition":{"source":{"isAllMatch":true}}}}}
            """);
    }

    [Fact]
    public async Task SendsBackEveryPartOfAWorkflowThatItReadAlsoTheMembersItDoesNotKnow()
    {
        var (client, handler) = GetClientWithJson("models.ciWorkflowWithEverything.json");
        handler.EnqueueJson(ReadResourceAsString("models.ciWorkflowResponse.json"));

        var workflow = (await client.GetCiWorkflowAsync(WorkflowId, cancellationToken: TestContext.Current.CancellationToken)).Data.Attributes!;

        Assert.Equal(CiScheduledStartConditionFrequency.Weekly, workflow.ScheduledStartCondition!.Schedule!.Frequency);
        Assert.Equal([CiScheduledStartConditionDay.Monday, CiScheduledStartConditionDay.Friday], workflow.ScheduledStartCondition.Schedule.Days!);
        Assert.Equal((0, 30, "Europe/Berlin"), (workflow.ScheduledStartCondition.Schedule.Hour, workflow.ScheduledStartCondition.Schedule.Minute, workflow.ScheduledStartCondition.Schedule.TimeZone));

        await client.UpdateCiWorkflowAsync(
            WorkflowId,
            Update(new CiWorkflowUpdateRequestDataAttributes
            {
                BranchStartCondition = workflow.BranchStartCondition,
                TagStartCondition = workflow.TagStartCondition,
                PullRequestStartCondition = workflow.PullRequestStartCondition,
                ScheduledStartCondition = workflow.ScheduledStartCondition,
                ManualBranchStartCondition = workflow.ManualBranchStartCondition,
                ManualTagStartCondition = workflow.ManualTagStartCondition,
                ManualPullRequestStartCondition = workflow.ManualPullRequestStartCondition,
                Actions = workflow.Actions!
            }),
            TestContext.Current.CancellationToken);

        var read = JsonNode.Parse(ReadResourceAsString("models.ciWorkflowWithEverything.json"))!["data"]!["attributes"]!;
        var sent = JsonNode.Parse(handler.CapturedRequestBody!)!["data"]!["attributes"]!;
        AssertJsonEquivalent(read.ToJsonString(), sent.ToJsonString());
    }

    [Fact]
    public async Task ReadsAnUnknownValueAndRefusesToSendItBack()
    {
        var (client, handler) = GetClientWithBody(
            ReadResourceAsString("models.ciWorkflowWithEverything.json").Replace("ANY_MAC", "ANY_TOASTER").Replace("FRIDAY", "SOMEDAY"));

        var workflow = (await client.GetCiWorkflowAsync(WorkflowId, cancellationToken: TestContext.Current.CancellationToken)).Data.Attributes!;

        Assert.Equal([CiActionDestination.AnyIosSimulator, CiActionDestination._Unmapped], workflow.Actions!.Select(action => action.Destination!.Value));
        Assert.Equal("Archive macOS", workflow.Actions![1].Name);
        Assert.Equal(CiScheduledStartConditionDay._Unmapped, workflow.ScheduledStartCondition!.Schedule!.Days![1]);

        await Assert.ThrowsAsync<JsonException>(() => client.UpdateCiWorkflowAsync(
            WorkflowId,
            Update(new CiWorkflowUpdateRequestDataAttributes { Actions = workflow.Actions }),
            TestContext.Current.CancellationToken));
        await Assert.ThrowsAsync<JsonException>(() => client.UpdateCiWorkflowAsync(
            WorkflowId,
            Update(new CiWorkflowUpdateRequestDataAttributes { ScheduledStartCondition = workflow.ScheduledStartCondition }),
            TestContext.Current.CancellationToken));

        Assert.Single(handler.CapturedRequests);
    }

    [Fact]
    public void RefusesToClearTheActions()
    {
        var workflowReadWithoutItsActions = new CiWorkflowAttributes();

        Assert.Throws<ArgumentNullException>(() => new CiWorkflowUpdateRequestDataAttributes { Actions = workflowReadWithoutItsActions.Actions! });
    }

    [Fact]
    public Task DeletesAWorkflow() =>
        AssertDelete($"/v1/ciWorkflows/{WorkflowId}", (client, token) => client.DeleteCiWorkflowAsync(WorkflowId, token));

    [Fact]
    public async Task ReadsTheRepositoryOfAWorkflow()
    {
        var (client, handler) = GetClientWithJson("models.scmRepositoryResponse.json");

        var response = await client.GetRepositoryForCiWorkflowAsync(
            WorkflowId,
            new AppStoreConnectQuery().Include("defaultBranch"),
            TestContext.Current.CancellationToken);

        Assert.Equal(HttpMethod.Get, handler.CapturedRequest!.Method);
        Assert.Equal(BaseUrl + $"/v1/ciWorkflows/{WorkflowId}/repository?include=defaultBranch", handler.CapturedRequest.RequestUri!.ToString());
        Assert.Equal("a2b04ba9-85fa-478c-87a2-b6d19626b870", response.Data.Id);
        Assert.Equal("bar", response.Data.Attributes!.RepositoryName);
    }

    private static CiBranchPatterns Only(string branch) => new()
    {
        IsAllMatch = false,
        Patterns = [new CiBranchPatternsPatterns { Pattern = branch, IsPrefix = false }]
    };

    private static CiWorkflowUpdateRequest Update(CiWorkflowUpdateRequestDataAttributes attributes) => new()
    {
        Data = new CiWorkflowUpdateRequestData { Id = WorkflowId, Attributes = attributes }
    };

    private static CiWorkflowCreateRequest CreateRequest(Action<CiWorkflowCreateRequestDataAttributes> configure)
    {
        var attributes = new CiWorkflowCreateRequestDataAttributes
        {
            Name = "A new workflow",
            Description = "A new workflow that verifies my changes.",
            Actions =
            [
                new CiAction
                {
                    Name = "Archive iOS",
                    ActionType = CiActionType.Archive,
                    Scheme = "MyApp",
                    Platform = CiActionPlatform.Ios,
                    IsRequiredToPass = true
                }
            ],
            IsEnabled = true,
            Clean = false,
            ContainerFilePath = "MyXcodeProject.xcodeproj"
        };
        configure(attributes);

        return new CiWorkflowCreateRequest
        {
            Data = new CiWorkflowCreateRequestData
            {
                Attributes = attributes,
                Relationships = new CiWorkflowCreateRequestDataRelationships
                {
                    Product = RelationshipDeclaration.To("ciProducts", "8ca28eb1-2948-4848-813b-07c500665157"),
                    Repository = RelationshipDeclaration.To("scmRepositories", "195430ae-7262-4b24-abd2-cbb6891feab8"),
                    XcodeVersion = RelationshipDeclaration.To("ciXcodeVersions", "Xcode12E507:stable"),
                    MacOsVersion = RelationshipDeclaration.To("ciMacOsVersions", "20G95")
                }
            }
        };
    }
}
