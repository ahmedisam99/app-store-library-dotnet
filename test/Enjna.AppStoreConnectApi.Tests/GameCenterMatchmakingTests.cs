using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using Enjna.AppStoreConnectApi.Models;
using Enjna.AppStoreConnectApi.Models.Enums;
using Xunit;
using static Enjna.AppStoreConnectApi.Tests.TestUtilities;

namespace Enjna.AppStoreConnectApi.Tests;

/// <summary>
/// The request and response bodies in the fixtures are Apple's own examples, without the empty objects
/// that Apple sends and its reference doesn't list.
/// </summary>
public class GameCenterMatchmakingTests
{
    [Fact]
    public async Task CreatesARuleSet()
    {
        var (client, handler) = GetClientWithJson("models.gameCenterMatchmakingRuleSetResponse.json", HttpStatusCode.Created);

        var response = await client.CreateGameCenterMatchmakingRuleSetAsync(
            new GameCenterMatchmakingRuleSetCreateRequest
            {
                Data = new GameCenterMatchmakingRuleSetCreateRequestData
                {
                    Attributes = new GameCenterMatchmakingRuleSetCreateRequestDataAttributes
                    {
                        ReferenceName = "com.example.mygame.GameSettingsRuleSet",
                        RuleLanguageVersion = 1,
                        MinPlayers = 2,
                        MaxPlayers = 4
                    }
                }
            },
            TestContext.Current.CancellationToken);

        AssertSent(handler, HttpMethod.Post, "/v1/gameCenterMatchmakingRuleSets", "models.gameCenterMatchmakingRuleSetCreateRequest.json");

        var ruleSet = response.Data.Attributes!;
        Assert.Equal("com.example.mygame.GameSettingsRuleSet", ruleSet.ReferenceName);
        Assert.Equal(1, ruleSet.RuleLanguageVersion);
        Assert.Equal(2, ruleSet.MinPlayers);
        Assert.Equal(4, ruleSet.MaxPlayers);
    }

    [Fact]
    public async Task CreatesARule()
    {
        var (client, handler) = GetClientWithJson("models.gameCenterMatchmakingRuleResponse.json", HttpStatusCode.Created);

        var response = await client.CreateGameCenterMatchmakingRuleAsync(
            new GameCenterMatchmakingRuleCreateRequest
            {
                Data = new GameCenterMatchmakingRuleCreateRequestData
                {
                    Attributes = new GameCenterMatchmakingRuleCreateRequestDataAttributes
                    {
                        Type = GameCenterMatchmakingRuleType.Compatible,
                        Description = "Check whether the players use the same game settings.",
                        ReferenceName = "SameTheme",
                        Expression = "requests[0].properties.theme == requests[1].properties.theme"
                    },
                    Relationships = new GameCenterMatchmakingRuleCreateRequestDataRelationships
                    {
                        RuleSet = RelationshipDeclaration.To("gameCenterMatchmakingRuleSets", "7353266e-8c6f-4cbe-8f0f-5108332a1146")
                    }
                }
            },
            TestContext.Current.CancellationToken);

        AssertSent(handler, HttpMethod.Post, "/v1/gameCenterMatchmakingRules", "models.gameCenterMatchmakingRuleCreateRequest.json");

        var rule = response.Data.Attributes!;
        Assert.Equal("SameTheme", rule.ReferenceName);
        Assert.Equal("Check whether the players use the same game settings.", rule.Description);
        Assert.Equal(GameCenterMatchmakingRuleType.Compatible, rule.Type);
        Assert.Equal("requests[0].properties.theme == requests[1].properties.theme", rule.Expression);
        Assert.Null(rule.Weight);
    }

