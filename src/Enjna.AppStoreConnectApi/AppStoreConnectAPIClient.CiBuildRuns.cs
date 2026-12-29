using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Enjna.AppStoreConnectApi.Models;

namespace Enjna.AppStoreConnectApi;

public partial class AppStoreConnectAPIClient
{
    /// <summary>
    /// Starts a build of a branch, a tag or a pull request, or runs an earlier build again. It uses
    /// the compute hours of your team, and the API can't cancel it.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Xcode Cloud does everything that the workflow has, also its post-actions. So a build can go
    /// to your testers. To cancel one, use Xcode or App Store Connect.
    /// </para>
    /// <para>
    /// Nothing tells Apple that a request is a repeat of an earlier one. If the connection breaks,
    /// look for the build with <see cref="ListBuildRunsForCiWorkflowAsync"/> before you start it
    /// again.
    /// </para>
    /// <para>
    /// Apple counts this as a manual start, and says that the workflow should have a manual start
    /// condition for what you build, such as
    /// <see cref="CiWorkflowAttributes.ManualBranchStartCondition"/>. For a branch that it doesn't
    /// cover, a 409 has been seen that says that the branch isn't associated with the workflow.
    /// Apple doesn't say what it answers for a workflow that you deactivated.
    /// </para>
    /// <para>
    /// <see cref="CiBuildRunCreateRequestDataRelationships"/> says what goes together, and
    /// <see cref="CiBuildRunCreateRequestDataAttributes.Clean"/> what a clean build costs.
    /// </para>
    /// </remarks>
    /// <param name="request">What to build.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the Build Runs resource you created.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/post-v1-cibuildruns"/>
    /// <seealso href="https://developer.apple.com/documentation/xcode/configuring-start-conditions"/>
    /// <seealso href="https://developer.apple.com/videos/play/wwdc2024/10200/"/>
    public async Task<ResourceResponse<CiBuildRun>> CreateCiBuildRunAsync(
        CiBuildRunCreateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<CiBuildRun>>(
                path: "/v1/ciBuildRuns",
                method: HttpMethod.Post,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads one build. Include <c>workflow</c>, <c>sourceBranchOrTag</c> or <c>pullRequest</c> to
    /// read what it is of.
    /// </summary>
    /// <remarks>
    /// Apple keeps the data and the artifacts of a build for 30 days after it is done.
    /// </remarks>
    /// <param name="ciBuildRunId">The opaque resource ID of the build. It isn't its number.</param>
    /// <param name="query">Optional query parameters such as fields, includes, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the Build Runs resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-cibuildruns-_id_"/>
    /// <seealso href="https://developer.apple.com/documentation/xcode/configuring-your-first-xcode-cloud-workflow"/>
    public async Task<ResourceResponse<CiBuildRun>> GetCiBuildRunAsync(
        string ciBuildRunId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<CiBuildRun>>(
                path: $"/v1/ciBuildRuns/{ciBuildRunId}",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the builds of a product, from all its workflows.
    /// </summary>
    /// <remarks>
    /// Sort by <c>-number</c> for the newest first. The oldest have been seen to come first without
    /// it.
    /// </remarks>
    /// <param name="ciProductId">The opaque resource ID of the product.</param>
    /// <param name="query">Optional query parameters such as filters, sorting, fields, includes, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a list of Build Runs resources.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-ciproducts-_id_-buildruns"/>
    public async Task<ResourceListResponse<CiBuildRun>> ListBuildRunsForCiProductAsync(
        string ciProductId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<CiBuildRun>>(
                path: $"/v1/ciProducts/{ciProductId}/buildRuns",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the IDs of the builds of a product.
    /// </summary>
    /// <param name="ciProductId">The opaque resource ID of the product.</param>
    /// <param name="query">Optional query parameters such as a paging limit.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource IDs of the builds.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-ciproducts-_id_-relationships-buildruns"/>
    public async Task<ResourceListResponse<ResourceIdentifier>> ListBuildRunIdsForCiProductAsync(
        string ciProductId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<ResourceIdentifier>>(
                path: $"/v1/ciProducts/{ciProductId}/relationships/buildRuns",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the builds of a workflow.
    /// </summary>
    /// <remarks>
    /// Sort by <c>-number</c> for the newest first. The oldest have been seen to come first without
    /// it.
    /// </remarks>
    /// <param name="ciWorkflowId">The opaque resource ID of the workflow.</param>
    /// <param name="query">Optional query parameters such as filters, sorting, fields, includes, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a list of Build Runs resources.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-ciworkflows-_id_-buildruns"/>
    public async Task<ResourceListResponse<CiBuildRun>> ListBuildRunsForCiWorkflowAsync(
        string ciWorkflowId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<CiBuildRun>>(
                path: $"/v1/ciWorkflows/{ciWorkflowId}/buildRuns",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the IDs of the builds of a workflow.
    /// </summary>
    /// <param name="ciWorkflowId">The opaque resource ID of the workflow.</param>
    /// <param name="query">Optional query parameters such as a paging limit.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource IDs of the builds.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-ciworkflows-_id_-relationships-buildruns"/>
    public async Task<ResourceListResponse<ResourceIdentifier>> ListBuildRunIdsForCiWorkflowAsync(
        string ciWorkflowId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<ResourceIdentifier>>(
                path: $"/v1/ciWorkflows/{ciWorkflowId}/relationships/buildRuns",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the actions of a build, such as its tests and its archive, with the result of each.
    /// </summary>
    /// <param name="ciBuildRunId">The opaque resource ID of the build. It isn't its number.</param>
    /// <param name="query">Optional query parameters such as fields, includes, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a list of Build Actions resources.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-cibuildruns-_id_-actions"/>
    public async Task<ResourceListResponse<CiBuildAction>> ListActionsForCiBuildRunAsync(
        string ciBuildRunId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<CiBuildAction>>(
                path: $"/v1/ciBuildRuns/{ciBuildRunId}/actions",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the IDs of the actions of a build.
    /// </summary>
    /// <param name="ciBuildRunId">The opaque resource ID of the build. It isn't its number.</param>
    /// <param name="query">Optional query parameters such as a paging limit.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource IDs of the actions.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-cibuildruns-_id_-relationships-actions"/>
    public async Task<ResourceListResponse<ResourceIdentifier>> ListActionIdsForCiBuildRunAsync(
        string ciBuildRunId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<ResourceIdentifier>>(
                path: $"/v1/ciBuildRuns/{ciBuildRunId}/relationships/actions",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists what a build of Xcode Cloud delivered to App Store Connect, for TestFlight and the App
    /// Store.
    /// </summary>
    /// <param name="ciBuildRunId">The opaque resource ID of the build. It isn't its number.</param>
    /// <param name="query">Optional query parameters such as filters, sorting, fields, includes, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a list of Builds resources.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-cibuildruns-_id_-builds"/>
    public async Task<ResourceListResponse<Build>> ListBuildsForCiBuildRunAsync(
        string ciBuildRunId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<Build>>(
                path: $"/v1/ciBuildRuns/{ciBuildRunId}/builds",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the IDs of what a build of Xcode Cloud delivered to App Store Connect.
    /// </summary>
    /// <param name="ciBuildRunId">The opaque resource ID of the build. It isn't its number.</param>
    /// <param name="query">Optional query parameters such as a paging limit.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource IDs of the builds.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-cibuildruns-_id_-relationships-builds"/>
    public async Task<ResourceListResponse<ResourceIdentifier>> ListBuildIdsForCiBuildRunAsync(
        string ciBuildRunId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<ResourceIdentifier>>(
                path: $"/v1/ciBuildRuns/{ciBuildRunId}/relationships/builds",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }
}
