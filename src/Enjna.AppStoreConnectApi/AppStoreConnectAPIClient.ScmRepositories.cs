using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Enjna.AppStoreConnectApi.Models;

namespace Enjna.AppStoreConnectApi;

public partial class AppStoreConnectAPIClient
{
    /// <summary>
    /// Lists the Git repositories that Xcode Cloud can access. Include <c>defaultBranch</c> to read
    /// the default branch of each.
    /// </summary>
    /// <param name="query">Optional query parameters such as filters, fields, includes, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a list of Repositories resources.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-scmrepositories"/>
    public async Task<ResourceListResponse<ScmRepository>> ListScmRepositoriesAsync(
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<ScmRepository>>(
                path: "/v1/scmRepositories",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads one Git repository. Include <c>defaultBranch</c> to read its default branch.
    /// </summary>
    /// <param name="scmRepositoryId">The opaque resource ID of the repository.</param>
    /// <param name="query">Optional query parameters such as fields and includes.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the Repositories resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-scmrepositories-_id_"/>
    public async Task<ResourceResponse<ScmRepository>> GetScmRepositoryAsync(
        string scmRepositoryId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<ScmRepository>>(
                path: $"/v1/scmRepositories/{scmRepositoryId}",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the branches and tags of a repository, also deleted ones.
    /// </summary>
    /// <remarks>
    /// Apple has no filter here, so go through all the pages to find one. Compare its
    /// <see cref="ScmGitReferenceAttributes.CanonicalName"/>, since a branch and a tag can have the
    /// same name, and skip it if <see cref="ScmGitReferenceAttributes.IsDeleted"/> is <c>true</c>.
    /// </remarks>
    /// <param name="scmRepositoryId">The opaque resource ID of the repository.</param>
    /// <param name="query">Optional query parameters such as fields, includes, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a list of Git References resources.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-scmrepositories-_id_-gitreferences"/>
    public async Task<ResourceListResponse<ScmGitReference>> ListGitReferencesForScmRepositoryAsync(
        string scmRepositoryId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<ScmGitReference>>(
                path: $"/v1/scmRepositories/{scmRepositoryId}/gitReferences",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the IDs of the branches and tags of a repository.
    /// </summary>
    /// <param name="scmRepositoryId">The opaque resource ID of the repository.</param>
    /// <param name="query">Optional query parameters such as a paging limit.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource IDs of the Git references.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-scmrepositories-_id_-relationships-gitreferences"/>
    public async Task<ResourceListResponse<ResourceIdentifier>> ListGitReferenceIdsForScmRepositoryAsync(
        string scmRepositoryId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<ResourceIdentifier>>(
                path: $"/v1/scmRepositories/{scmRepositoryId}/relationships/gitReferences",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the pull requests of a repository.
    /// </summary>
    /// <remarks>
    /// Apple has no filter here, so go through all the pages to find the one with your
    /// <see cref="ScmPullRequestAttributes.Number"/>.
    /// </remarks>
    /// <param name="scmRepositoryId">The opaque resource ID of the repository.</param>
    /// <param name="query">Optional query parameters such as fields, includes, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a list of Pull Requests resources.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-scmrepositories-_id_-pullrequests"/>
    public async Task<ResourceListResponse<ScmPullRequest>> ListPullRequestsForScmRepositoryAsync(
        string scmRepositoryId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<ScmPullRequest>>(
                path: $"/v1/scmRepositories/{scmRepositoryId}/pullRequests",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the IDs of the pull requests of a repository.
    /// </summary>
    /// <param name="scmRepositoryId">The opaque resource ID of the repository.</param>
    /// <param name="query">Optional query parameters such as a paging limit.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource IDs of the pull requests.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-scmrepositories-_id_-relationships-pullrequests"/>
    public async Task<ResourceListResponse<ResourceIdentifier>> ListPullRequestIdsForScmRepositoryAsync(
        string scmRepositoryId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<ResourceIdentifier>>(
                path: $"/v1/scmRepositories/{scmRepositoryId}/relationships/pullRequests",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads one branch or tag.
    /// </summary>
    /// <param name="scmGitReferenceId">The opaque resource ID of the branch or tag. It isn't its name.</param>
    /// <param name="query">Optional query parameters such as fields and includes.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the Git References resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-scmgitreferences-_id_"/>
    public async Task<ResourceResponse<ScmGitReference>> GetScmGitReferenceAsync(
        string scmGitReferenceId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<ScmGitReference>>(
                path: $"/v1/scmGitReferences/{scmGitReferenceId}",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads one pull request.
    /// </summary>
    /// <param name="scmPullRequestId">The opaque resource ID of the pull request. It isn't its number.</param>
    /// <param name="query">Optional query parameters such as fields and includes.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the Pull Requests resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-scmpullrequests-_id_"/>
    public async Task<ResourceResponse<ScmPullRequest>> GetScmPullRequestAsync(
        string scmPullRequestId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<ScmPullRequest>>(
                path: $"/v1/scmPullRequests/{scmPullRequestId}",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }
}