    [Fact]
    public async Task CreatesATeam()
    {
        var (client, handler) = GetClientWithJson("models.gameCenterMatchmakingTeamResponse.json", HttpStatusCode.Created);

        var response = await client.CreateGameCenterMatchmakingTeamAsync(
            new GameCenterMatchmakingTeamCreateRequest
            {
                Data = new GameCenterMatchmakingTeamCreateRequestData
                {
                    Attributes = new GameCenterMatchmakingTeamCreateRequestDataAttributes
                    {
                        MinPlayers = 2,
                        MaxPlayers = 4,
                        ReferenceName = "blue"
                    },
                    Relationships = new GameCenterMatchmakingTeamCreateRequestDataRelationships
                    {
                        RuleSet = RelationshipDeclaration.To("gameCenterMatchmakingRuleSets", "50d7eed2-8016-441a-a919-db3d863f433c")
                    }
                }
            },
            TestContext.Current.CancellationToken);

        AssertSent(handler, HttpMethod.Post, "/v1/gameCenterMatchmakingTeams", "models.gameCenterMatchmakingTeamCreateRequest.json");

        var team = response.Data.Attributes!;
        Assert.Equal("blue", team.ReferenceName);
        Assert.Equal(2, team.MinPlayers);
        Assert.Equal(4, team.MaxPlayers);
    }

    [Fact]
    public async Task CreatesAQueue()
    {
        var (client, handler) = GetClientWithJson("models.gameCenterMatchmakingQueueResponse.json", HttpStatusCode.Created);

        var response = await client.CreateGameCenterMatchmakingQueueAsync(
            new GameCenterMatchmakingQueueCreateRequest
            {
                Data = new GameCenterMatchmakingQueueCreateRequestData
                {
                    Attributes = new GameCenterMatchmakingQueueCreateRequestDataAttributes
                    {
                        ReferenceName = "com.example.mygame.GameSettingsQueue"
                    },
                    Relationships = new GameCenterMatchmakingQueueCreateRequestDataRelationships
                    {
                        RuleSet = RelationshipDeclaration.To("gameCenterMatchmakingRuleSets", "7353266e-8c6f-4cbe-8f0f-5108332a1146")
                    }
                }
            },
            TestContext.Current.CancellationToken);

        AssertSent(handler, HttpMethod.Post, "/v1/gameCenterMatchmakingQueues", "models.gameCenterMatchmakingQueueCreateRequest.json");
        Assert.Equal("com.example.mygame.GameSettingsQueue", response.Data.Attributes!.ReferenceName);
    }

    [Fact]
    public async Task UpdatesARuleSetARuleATeamAndAQueue()
    {
        var handler = new TestHttpMessageHandler()
            .EnqueueJson("""{"data":{"type":"gameCenterMatchmakingRuleSets","id":"1"}}""")
            .EnqueueJson("""{"data":{"type":"gameCenterMatchmakingRules","id":"1","attributes":{"weight":0.5}}}""")
            .EnqueueJson("""{"data":{"type":"gameCenterMatchmakingTeams","id":"1"}}""")
            .EnqueueJson(
                """
                {"data":{"type":"gameCenterMatchmakingQueues","id":"1",
                "attributes":{"classicMatchmakingBundleIds":["com.example.mygame"]}}}
                """);
        var client = CreateClient(handler);
        var token = TestContext.Current.CancellationToken;

        await client.UpdateGameCenterMatchmakingRuleSetAsync(
            "1",
            new GameCenterMatchmakingRuleSetUpdateRequest
            {
                Data = new GameCenterMatchmakingRuleSetUpdateRequestData
                {
                    Id = "1",
                    Attributes = new GameCenterMatchmakingRuleSetUpdateRequestDataAttributes { MaxPlayers = 8 }
                }
            },
            token);

        AssertSentJson(
            handler,
            HttpMethod.Patch,
            "/v1/gameCenterMatchmakingRuleSets/1",
            """{"data":{"type":"gameCenterMatchmakingRuleSets","id":"1","attributes":{"maxPlayers":8}}}""");

        var rule = await client.UpdateGameCenterMatchmakingRuleAsync(
            "1",
            new GameCenterMatchmakingRuleUpdateRequest
            {
                Data = new GameCenterMatchmakingRuleUpdateRequestData
                {
                    Id = "1",
                    Attributes = new GameCenterMatchmakingRuleUpdateRequestDataAttributes { Weight = 0.5 }
                }
            },
            token);

        AssertSentJson(
            handler,
            HttpMethod.Patch,
            "/v1/gameCenterMatchmakingRules/1",
            """{"data":{"type":"gameCenterMatchmakingRules","id":"1","attributes":{"weight":0.5}}}""");
        Assert.Equal(0.5, rule.Data.Attributes!.Weight);

        await client.UpdateGameCenterMatchmakingTeamAsync(
            "1",
            new GameCenterMatchmakingTeamUpdateRequest
            {
                Data = new GameCenterMatchmakingTeamUpdateRequestData
                {
                    Id = "1",
                    Attributes = new GameCenterMatchmakingTeamUpdateRequestDataAttributes { MinPlayers = 1 }
                }
            },
            token);

        AssertSentJson(
            handler,
            HttpMethod.Patch,
            "/v1/gameCenterMatchmakingTeams/1",
            """{"data":{"type":"gameCenterMatchmakingTeams","id":"1","attributes":{"minPlayers":1}}}""");

        var queue = await client.UpdateGameCenterMatchmakingQueueAsync(
            "1",
            new GameCenterMatchmakingQueueUpdateRequest
            {
                Data = new GameCenterMatchmakingQueueUpdateRequestData
                {
                    Id = "1",
                    Attributes = new GameCenterMatchmakingQueueUpdateRequestDataAttributes
                    {
                        ClassicMatchmakingBundleIds = ["com.example.mygame"]
                    },
                    Relationships = new GameCenterMatchmakingQueueUpdateRequestDataRelationships
                    {
                        RuleSet = RelationshipDeclaration.To("gameCenterMatchmakingRuleSets", "rule-set-2"),
                        ExperimentRuleSet = new RelationshipDeclaration { Data = null }
                    }
                }
            },
            token);

        AssertSentJson(
            handler,
            HttpMethod.Patch,
            "/v1/gameCenterMatchmakingQueues/1",
            """
            {"data":{"type":"gameCenterMatchmakingQueues","id":"1",
            "attributes":{"classicMatchmakingBundleIds":["com.example.mygame"]},"relationships":{
            "ruleSet":{"data":{"type":"gameCenterMatchmakingRuleSets","id":"rule-set-2"}},
            "experimentRuleSet":{"data":null}}}}
            """);
        Assert.Equal(["com.example.mygame"], queue.Data.Attributes!.ClassicMatchmakingBundleIds!);
    }

