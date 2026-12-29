using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Enjna.AppStoreConnectApi.Models;

namespace Enjna.AppStoreConnectApi;

public partial class AppStoreConnectAPIClient
{
    /// <summary>
    /// Reads one action of a build, with its result.
    /// </summary>
    /// <param name="ciBuildActionId">The opaque resource ID of the action.</param>
    /// <param name="query">Optional query parameters such as fields and includes.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the Build Actions resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-cibuildactions-_id_"/>
    public async Task<ResourceResponse<CiBuildAction>> GetCiBuildActionAsync(
        string ciBuildActionId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<CiBuildAction>>(
                path: $"/v1/ciBuildActions/{ciBuildActionId}",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads the build that an action is part of.
    /// </summary>
    /// <param name="ciBuildActionId">The opaque resource ID of the action.</param>
    /// <param name="query">Optional query parameters such as fields, includes, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the Build Runs resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-cibuildactions-_id_-buildrun"/>
    public async Task<ResourceResponse<CiBuildRun>> GetBuildRunForCiBuildActionAsync(
        string ciBuildActionId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<CiBuildRun>>(
                path: $"/v1/ciBuildActions/{ciBuildActionId}/buildRun",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads the ID of the build that an action is part of.
    /// </summary>
    /// <param name="ciBuildActionId">The opaque resource ID of the action.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource ID of the build.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-cibuildactions-_id_-relationships-buildrun"/>
    public async Task<ResourceResponse<ResourceIdentifier>> GetBuildRunIdForCiBuildActionAsync(
        string ciBuildActionId,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<ResourceIdentifier>>(
                path: $"/v1/ciBuildActions/{ciBuildActionId}/relationships/buildRun",
                method: HttpMethod.Get,
                queryParameters: null,
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the files that an action made, such as its logs and the app.
    /// </summary>
    /// <remarks>
    /// Xcode Cloud keeps them for up to 30 days after the build is done. Each has a download URL,
    /// and <see cref="CiArtifactAttributes.DownloadUrl"/> says how to use it.
    /// </remarks>
    /// <param name="ciBuildActionId">The opaque resource ID of the action.</param>
    /// <param name="query">Optional query parameters such as fields and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a list of Artifacts resources.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-cibuildactions-_id_-artifacts"/>
    /// <seealso href="https://developer.apple.com/documentation/xcode/configuring-your-first-xcode-cloud-workflow"/>
    public async Task<ResourceListResponse<CiArtifact>> ListArtifactsForCiBuildActionAsync(
        string ciBuildActionId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<CiArtifact>>(
                path: $"/v1/ciBuildActions/{ciBuildActionId}/artifacts",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the IDs of the files that an action made.
    /// </summary>
    /// <param name="ciBuildActionId">The opaque resource ID of the action.</param>
    /// <param name="query">Optional query parameters such as a paging limit.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource IDs of the artifacts.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-cibuildactions-_id_-relationships-artifacts"/>
    public async Task<ResourceListResponse<ResourceIdentifier>> ListArtifactIdsForCiBuildActionAsync(
        string ciBuildActionId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<ResourceIdentifier>>(
                path: $"/v1/ciBuildActions/{ciBuildActionId}/relationships/artifacts",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads one file that an action made, with a URL to download it from.
    /// </summary>
    /// <param name="ciArtifactId">The opaque resource ID of the artifact.</param>
    /// <param name="query">Optional query parameters such as fields.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the Artifacts resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-ciartifacts-_id_"/>
    public async Task<ResourceResponse<CiArtifact>> GetCiArtifactAsync(
        string ciArtifactId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<CiArtifact>>(
                path: $"/v1/ciArtifacts/{ciArtifactId}",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the errors, warnings and failed tests of an action.
    /// </summary>
    /// <param name="ciBuildActionId">The opaque resource ID of the action.</param>
    /// <param name="query">Optional query parameters such as fields and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a list of Issues resources.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-cibuildactions-_id_-issues"/>
    public async Task<ResourceListResponse<CiIssue>> ListIssuesForCiBuildActionAsync(
        string ciBuildActionId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<CiIssue>>(
                path: $"/v1/ciBuildActions/{ciBuildActionId}/issues",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the IDs of the issues of an action.
    /// </summary>
    /// <param name="ciBuildActionId">The opaque resource ID of the action.</param>
    /// <param name="query">Optional query parameters such as a paging limit.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource IDs of the issues.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-cibuildactions-_id_-relationships-issues"/>
    public async Task<ResourceListResponse<ResourceIdentifier>> ListIssueIdsForCiBuildActionAsync(
        string ciBuildActionId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<ResourceIdentifier>>(
                path: $"/v1/ciBuildActions/{ciBuildActionId}/relationships/issues",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads one error, warning or failed test of an action.
    /// </summary>
    /// <param name="ciIssueId">The opaque resource ID of the issue.</param>
    /// <param name="query">Optional query parameters such as fields.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the Issues resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-ciissues-_id_"/>
    public async Task<ResourceResponse<CiIssue>> GetCiIssueAsync(
        string ciIssueId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<CiIssue>>(
                path: $"/v1/ciIssues/{ciIssueId}",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists how each test of a test action ended, also the ones that passed.
    /// </summary>
    /// <param name="ciBuildActionId">The opaque resource ID of the action.</param>
    /// <param name="query">Optional query parameters such as fields and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a list of Test Results resources.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-cibuildactions-_id_-testresults"/>
    public async Task<ResourceListResponse<CiTestResult>> ListTestResultsForCiBuildActionAsync(
        string ciBuildActionId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<CiTestResult>>(
                path: $"/v1/ciBuildActions/{ciBuildActionId}/testResults",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the IDs of the test results of a test action.
    /// </summary>
    /// <param name="ciBuildActionId">The opaque resource ID of the action.</param>
    /// <param name="query">Optional query parameters such as a paging limit.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource IDs of the test results.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-cibuildactions-_id_-relationships-testresults"/>
    public async Task<ResourceListResponse<ResourceIdentifier>> ListTestResultIdsForCiBuildActionAsync(
        string ciBuildActionId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<ResourceIdentifier>>(
                path: $"/v1/ciBuildActions/{ciBuildActionId}/relationships/testResults",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads how one test ended.
    /// </summary>
    /// <param name="ciTestResultId">The opaque resource ID of the test result.</param>
    /// <param name="query">Optional query parameters such as fields.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the Test Results resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-citestresults-_id_"/>
    public async Task<ResourceResponse<CiTestResult>> GetCiTestResultAsync(
        string ciTestResultId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<CiTestResult>>(
                path: $"/v1/ciTestResults/{ciTestResultId}",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }
}
