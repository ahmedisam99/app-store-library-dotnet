using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Enjna.AppStoreConnectApi.Models;

namespace Enjna.AppStoreConnectApi;

public partial class AppStoreConnectAPIClient
{
    /// <summary>
    /// Lists your Game Center matchmaking rule sets.
    /// </summary>
    /// <param name="query">Optional query parameters such as fields, includes, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a list of Game Center Matchmaking Rule Sets resources.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-gamecentermatchmakingrulesets"/>
    public async Task<ResourceListResponse<GameCenterMatchmakingRuleSet>> ListGameCenterMatchmakingRuleSetsAsync(
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<GameCenterMatchmakingRuleSet>>(
                path: "/v1/gameCenterMatchmakingRuleSets",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Creates a Game Center matchmaking rule set. Add rules with
    /// <see cref="CreateGameCenterMatchmakingRuleAsync"/> and teams with
    /// <see cref="CreateGameCenterMatchmakingTeamAsync"/>, then put it to use with
    /// <see cref="CreateGameCenterMatchmakingQueueAsync"/>.
    /// </summary>
    /// <param name="request">The rule set to create.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the Game Center Matchmaking Rule Sets resource you created.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/post-v1-gamecentermatchmakingrulesets"/>
    public async Task<ResourceResponse<GameCenterMatchmakingRuleSet>> CreateGameCenterMatchmakingRuleSetAsync(
        GameCenterMatchmakingRuleSetCreateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<GameCenterMatchmakingRuleSet>>(
                path: "/v1/gameCenterMatchmakingRuleSets",
                method: HttpMethod.Post,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads one Game Center matchmaking rule set.
    /// </summary>
    /// <param name="gameCenterMatchmakingRuleSetId">The opaque resource ID of the Game Center matchmaking rule set.</param>
    /// <param name="query">Optional query parameters such as fields, includes, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the Game Center Matchmaking Rule Sets resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-gamecentermatchmakingrulesets-_id_"/>
    public async Task<ResourceResponse<GameCenterMatchmakingRuleSet>> GetGameCenterMatchmakingRuleSetAsync(
        string gameCenterMatchmakingRuleSetId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<GameCenterMatchmakingRuleSet>>(
                path: $"/v1/gameCenterMatchmakingRuleSets/{gameCenterMatchmakingRuleSetId}",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Changes how many players the matches of a Game Center matchmaking rule set have.
    /// </summary>
    /// <param name="gameCenterMatchmakingRuleSetId">The opaque resource ID of the Game Center matchmaking rule set.</param>
    /// <param name="request">The attributes to change.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the updated Game Center Matchmaking Rule Sets resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/patch-v1-gamecentermatchmakingrulesets-_id_"/>
    public async Task<ResourceResponse<GameCenterMatchmakingRuleSet>> UpdateGameCenterMatchmakingRuleSetAsync(
        string gameCenterMatchmakingRuleSetId,
        GameCenterMatchmakingRuleSetUpdateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<GameCenterMatchmakingRuleSet>>(
                path: $"/v1/gameCenterMatchmakingRuleSets/{gameCenterMatchmakingRuleSetId}",
                method: HttpMethod.Patch,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Deletes a Game Center matchmaking rule set, along with its rules and teams.
    /// </summary>
    /// <param name="gameCenterMatchmakingRuleSetId">The opaque resource ID of the Game Center matchmaking rule set.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task that completes once the App Store Connect API accepts the deletion.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/delete-v1-gamecentermatchmakingrulesets-_id_"/>
    public async Task DeleteGameCenterMatchmakingRuleSetAsync(
        string gameCenterMatchmakingRuleSetId,
        CancellationToken cancellationToken = default)
    {
        await MakeRequestAsync<object>(
                path: $"/v1/gameCenterMatchmakingRuleSets/{gameCenterMatchmakingRuleSetId}",
                method: HttpMethod.Delete,
                queryParameters: null,
                body: null,
                parseResponse: false,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the queues that use a Game Center matchmaking rule set.
    /// </summary>
    /// <param name="gameCenterMatchmakingRuleSetId">The opaque resource ID of the Game Center matchmaking rule set.</param>
    /// <param name="query">Optional query parameters such as fields, includes, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a list of Game Center Matchmaking Queues resources.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-gamecentermatchmakingrulesets-_id_-matchmakingqueues"/>
    public async Task<ResourceListResponse<GameCenterMatchmakingQueue>> ListQueuesForGameCenterMatchmakingRuleSetAsync(
        string gameCenterMatchmakingRuleSetId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<GameCenterMatchmakingQueue>>(
                path: $"/v1/gameCenterMatchmakingRuleSets/{gameCenterMatchmakingRuleSetId}/matchmakingQueues",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the IDs of the queues that use a Game Center matchmaking rule set.
    /// </summary>
    /// <param name="gameCenterMatchmakingRuleSetId">The opaque resource ID of the Game Center matchmaking rule set.</param>
    /// <param name="query">Optional query parameters such as a paging limit.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource IDs of the queues.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-gamecentermatchmakingrulesets-_id_-relationships-matchmakingqueues"/>
    public async Task<ResourceListResponse<ResourceIdentifier>> ListQueueIdsForGameCenterMatchmakingRuleSetAsync(
        string gameCenterMatchmakingRuleSetId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<ResourceIdentifier>>(
                path: $"/v1/gameCenterMatchmakingRuleSets/{gameCenterMatchmakingRuleSetId}/relationships/matchmakingQueues",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the rules in a Game Center matchmaking rule set.
    /// </summary>
    /// <param name="gameCenterMatchmakingRuleSetId">The opaque resource ID of the Game Center matchmaking rule set.</param>
    /// <param name="query">Optional query parameters such as fields and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a list of Game Center Matchmaking Rules resources.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-gamecentermatchmakingrulesets-_id_-rules"/>
    public async Task<ResourceListResponse<GameCenterMatchmakingRule>> ListRulesForGameCenterMatchmakingRuleSetAsync(
        string gameCenterMatchmakingRuleSetId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<GameCenterMatchmakingRule>>(
                path: $"/v1/gameCenterMatchmakingRuleSets/{gameCenterMatchmakingRuleSetId}/rules",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the IDs of the rules in a Game Center matchmaking rule set.
    /// </summary>
    /// <param name="gameCenterMatchmakingRuleSetId">The opaque resource ID of the Game Center matchmaking rule set.</param>
    /// <param name="query">Optional query parameters such as a paging limit.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource IDs of the rules.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-gamecentermatchmakingrulesets-_id_-relationships-rules"/>
    public async Task<ResourceListResponse<ResourceIdentifier>> ListRuleIdsForGameCenterMatchmakingRuleSetAsync(
        string gameCenterMatchmakingRuleSetId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<ResourceIdentifier>>(
                path: $"/v1/gameCenterMatchmakingRuleSets/{gameCenterMatchmakingRuleSetId}/relationships/rules",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the teams in a Game Center matchmaking rule set.
    /// </summary>
    /// <param name="gameCenterMatchmakingRuleSetId">The opaque resource ID of the Game Center matchmaking rule set.</param>
    /// <param name="query">Optional query parameters such as fields and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a list of Game Center Matchmaking Teams resources.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-gamecentermatchmakingrulesets-_id_-teams"/>
    public async Task<ResourceListResponse<GameCenterMatchmakingTeam>> ListTeamsForGameCenterMatchmakingRuleSetAsync(
        string gameCenterMatchmakingRuleSetId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<GameCenterMatchmakingTeam>>(
                path: $"/v1/gameCenterMatchmakingRuleSets/{gameCenterMatchmakingRuleSetId}/teams",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the IDs of the teams in a Game Center matchmaking rule set.
    /// </summary>
    /// <param name="gameCenterMatchmakingRuleSetId">The opaque resource ID of the Game Center matchmaking rule set.</param>
    /// <param name="query">Optional query parameters such as a paging limit.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource IDs of the teams.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-gamecentermatchmakingrulesets-_id_-relationships-teams"/>
    public async Task<ResourceListResponse<ResourceIdentifier>> ListTeamIdsForGameCenterMatchmakingRuleSetAsync(
        string gameCenterMatchmakingRuleSetId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<ResourceIdentifier>>(
                path: $"/v1/gameCenterMatchmakingRuleSets/{gameCenterMatchmakingRuleSetId}/relationships/teams",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Tests a Game Center matchmaking rule set with sample match requests, and returns the matches
    /// it makes.
    /// </summary>
    /// <param name="request">The rule set to test, and the sample match requests with the players in them.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the Game Center Matchmaking Rule Set Tests resource, with the matches.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/post-v1-gamecentermatchmakingrulesettests"/>
    public async Task<ResourceResponse<GameCenterMatchmakingRuleSetTest>> CreateGameCenterMatchmakingRuleSetTestAsync(
        GameCenterMatchmakingRuleSetTestCreateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<GameCenterMatchmakingRuleSetTest>>(
                path: "/v1/gameCenterMatchmakingRuleSetTests",
                method: HttpMethod.Post,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Adds a rule to a Game Center matchmaking rule set.
    /// </summary>
    /// <param name="request">The rule to create, and the rule set it belongs to.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the Game Center Matchmaking Rules resource you created.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/post-v1-gamecentermatchmakingrules"/>
    public async Task<ResourceResponse<GameCenterMatchmakingRule>> CreateGameCenterMatchmakingRuleAsync(
        GameCenterMatchmakingRuleCreateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<GameCenterMatchmakingRule>>(
                path: "/v1/gameCenterMatchmakingRules",
                method: HttpMethod.Post,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Changes a Game Center matchmaking rule.
    /// </summary>
    /// <param name="gameCenterMatchmakingRuleId">The opaque resource ID of the Game Center matchmaking rule.</param>
    /// <param name="request">The attributes to change.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the updated Game Center Matchmaking Rules resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/patch-v1-gamecentermatchmakingrules-_id_"/>
    public async Task<ResourceResponse<GameCenterMatchmakingRule>> UpdateGameCenterMatchmakingRuleAsync(
        string gameCenterMatchmakingRuleId,
        GameCenterMatchmakingRuleUpdateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<GameCenterMatchmakingRule>>(
                path: $"/v1/gameCenterMatchmakingRules/{gameCenterMatchmakingRuleId}",
                method: HttpMethod.Patch,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Deletes a Game Center matchmaking rule.
    /// </summary>
    /// <param name="gameCenterMatchmakingRuleId">The opaque resource ID of the Game Center matchmaking rule.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task that completes once the App Store Connect API accepts the deletion.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/delete-v1-gamecentermatchmakingrules-_id_"/>
    public async Task DeleteGameCenterMatchmakingRuleAsync(
        string gameCenterMatchmakingRuleId,
        CancellationToken cancellationToken = default)
    {
        await MakeRequestAsync<object>(
                path: $"/v1/gameCenterMatchmakingRules/{gameCenterMatchmakingRuleId}",
                method: HttpMethod.Delete,
                queryParameters: null,
                body: null,
                parseResponse: false,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Adds a team to a Game Center matchmaking rule set.
    /// </summary>
    /// <param name="request">The team to create, and the rule set it belongs to.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the Game Center Matchmaking Teams resource you created.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/post-v1-gamecentermatchmakingteams"/>
    public async Task<ResourceResponse<GameCenterMatchmakingTeam>> CreateGameCenterMatchmakingTeamAsync(
        GameCenterMatchmakingTeamCreateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<GameCenterMatchmakingTeam>>(
                path: "/v1/gameCenterMatchmakingTeams",
                method: HttpMethod.Post,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Changes how many players a Game Center matchmaking team has.
    /// </summary>
    /// <param name="gameCenterMatchmakingTeamId">The opaque resource ID of the Game Center matchmaking team.</param>
    /// <param name="request">The attributes to change.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the updated Game Center Matchmaking Teams resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/patch-v1-gamecentermatchmakingteams-_id_"/>
    public async Task<ResourceResponse<GameCenterMatchmakingTeam>> UpdateGameCenterMatchmakingTeamAsync(
        string gameCenterMatchmakingTeamId,
        GameCenterMatchmakingTeamUpdateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<GameCenterMatchmakingTeam>>(
                path: $"/v1/gameCenterMatchmakingTeams/{gameCenterMatchmakingTeamId}",
                method: HttpMethod.Patch,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Deletes a Game Center matchmaking team.
    /// </summary>
    /// <param name="gameCenterMatchmakingTeamId">The opaque resource ID of the Game Center matchmaking team.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task that completes once the App Store Connect API accepts the deletion.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/delete-v1-gamecentermatchmakingteams-_id_"/>
    public async Task DeleteGameCenterMatchmakingTeamAsync(
        string gameCenterMatchmakingTeamId,
        CancellationToken cancellationToken = default)
    {
        await MakeRequestAsync<object>(
                path: $"/v1/gameCenterMatchmakingTeams/{gameCenterMatchmakingTeamId}",
                method: HttpMethod.Delete,
                queryParameters: null,
                body: null,
                parseResponse: false,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists your Game Center matchmaking queues.
    /// </summary>
    /// <param name="query">Optional query parameters such as fields, includes, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a list of Game Center Matchmaking Queues resources.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-gamecentermatchmakingqueues"/>
    public async Task<ResourceListResponse<GameCenterMatchmakingQueue>> ListGameCenterMatchmakingQueuesAsync(
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<GameCenterMatchmakingQueue>>(
                path: "/v1/gameCenterMatchmakingQueues",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Creates a Game Center matchmaking queue, which matches players with the rules of a rule set.
    /// Your game names the queue in its match requests.
    /// </summary>
    /// <param name="request">The queue to create, and the rule set it applies.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the Game Center Matchmaking Queues resource you created.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/post-v1-gamecentermatchmakingqueues"/>
    public async Task<ResourceResponse<GameCenterMatchmakingQueue>> CreateGameCenterMatchmakingQueueAsync(
        GameCenterMatchmakingQueueCreateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<GameCenterMatchmakingQueue>>(
                path: "/v1/gameCenterMatchmakingQueues",
                method: HttpMethod.Post,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads one Game Center matchmaking queue.
    /// </summary>
    /// <param name="gameCenterMatchmakingQueueId">The opaque resource ID of the Game Center matchmaking queue.</param>
    /// <param name="query">Optional query parameters such as fields and includes.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the Game Center Matchmaking Queues resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-gamecentermatchmakingqueues-_id_"/>
    public async Task<ResourceResponse<GameCenterMatchmakingQueue>> GetGameCenterMatchmakingQueueAsync(
        string gameCenterMatchmakingQueueId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<GameCenterMatchmakingQueue>>(
                path: $"/v1/gameCenterMatchmakingQueues/{gameCenterMatchmakingQueueId}",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Changes the rule sets of a Game Center matchmaking queue, or the games that join it without
    /// rules.
    /// </summary>
    /// <param name="gameCenterMatchmakingQueueId">The opaque resource ID of the Game Center matchmaking queue.</param>
    /// <param name="request">The attributes and relationships to change.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the updated Game Center Matchmaking Queues resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/patch-v1-gamecentermatchmakingqueues-_id_"/>
    public async Task<ResourceResponse<GameCenterMatchmakingQueue>> UpdateGameCenterMatchmakingQueueAsync(
        string gameCenterMatchmakingQueueId,
        GameCenterMatchmakingQueueUpdateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<GameCenterMatchmakingQueue>>(
                path: $"/v1/gameCenterMatchmakingQueues/{gameCenterMatchmakingQueueId}",
                method: HttpMethod.Patch,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Deletes a Game Center matchmaking queue.
    /// </summary>
    /// <param name="gameCenterMatchmakingQueueId">The opaque resource ID of the Game Center matchmaking queue.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task that completes once the App Store Connect API accepts the deletion.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/delete-v1-gamecentermatchmakingqueues-_id_"/>
    public async Task DeleteGameCenterMatchmakingQueueAsync(
        string gameCenterMatchmakingQueueId,
        CancellationToken cancellationToken = default)
    {
        await MakeRequestAsync<object>(
                path: $"/v1/gameCenterMatchmakingQueues/{gameCenterMatchmakingQueueId}",
                method: HttpMethod.Delete,
                queryParameters: null,
                body: null,
                parseResponse: false,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }
}