    [Fact]
    public async Task TestsARuleSetWithSampleRequests()
    {
        var (client, handler) = GetClientWithJson("models.gameCenterMatchmakingRuleSetTestResponse.json", HttpStatusCode.Created);

        var response = await client.CreateGameCenterMatchmakingRuleSetTestAsync(
            new GameCenterMatchmakingRuleSetTestCreateRequest
            {
                Data = new GameCenterMatchmakingRuleSetTestCreateRequestData
                {
                    Relationships = new GameCenterMatchmakingRuleSetTestCreateRequestDataRelationships
                    {
                        MatchmakingRuleSet = RelationshipDeclaration.To("gameCenterMatchmakingRuleSets", "c11b33df-923b-4904-a43a-0bfb7e7b9abc"),
                        MatchmakingRequests = RelationshipDeclarationList.To("gameCenterMatchmakingTestRequests", "${r1}", "${r2}")
                    }
                },
                Included =
                [
                    SampleRequest("${r1}", "r1", "${r1_p1}"),
                    SampleRequest("${r2}", "r2", "${r2_p1}"),
                    SamplePlayer("${r1_p1}", "r1_p1", "1"),
                    SamplePlayer("${r2_p1}", "r2_p1", "21")
                ]
            },
            TestContext.Current.CancellationToken);

        AssertSent(
            handler,
            HttpMethod.Post,
            "/v1/gameCenterMatchmakingRuleSetTests",
            "models.gameCenterMatchmakingRuleSetTestCreateRequest.json");

        var match = Assert.Single(response.Data.Attributes!.MatchmakingResults!);
        Assert.Equal(["r1", "r2"], match.Select(request => request.RequestName));
        Assert.All(match, request => Assert.Null(request.TeamAssignments));
    }

