using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Enjna.AppStoreConnectApi.Models;

namespace Enjna.AppStoreConnectApi;

public partial class AppStoreConnectAPIClient
{
    /// <summary>
    /// Reads the power and performance metrics of the most recent versions of an app.
    /// </summary>
    /// <param name="appId">The opaque resource ID of the app.</param>
    /// <param name="query">Optional query parameters such as <c>filter[metricType]</c>, <c>filter[platform]</c>, and <c>filter[deviceType]</c>, which takes a device type, <c>all_iphones</c>, or <c>all_ipads</c>.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The metrics, and what changed in them between versions.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-apps-_id_-perfpowermetrics"/>
    public async Task<XcodeMetrics> GetPerfPowerMetricsForAppAsync(
        string appId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<XcodeMetrics>(
                path: $"/v1/apps/{appId}/perfPowerMetrics",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                accept: "application/vnd.apple.xcode-metrics+json",
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads the performance overview of an app: its metrics, what changed in them, and the code
    /// behind the worst hangs, launches, and disk writes.
    /// </summary>
    /// <param name="appId">The opaque resource ID of the app.</param>
    /// <param name="query">Optional query parameters. Apple documents only <c>filter[deviceType]</c>.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The performance overview.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-apps-_id_-performanceoverviews"/>
    public async Task<XcodeOverview> GetPerformanceOverviewForAppAsync(
        string appId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<XcodeOverview>(
                path: $"/v1/apps/{appId}/performanceOverviews",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                accept: "application/vnd.apple.xcode-overview+json",
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads the power and performance metrics of a build.
    /// </summary>
    /// <param name="buildId">The opaque resource ID of the build.</param>
    /// <param name="query">Optional query parameters such as <c>filter[metricType]</c>, <c>filter[platform]</c>, and <c>filter[deviceType]</c>, which takes a device type, <c>all_iphones</c>, or <c>all_ipads</c>.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The metrics, and what changed in them between versions.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-builds-_id_-perfpowermetrics"/>
    public async Task<XcodeMetrics> GetPerfPowerMetricsForBuildAsync(
        string buildId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<XcodeMetrics>(
                path: $"/v1/builds/{buildId}/perfPowerMetrics",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                accept: "application/vnd.apple.xcode-metrics+json",
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the diagnostic signatures of a build, which are the patterns of function calls behind
    /// its hangs, disk writes, and slow launches. Read the logs of one with
    /// <see cref="GetLogsForDiagnosticSignatureAsync"/>.
    /// </summary>
    /// <param name="buildId">The opaque resource ID of the build.</param>
    /// <param name="query">Optional query parameters such as <c>filter[diagnosticType]</c>, fields, and a paging limit.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a list of Diagnostic Signatures resources.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-builds-_id_-diagnosticsignatures"/>
    public async Task<ResourceListResponse<DiagnosticSignature>> ListDiagnosticSignaturesForBuildAsync(
        string buildId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<DiagnosticSignature>>(
                path: $"/v1/builds/{buildId}/diagnosticSignatures",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the IDs of the diagnostic signatures of a build.
    /// </summary>
    /// <param name="buildId">The opaque resource ID of the build.</param>
    /// <param name="query">Optional query parameters such as a paging limit.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource IDs of the diagnostic signatures.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-builds-_id_-relationships-diagnosticsignatures"/>
    public async Task<ResourceListResponse<ResourceIdentifier>> ListDiagnosticSignatureIdsForBuildAsync(
        string buildId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<ResourceIdentifier>>(
                path: $"/v1/builds/{buildId}/relationships/diagnosticSignatures",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads the anonymized logs behind a diagnostic signature. The response has no next page, so
    /// the limit is the only way to get more than Apple returns by default.
    /// </summary>
    /// <param name="diagnosticSignatureId">The opaque resource ID of the diagnostic signature.</param>
    /// <param name="query">Optional query parameters such as a limit on the number of logs, up to 200.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The logs, and what Apple recognized in them.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-diagnosticsignatures-_id_-logs"/>
    public async Task<DiagnosticLogs> GetLogsForDiagnosticSignatureAsync(
        string diagnosticSignatureId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<DiagnosticLogs>(
                path: $"/v1/diagnosticSignatures/{diagnosticSignatureId}/logs",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                accept: "application/vnd.apple.diagnostic-logs+json",
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }
}
