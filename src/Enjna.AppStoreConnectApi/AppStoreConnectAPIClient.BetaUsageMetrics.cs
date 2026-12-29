using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Enjna.AppStoreConnectApi.Models;

namespace Enjna.AppStoreConnectApi;

public partial class AppStoreConnectAPIClient
{
    /// <summary>
    /// Counts how often testers used the beta builds of an app, how often those crashed, and how
    /// much feedback the testers sent.
    /// </summary>
    /// <remarks>
    /// Only testers who installed the app have metrics. App Store Connect Help says that these can
    /// take up to 24 hours to appear.
    /// </remarks>
    /// <param name="appId">The opaque resource ID of the app.</param>
    /// <param name="query">The query parameters. Apple requires <c>groupBy</c> set to <c>betaTesters</c>, for one series for each tester, or <c>filter[betaTesters]</c> with the ID of one tester. It also takes <c>period</c>, which is <c>P7D</c>, <c>P30D</c>, <c>P90D</c> or <c>P365D</c>, and a paging limit.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the measurements.</returns>
    /// <exception cref="ArgumentNullException">Thrown when the query is <c>null</c>.</exception>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-apps-_id_-metrics-betatesterusages"/>
    public async Task<ResourceListResponse<AppsBetaTesterUsagesV1MetricResponseData>> ListBetaTesterUsageMetricsForAppAsync(
        string appId,
        AppStoreConnectQuery query,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        return await MakeRequestAsync<ResourceListResponse<AppsBetaTesterUsagesV1MetricResponseData>>(
                path: $"/v1/apps/{appId}/metrics/betaTesterUsages",
                method: HttpMethod.Get,
                queryParameters: query.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Counts how often the testers of a beta group used its builds, how often those crashed, and
    /// how much feedback the testers sent.
    /// </summary>
    /// <remarks>
    /// Only testers who installed the app have metrics. App Store Connect Help says that these can
    /// take up to 24 hours to appear. For the same metrics of an app, Apple requires <c>groupBy</c>
    /// or <c>filter[betaTesters]</c>. It doesn't say so here, but its example has both, so set one
    /// of them.
    /// </remarks>
    /// <param name="betaGroupId">The opaque resource ID of the beta group.</param>
    /// <param name="query">Optional query parameters: <c>groupBy</c> set to <c>betaTesters</c>, <c>filter[betaTesters]</c> with the ID of one tester, <c>period</c>, which is <c>P7D</c>, <c>P30D</c>, <c>P90D</c> or <c>P365D</c>, and a paging limit.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the measurements.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-betagroups-_id_-metrics-betatesterusages"/>
    public async Task<ResourceListResponse<AppsBetaTesterUsagesV1MetricResponseData>> ListBetaTesterUsageMetricsForBetaGroupAsync(
        string betaGroupId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<AppsBetaTesterUsagesV1MetricResponseData>>(
                path: $"/v1/betaGroups/{betaGroupId}/metrics/betaTesterUsages",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Counts how many people saw the public link of a beta group in TestFlight, how many joined,
    /// and why the others didn't. App Store Connect Help says that this covers 30 days.
    /// </summary>
    /// <param name="betaGroupId">The opaque resource ID of the beta group.</param>
    /// <param name="query">Optional query parameters. Apple documents only <c>limit</c>, and has been seen refusing it, so leave it out.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the measurements.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-betagroups-_id_-metrics-publiclinkusages"/>
    public async Task<ResourceListResponse<BetaPublicLinkUsagesV1MetricResponseData>> ListPublicLinkUsageMetricsForBetaGroupAsync(
        string betaGroupId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<BetaPublicLinkUsagesV1MetricResponseData>>(
                path: $"/v1/betaGroups/{betaGroupId}/metrics/publicLinkUsages",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Counts how often a beta tester used the beta builds of an app, how often those crashed, and
    /// how much feedback the tester sent.
    /// </summary>
    /// <remarks>
    /// Only testers who installed the app have metrics. App Store Connect Help says that these can
    /// take up to 24 hours to appear.
    /// </remarks>
    /// <param name="betaTesterId">The opaque resource ID of the beta tester.</param>
    /// <param name="appId">The opaque resource ID of the app to measure. It goes out as <c>filter[apps]</c>, which the endpoint requires.</param>
    /// <param name="query">Optional query parameters: <c>period</c>, which is <c>P7D</c>, <c>P30D</c>, <c>P90D</c> or <c>P365D</c>, and a paging limit. Leave <c>filter[apps]</c> out, because <paramref name="appId"/> supplies it.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the measurements.</returns>
    /// <exception cref="ArgumentException">Thrown when the query already sets <c>filter[apps]</c> to something other than <paramref name="appId"/>.</exception>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-betatesters-_id_-metrics-betatesterusages"/>
    public async Task<ResourceListResponse<BetaTesterUsagesV1MetricResponseData>> ListUsageMetricsForBetaTesterAsync(
        string betaTesterId,
        string appId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        var queryParameters = query?.ToQueryParameters() ?? new Dictionary<string, string[]>(StringComparer.Ordinal);
        SetRequiredFilter(queryParameters, "filter[apps]", appId, nameof(query));

        return await MakeRequestAsync<ResourceListResponse<BetaTesterUsagesV1MetricResponseData>>(
                path: $"/v1/betaTesters/{betaTesterId}/metrics/betaTesterUsages",
                method: HttpMethod.Get,
                queryParameters: queryParameters,
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Counts the invitations, installations, sessions, crashes and feedback of a build in
    /// TestFlight.
    /// </summary>
    /// <param name="buildId">The opaque resource ID of the build.</param>
    /// <param name="query">Optional query parameters such as a paging limit.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the measurements.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-builds-_id_-metrics-betabuildusages"/>
    public async Task<ResourceListResponse<BetaBuildUsagesV1MetricResponseData>> ListBetaUsageMetricsForBuildAsync(
        string buildId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<BetaBuildUsagesV1MetricResponseData>>(
                path: $"/v1/builds/{buildId}/metrics/betaBuildUsages",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }
}