    [Fact]
    public async Task ReadsTheTeamsOfATest()
    {
        var (client, _) = GetClientWithBody(
            """
            {"data":{"type":"gameCenterMatchmakingRuleSetTests","id":"1","attributes":{"matchmakingResults":[[
            {"requestName":"r1","teamAssignments":[{"playerId":"r1_p1","team":"blue"}]}]]}}}
            """);

        var response = await client.CreateGameCenterMatchmakingRuleSetTestAsync(
            new GameCenterMatchmakingRuleSetTestCreateRequest
            {
                Data = new GameCenterMatchmakingRuleSetTestCreateRequestData
                {
                    Relationships = new GameCenterMatchmakingRuleSetTestCreateRequestDataRelationships
                    {
                        MatchmakingRuleSet = RelationshipDeclaration.To("gameCenterMatchmakingRuleSets", "1"),
                        MatchmakingRequests = RelationshipDeclarationList.To("gameCenterMatchmakingTestRequests")
                    }
                }
            },
            TestContext.Current.CancellationToken);

        var assignment = Assert.Single(response.Data.Attributes!.MatchmakingResults![0][0].TeamAssignments!);
        Assert.Equal("r1_p1", assignment.PlayerId);
        Assert.Equal("blue", assignment.Team);
    }

    [Fact]
    public async Task SendsEveryAttributeOfASampleRequest()
    {
        var (client, handler) = GetClientWithBody("""{"data":{"type":"gameCenterMatchmakingRuleSetTests"}}""");

        await client.CreateGameCenterMatchmakingRuleSetTestAsync(
            new GameCenterMatchmakingRuleSetTestCreateRequest
            {
                Data = new GameCenterMatchmakingRuleSetTestCreateRequestData
                {
                    Relationships = new GameCenterMatchmakingRuleSetTestCreateRequestDataRelationships
                    {
                        MatchmakingRuleSet = RelationshipDeclaration.To("gameCenterMatchmakingRuleSets", "1"),
                        MatchmakingRequests = RelationshipDeclarationList.To("gameCenterMatchmakingTestRequests", "${r1}")
                    }
                },
                Included =
                [
                    new GameCenterMatchmakingTestRequestInlineCreate
                    {
                        Id = "${r1}",
                        Attributes = new GameCenterMatchmakingTestRequestInlineCreateAttributes
                        {
                            RequestName = "r1",
                            SecondsInQueue = 30,
                            Locale = GameCenterMatchmakingLocale.FrCa,
                            Location = new GameCenterMatchmakingLocation { Latitude = 45.5, Longitude = -73.6 },
                            MinPlayers = 2,
                            MaxPlayers = 4,
                            PlayerCount = 1,
                            BundleId = "com.example.mygame",
                            Platform = Platform.TvOs,
                            AppVersion = "1.0.0"
                        }
                    }
                ]
            },
            TestContext.Current.CancellationToken);

        AssertSentJson(
            handler,
            HttpMethod.Post,
            "/v1/gameCenterMatchmakingRuleSetTests",
            """
            {"data":{"type":"gameCenterMatchmakingRuleSetTests","relationships":{
            "matchmakingRuleSet":{"data":{"type":"gameCenterMatchmakingRuleSets","id":"1"}},
            "matchmakingRequests":{"data":[{"type":"gameCenterMatchmakingTestRequests","id":"${r1}"}]}}},
            "included":[{"type":"gameCenterMatchmakingTestRequests","id":"${r1}","attributes":{"requestName":"r1",
            "secondsInQueue":30,"locale":"FR-CA","location":{"latitude":45.5,"longitude":-73.6},"minPlayers":2,"maxPlayers":4,
            "playerCount":1,"bundleId":"com.example.mygame","platform":"TV_OS","appVersion":"1.0.0"}}]}
            """);
    }

