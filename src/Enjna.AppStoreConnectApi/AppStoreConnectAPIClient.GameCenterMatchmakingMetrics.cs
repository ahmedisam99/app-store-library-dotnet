using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Enjna.AppStoreConnectApi.Models;
using Enjna.AppStoreConnectApi.Models.Enums;

namespace Enjna.AppStoreConnectApi;

public partial class AppStoreConnectAPIClient
{
    /// <summary>
    /// Measures the match requests of a game that don't use matchmaking rules: how many there were,
    /// and how long they took. Split them by <c>result</c> with the <c>groupBy</c> parameter.
    /// </summary>
    /// <param name="gameCenterDetailId">The opaque resource ID of the Game Center detail.</param>
    /// <param name="granularity">How much time each measurement covers. It goes out as <c>granularity</c>, which the endpoint requires.</param>
    /// <param name="query">Optional query parameters such as filters, grouping, sorting, and paging limits. Leave <c>granularity</c> out, because <paramref name="granularity"/> supplies it.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the measurements.</returns>
    /// <exception cref="ArgumentException">Thrown when the query already sets <c>granularity</c> to something other than <paramref name="granularity"/>.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when the granularity is a value this library doesn't recognize.</exception>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-gamecenterdetails-_id_-metrics-classicmatchmakingrequests"/>
    public async Task<ResourceListResponse<GameCenterMatchmakingAppRequestsV1MetricResponseData>> ListClassicMatchmakingRequestMetricsForGameCenterDetailAsync(
        string gameCenterDetailId,
        GameCenterMatchmakingMetricGranularity granularity,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        var queryParameters = query?.ToQueryParameters() ?? new Dictionary<string, string[]>(StringComparer.Ordinal);
        SetRequiredFilter(queryParameters, "granularity", ToQueryValue(granularity, nameof(granularity)), nameof(query));

        return await MakeRequestAsync<ResourceListResponse<GameCenterMatchmakingAppRequestsV1MetricResponseData>>(
                path: $"/v1/gameCenterDetails/{gameCenterDetailId}/metrics/classicMatchmakingRequests",
                method: HttpMethod.Get,
                queryParameters: queryParameters,
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Measures the match requests of a game that use matchmaking rules: how many there were, and
    /// how long they took. Split them by <c>result</c> with the <c>groupBy</c> parameter.
    /// </summary>
    /// <param name="gameCenterDetailId">The opaque resource ID of the Game Center detail.</param>
    /// <param name="granularity">How much time each measurement covers. It goes out as <c>granularity</c>, which the endpoint requires.</param>
    /// <param name="query">Optional query parameters such as filters, grouping, sorting, and paging limits. Leave <c>granularity</c> out, because <paramref name="granularity"/> supplies it.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the measurements.</returns>
    /// <exception cref="ArgumentException">Thrown when the query already sets <c>granularity</c> to something other than <paramref name="granularity"/>.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when the granularity is a value this library doesn't recognize.</exception>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-gamecenterdetails-_id_-metrics-rulebasedmatchmakingrequests"/>
    public async Task<ResourceListResponse<GameCenterMatchmakingAppRequestsV1MetricResponseData>> ListRuleBasedMatchmakingRequestMetricsForGameCenterDetailAsync(
        string gameCenterDetailId,
        GameCenterMatchmakingMetricGranularity granularity,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        var queryParameters = query?.ToQueryParameters() ?? new Dictionary<string, string[]>(StringComparer.Ordinal);
        SetRequiredFilter(queryParameters, "granularity", ToQueryValue(granularity, nameof(granularity)), nameof(query));

        return await MakeRequestAsync<ResourceListResponse<GameCenterMatchmakingAppRequestsV1MetricResponseData>>(
                path: $"/v1/gameCenterDetails/{gameCenterDetailId}/metrics/ruleBasedMatchmakingRequests",
                method: HttpMethod.Get,
                queryParameters: queryParameters,
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Measures the match requests of a queue: how many there were, and how long they took. Split
    /// them by <c>result</c> or <c>gameCenterDetail</c> with the <c>groupBy</c> parameter.
    /// </summary>
    /// <param name="gameCenterMatchmakingQueueId">The opaque resource ID of the Game Center matchmaking queue.</param>
    /// <param name="granularity">How much time each measurement covers. It goes out as <c>granularity</c>, which the endpoint requires.</param>
    /// <param name="query">Optional query parameters such as filters, grouping, sorting, and paging limits. Leave <c>granularity</c> out, because <paramref name="granularity"/> supplies it.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the measurements.</returns>
    /// <exception cref="ArgumentException">Thrown when the query already sets <c>granularity</c> to something other than <paramref name="granularity"/>.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when the granularity is a value this library doesn't recognize.</exception>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-gamecentermatchmakingqueues-_id_-metrics-matchmakingrequests"/>
    public async Task<ResourceListResponse<GameCenterMatchmakingQueueRequestsV1MetricResponseData>> ListRequestMetricsForGameCenterMatchmakingQueueAsync(
        string gameCenterMatchmakingQueueId,
        GameCenterMatchmakingMetricGranularity granularity,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        var queryParameters = query?.ToQueryParameters() ?? new Dictionary<string, string[]>(StringComparer.Ordinal);
        SetRequiredFilter(queryParameters, "granularity", ToQueryValue(granularity, nameof(granularity)), nameof(query));

        return await MakeRequestAsync<ResourceListResponse<GameCenterMatchmakingQueueRequestsV1MetricResponseData>>(
                path: $"/v1/gameCenterMatchmakingQueues/{gameCenterMatchmakingQueueId}/metrics/matchmakingRequests",
                method: HttpMethod.Get,
                queryParameters: queryParameters,
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Measures the match requests that a queue ran through its experimental rule set: how many
    /// there were, and how long they took. Split them by <c>result</c> or <c>gameCenterDetail</c>
    /// with the <c>groupBy</c> parameter.
    /// </summary>
    /// <param name="gameCenterMatchmakingQueueId">The opaque resource ID of the Game Center matchmaking queue.</param>
    /// <param name="granularity">How much time each measurement covers. It goes out as <c>granularity</c>, which the endpoint requires.</param>
    /// <param name="query">Optional query parameters such as filters, grouping, sorting, and paging limits. Leave <c>granularity</c> out, because <paramref name="granularity"/> supplies it.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the measurements.</returns>
    /// <exception cref="ArgumentException">Thrown when the query already sets <c>granularity</c> to something other than <paramref name="granularity"/>.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when the granularity is a value this library doesn't recognize.</exception>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-gamecentermatchmakingqueues-_id_-metrics-experimentmatchmakingrequests"/>
    public async Task<ResourceListResponse<GameCenterMatchmakingQueueRequestsV1MetricResponseData>> ListExperimentRequestMetricsForGameCenterMatchmakingQueueAsync(
        string gameCenterMatchmakingQueueId,
        GameCenterMatchmakingMetricGranularity granularity,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        var queryParameters = query?.ToQueryParameters() ?? new Dictionary<string, string[]>(StringComparer.Ordinal);
        SetRequiredFilter(queryParameters, "granularity", ToQueryValue(granularity, nameof(granularity)), nameof(query));

        return await MakeRequestAsync<ResourceListResponse<GameCenterMatchmakingQueueRequestsV1MetricResponseData>>(
                path: $"/v1/gameCenterMatchmakingQueues/{gameCenterMatchmakingQueueId}/metrics/experimentMatchmakingRequests",
                method: HttpMethod.Get,
                queryParameters: queryParameters,
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Measures how many match requests were in a queue.
    /// </summary>
    /// <param name="gameCenterMatchmakingQueueId">The opaque resource ID of the Game Center matchmaking queue.</param>
    /// <param name="granularity">How much time each measurement covers. It goes out as <c>granularity</c>, which the endpoint requires.</param>
    /// <param name="query">Optional query parameters such as sorting and paging limits. Leave <c>granularity</c> out, because <paramref name="granularity"/> supplies it.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the measurements.</returns>
    /// <exception cref="ArgumentException">Thrown when the query already sets <c>granularity</c> to something other than <paramref name="granularity"/>.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when the granularity is a value this library doesn't recognize.</exception>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-gamecentermatchmakingqueues-_id_-metrics-matchmakingqueuesizes"/>
    public async Task<ResourceListResponse<GameCenterMatchmakingQueueSizesV1MetricResponseData>> ListQueueSizeMetricsForGameCenterMatchmakingQueueAsync(
        string gameCenterMatchmakingQueueId,
        GameCenterMatchmakingMetricGranularity granularity,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        var queryParameters = query?.ToQueryParameters() ?? new Dictionary<string, string[]>(StringComparer.Ordinal);
        SetRequiredFilter(queryParameters, "granularity", ToQueryValue(granularity, nameof(granularity)), nameof(query));

        return await MakeRequestAsync<ResourceListResponse<GameCenterMatchmakingQueueSizesV1MetricResponseData>>(
                path: $"/v1/gameCenterMatchmakingQueues/{gameCenterMatchmakingQueueId}/metrics/matchmakingQueueSizes",
                method: HttpMethod.Get,
                queryParameters: queryParameters,
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Measures how many match requests were in a queue for its experimental rule set.
    /// </summary>
    /// <param name="gameCenterMatchmakingQueueId">The opaque resource ID of the Game Center matchmaking queue.</param>
    /// <param name="granularity">How much time each measurement covers. It goes out as <c>granularity</c>, which the endpoint requires.</param>
    /// <param name="query">Optional query parameters such as sorting and paging limits. Leave <c>granularity</c> out, because <paramref name="granularity"/> supplies it.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the measurements.</returns>
    /// <exception cref="ArgumentException">Thrown when the query already sets <c>granularity</c> to something other than <paramref name="granularity"/>.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when the granularity is a value this library doesn't recognize.</exception>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-gamecentermatchmakingqueues-_id_-metrics-experimentmatchmakingqueuesizes"/>
    public async Task<ResourceListResponse<GameCenterMatchmakingQueueSizesV1MetricResponseData>> ListExperimentQueueSizeMetricsForGameCenterMatchmakingQueueAsync(
        string gameCenterMatchmakingQueueId,
        GameCenterMatchmakingMetricGranularity granularity,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        var queryParameters = query?.ToQueryParameters() ?? new Dictionary<string, string[]>(StringComparer.Ordinal);
        SetRequiredFilter(queryParameters, "granularity", ToQueryValue(granularity, nameof(granularity)), nameof(query));

        return await MakeRequestAsync<ResourceListResponse<GameCenterMatchmakingQueueSizesV1MetricResponseData>>(
                path: $"/v1/gameCenterMatchmakingQueues/{gameCenterMatchmakingQueueId}/metrics/experimentMatchmakingQueueSizes",
                method: HttpMethod.Get,
                queryParameters: queryParameters,
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Measures the matches a queue made, and how many players they had.
    /// </summary>
    /// <param name="gameCenterMatchmakingQueueId">The opaque resource ID of the Game Center matchmaking queue.</param>
    /// <param name="granularity">How much time each measurement covers. It goes out as <c>granularity</c>, which the endpoint requires.</param>
    /// <param name="query">Optional query parameters such as sorting and paging limits. Leave <c>granularity</c> out, because <paramref name="granularity"/> supplies it.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the measurements.</returns>
    /// <exception cref="ArgumentException">Thrown when the query already sets <c>granularity</c> to something other than <paramref name="granularity"/>.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when the granularity is a value this library doesn't recognize.</exception>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-gamecentermatchmakingqueues-_id_-metrics-matchmakingsessions"/>
    public async Task<ResourceListResponse<GameCenterMatchmakingSessionsV1MetricResponseData>> ListSessionMetricsForGameCenterMatchmakingQueueAsync(
        string gameCenterMatchmakingQueueId,
        GameCenterMatchmakingMetricGranularity granularity,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        var queryParameters = query?.ToQueryParameters() ?? new Dictionary<string, string[]>(StringComparer.Ordinal);
        SetRequiredFilter(queryParameters, "granularity", ToQueryValue(granularity, nameof(granularity)), nameof(query));

        return await MakeRequestAsync<ResourceListResponse<GameCenterMatchmakingSessionsV1MetricResponseData>>(
                path: $"/v1/gameCenterMatchmakingQueues/{gameCenterMatchmakingQueueId}/metrics/matchmakingSessions",
                method: HttpMethod.Get,
                queryParameters: queryParameters,
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Counts the results of a rule that returns a Boolean. Split them by <c>result</c> or
    /// <c>gameCenterMatchmakingQueue</c> with the <c>groupBy</c> parameter.
    /// </summary>
    /// <param name="gameCenterMatchmakingRuleId">The opaque resource ID of the Game Center matchmaking rule.</param>
    /// <param name="granularity">How much time each measurement covers. It goes out as <c>granularity</c>, which the endpoint requires.</param>
    /// <param name="query">Optional query parameters such as filters, grouping, sorting, and paging limits. Leave <c>granularity</c> out, because <paramref name="granularity"/> supplies it.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the measurements.</returns>
    /// <exception cref="ArgumentException">Thrown when the query already sets <c>granularity</c> to something other than <paramref name="granularity"/>.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when the granularity is a value this library doesn't recognize.</exception>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-gamecentermatchmakingrules-_id_-metrics-matchmakingbooleanruleresults"/>
    public async Task<ResourceListResponse<GameCenterMatchmakingBooleanRuleResultsV1MetricResponseData>> ListBooleanResultMetricsForGameCenterMatchmakingRuleAsync(
        string gameCenterMatchmakingRuleId,
        GameCenterMatchmakingMetricGranularity granularity,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        var queryParameters = query?.ToQueryParameters() ?? new Dictionary<string, string[]>(StringComparer.Ordinal);
        SetRequiredFilter(queryParameters, "granularity", ToQueryValue(granularity, nameof(granularity)), nameof(query));

        return await MakeRequestAsync<ResourceListResponse<GameCenterMatchmakingBooleanRuleResultsV1MetricResponseData>>(
                path: $"/v1/gameCenterMatchmakingRules/{gameCenterMatchmakingRuleId}/metrics/matchmakingBooleanRuleResults",
                method: HttpMethod.Get,
                queryParameters: queryParameters,
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Measures the results of a rule that returns a number. Split them by
    /// <c>gameCenterMatchmakingQueue</c> with the <c>groupBy</c> parameter.
    /// </summary>
    /// <param name="gameCenterMatchmakingRuleId">The opaque resource ID of the Game Center matchmaking rule.</param>
    /// <param name="granularity">How much time each measurement covers. It goes out as <c>granularity</c>, which the endpoint requires.</param>
    /// <param name="query">Optional query parameters such as filters, grouping, sorting, and paging limits. Leave <c>granularity</c> out, because <paramref name="granularity"/> supplies it.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the measurements.</returns>
    /// <exception cref="ArgumentException">Thrown when the query already sets <c>granularity</c> to something other than <paramref name="granularity"/>.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when the granularity is a value this library doesn't recognize.</exception>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-gamecentermatchmakingrules-_id_-metrics-matchmakingnumberruleresults"/>
    public async Task<ResourceListResponse<GameCenterMatchmakingNumberRuleResultsV1MetricResponseData>> ListNumberResultMetricsForGameCenterMatchmakingRuleAsync(
        string gameCenterMatchmakingRuleId,
        GameCenterMatchmakingMetricGranularity granularity,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        var queryParameters = query?.ToQueryParameters() ?? new Dictionary<string, string[]>(StringComparer.Ordinal);
        SetRequiredFilter(queryParameters, "granularity", ToQueryValue(granularity, nameof(granularity)), nameof(query));

        return await MakeRequestAsync<ResourceListResponse<GameCenterMatchmakingNumberRuleResultsV1MetricResponseData>>(
                path: $"/v1/gameCenterMatchmakingRules/{gameCenterMatchmakingRuleId}/metrics/matchmakingNumberRuleResults",
                method: HttpMethod.Get,
                queryParameters: queryParameters,
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Counts the errors of a matchmaking rule. Split them by <c>gameCenterMatchmakingQueue</c>
    /// with the <c>groupBy</c> parameter.
    /// </summary>
    /// <param name="gameCenterMatchmakingRuleId">The opaque resource ID of the Game Center matchmaking rule.</param>
    /// <param name="granularity">How much time each measurement covers. It goes out as <c>granularity</c>, which the endpoint requires.</param>
    /// <param name="query">Optional query parameters such as filters, grouping, sorting, and paging limits. Leave <c>granularity</c> out, because <paramref name="granularity"/> supplies it.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the measurements.</returns>
    /// <exception cref="ArgumentException">Thrown when the query already sets <c>granularity</c> to something other than <paramref name="granularity"/>.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when the granularity is a value this library doesn't recognize.</exception>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-gamecentermatchmakingrules-_id_-metrics-matchmakingruleerrors"/>
    public async Task<ResourceListResponse<GameCenterMatchmakingRuleErrorsV1MetricResponseData>> ListErrorMetricsForGameCenterMatchmakingRuleAsync(
        string gameCenterMatchmakingRuleId,
        GameCenterMatchmakingMetricGranularity granularity,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        var queryParameters = query?.ToQueryParameters() ?? new Dictionary<string, string[]>(StringComparer.Ordinal);
        SetRequiredFilter(queryParameters, "granularity", ToQueryValue(granularity, nameof(granularity)), nameof(query));

        return await MakeRequestAsync<ResourceListResponse<GameCenterMatchmakingRuleErrorsV1MetricResponseData>>(
                path: $"/v1/gameCenterMatchmakingRules/{gameCenterMatchmakingRuleId}/metrics/matchmakingRuleErrors",
                method: HttpMethod.Get,
                queryParameters: queryParameters,
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }
}