    [Fact]
    public async Task ReadsEveryRouteWithItsQuery()
    {
        var query = new AppStoreConnectQuery().Limit(5);

        await AssertList("/v1/gameCenterMatchmakingRuleSets", (client, token) => client.ListGameCenterMatchmakingRuleSetsAsync(query, token));
        await AssertList("/v1/gameCenterMatchmakingRuleSets/1/matchmakingQueues", (client, token) => client.ListQueuesForGameCenterMatchmakingRuleSetAsync("1", query, token));
        await AssertList("/v1/gameCenterMatchmakingRuleSets/1/relationships/matchmakingQueues", (client, token) => client.ListQueueIdsForGameCenterMatchmakingRuleSetAsync("1", query, token));
        await AssertList("/v1/gameCenterMatchmakingRuleSets/1/rules", (client, token) => client.ListRulesForGameCenterMatchmakingRuleSetAsync("1", query, token));
        await AssertList("/v1/gameCenterMatchmakingRuleSets/1/relationships/rules", (client, token) => client.ListRuleIdsForGameCenterMatchmakingRuleSetAsync("1", query, token));
        await AssertList("/v1/gameCenterMatchmakingRuleSets/1/teams", (client, token) => client.ListTeamsForGameCenterMatchmakingRuleSetAsync("1", query, token));
        await AssertList("/v1/gameCenterMatchmakingRuleSets/1/relationships/teams", (client, token) => client.ListTeamIdsForGameCenterMatchmakingRuleSetAsync("1", query, token));
        await AssertList("/v1/gameCenterMatchmakingQueues", (client, token) => client.ListGameCenterMatchmakingQueuesAsync(query, token));

        await AssertRead("/v1/gameCenterMatchmakingRuleSets/1?fields[gameCenterMatchmakingRuleSets]=referenceName", (client, token) => client.GetGameCenterMatchmakingRuleSetAsync("1", new AppStoreConnectQuery().Fields("gameCenterMatchmakingRuleSets", "referenceName"), token));
        await AssertRead("/v1/gameCenterMatchmakingQueues/1?fields[gameCenterMatchmakingQueues]=referenceName", (client, token) => client.GetGameCenterMatchmakingQueueAsync("1", new AppStoreConnectQuery().Fields("gameCenterMatchmakingQueues", "referenceName"), token));
    }

    [Fact]
    public async Task DeletesWithoutABody()
    {
        await AssertDelete("/v1/gameCenterMatchmakingRuleSets/1", (client, token) => client.DeleteGameCenterMatchmakingRuleSetAsync("1", token));
        await AssertDelete("/v1/gameCenterMatchmakingRules/1", (client, token) => client.DeleteGameCenterMatchmakingRuleAsync("1", token));
        await AssertDelete("/v1/gameCenterMatchmakingTeams/1", (client, token) => client.DeleteGameCenterMatchmakingTeamAsync("1", token));
        await AssertDelete("/v1/gameCenterMatchmakingQueues/1", (client, token) => client.DeleteGameCenterMatchmakingQueueAsync("1", token));
    }

    [Fact]
    public async Task ReadsAnUnknownRuleType()
    {
        var (client, _) = GetClientWithBody(
            """{"data":{"type":"gameCenterMatchmakingRules","id":"1","attributes":{"type":"SOMETHING_NEW"}}}""");

        var response = await client.UpdateGameCenterMatchmakingRuleAsync(
            "1",
            new GameCenterMatchmakingRuleUpdateRequest { Data = new GameCenterMatchmakingRuleUpdateRequestData { Id = "1" } },
            TestContext.Current.CancellationToken);

        Assert.Equal(GameCenterMatchmakingRuleType._Unmapped, response.Data.Attributes!.Type);
    }

    private static GameCenterMatchmakingTestRequestInlineCreate SampleRequest(string id, string name, string playerId)
    {
        return new GameCenterMatchmakingTestRequestInlineCreate
        {
            Id = id,
            Attributes = new GameCenterMatchmakingTestRequestInlineCreateAttributes
            {
                RequestName = name,
                AppVersion = "1.0.0",
                BundleId = "com.example.mygame",
                Platform = Platform.Ios,
                SecondsInQueue = 0
            },
            Relationships = new GameCenterMatchmakingTestRequestInlineCreateRelationships
            {
                MatchmakingPlayerProperties = RelationshipDeclarationList.To("gameCenterMatchmakingTestPlayerProperties", playerId)
            }
        };
    }

    private static GameCenterMatchmakingTestPlayerPropertyInlineCreate SamplePlayer(string id, string playerId, string skill)
    {
        return new GameCenterMatchmakingTestPlayerPropertyInlineCreate
        {
            Id = id,
            Attributes = new GameCenterMatchmakingTestPlayerPropertyInlineCreateAttributes
            {
                PlayerId = playerId,
                Properties = [new GameCenterMatchmakingProperty { Key = "skill", Value = skill }]
            }
        };
    }
}
