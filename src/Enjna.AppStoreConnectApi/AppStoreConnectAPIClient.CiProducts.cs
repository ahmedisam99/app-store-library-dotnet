using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Enjna.AppStoreConnectApi.Models;

namespace Enjna.AppStoreConnectApi;

public partial class AppStoreConnectAPIClient
{
    /// <summary>
    /// Lists the apps and frameworks that you build with Xcode Cloud.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Filter by <c>app</c> to find the product of an app. The list is empty if the app doesn't use
    /// Xcode Cloud.
    /// </para>
    /// <para>
    /// Apple's example sorts the list by <c>latestBuildCreatedDate</c>, which its reference doesn't
    /// have. The list has also been seen to have old products whose builds answer with a 404.
    /// </para>
    /// </remarks>
    /// <param name="query">Optional query parameters such as filters, fields, includes, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a list of Products resources.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-ciproducts"/>
    public async Task<ResourceListResponse<CiProduct>> ListCiProductsAsync(
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<CiProduct>>(
                path: "/v1/ciProducts",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads one product.
    /// </summary>
    /// <param name="ciProductId">The opaque resource ID of the product.</param>
    /// <param name="query">Optional query parameters such as fields, includes, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the Products resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-ciproducts-_id_"/>
    public async Task<ResourceResponse<CiProduct>> GetCiProductAsync(
        string ciProductId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<CiProduct>>(
                path: $"/v1/ciProducts/{ciProductId}",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads the Xcode Cloud product of an app.
    /// </summary>
    /// <remarks>
    /// Apple doesn't say what it answers for an app that doesn't use Xcode Cloud. It has been seen
    /// to answer with an <see cref="APIException"/> with status 404, which says that the app itself
    /// doesn't exist. Expect that, or <c>Data</c> to be <c>null</c>.
    /// <see cref="ListCiProductsAsync"/> with a filter for the app returns an empty list instead.
    /// </remarks>
    /// <param name="appId">The opaque resource ID of the app.</param>
    /// <param name="query">Optional query parameters such as fields, includes, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the Products resource, or no data when the app has none.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-apps-_id_-ciproduct"/>
    public async Task<ResourceResponse<CiProduct>> GetCiProductForAppAsync(
        string appId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<CiProduct>>(
                path: $"/v1/apps/{appId}/ciProduct",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads the ID of the Xcode Cloud product of an app.
    /// </summary>
    /// <remarks>
    /// For an app that doesn't use Xcode Cloud, expect the same as from
    /// <see cref="GetCiProductForAppAsync"/>.
    /// </remarks>
    /// <param name="appId">The opaque resource ID of the app.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource ID of the product, or no data when the app has none.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-apps-_id_-relationships-ciproduct"/>
    public async Task<ResourceResponse<ResourceIdentifier>> GetCiProductIdForAppAsync(
        string appId,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<ResourceIdentifier>>(
                path: $"/v1/apps/{appId}/relationships/ciProduct",
                method: HttpMethod.Get,
                queryParameters: null,
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Deletes a product from Xcode Cloud, with all its workflows, builds and artifacts. You can't
    /// undo this.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Your whole team loses them immediately, so download the artifacts you need first. The API
    /// can't create a product. To build it with Xcode Cloud again, set it up in Xcode.
    /// </para>
    /// <para>
    /// To stop the builds and keep the rest, deactivate each workflow instead, with
    /// <see cref="CiWorkflowUpdateRequestDataAttributes.IsEnabled"/>.
    /// </para>
    /// <para>
    /// Apple doesn't say what happens to a build that is running, or to the builds that TestFlight
    /// and App Store Connect got from Xcode Cloud. The connection to your Git provider stays.
    /// </para>
    /// </remarks>
    /// <param name="ciProductId">The opaque resource ID of the product.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task that completes once the App Store Connect API accepts the deletion.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/delete-v1-ciproducts-_id_"/>
    /// <seealso href="https://developer.apple.com/documentation/xcode/removing-your-project-from-xcode-cloud"/>
    public async Task DeleteCiProductAsync(
        string ciProductId,
        CancellationToken cancellationToken = default)
    {
        await MakeRequestAsync<object>(
                path: $"/v1/ciProducts/{ciProductId}",
                method: HttpMethod.Delete,
                queryParameters: null,
                body: null,
                parseResponse: false,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads the app of a product.
    /// </summary>
    /// <remarks>
    /// A framework needs no app. Apple doesn't say what it answers for a product without one, so
    /// expect either <c>Data</c> to be <c>null</c> or an <see cref="APIException"/> with status
    /// 404.
    /// </remarks>
    /// <param name="ciProductId">The opaque resource ID of the product.</param>
    /// <param name="query">Optional query parameters such as fields, includes, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the Apps resource, or no data when the product has none.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-ciproducts-_id_-app"/>
    public async Task<ResourceResponse<App>> GetAppForCiProductAsync(
        string ciProductId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<App>>(
                path: $"/v1/ciProducts/{ciProductId}/app",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads the ID of the app of a product.
    /// </summary>
    /// <remarks>
    /// For a product without an app, expect the same as from <see cref="GetAppForCiProductAsync"/>.
    /// </remarks>
    /// <param name="ciProductId">The opaque resource ID of the product.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource ID of the app, or no data when the product has none.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-ciproducts-_id_-relationships-app"/>
    public async Task<ResourceResponse<ResourceIdentifier>> GetAppIdForCiProductAsync(
        string ciProductId,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<ResourceIdentifier>>(
                path: $"/v1/ciProducts/{ciProductId}/relationships/app",
                method: HttpMethod.Get,
                queryParameters: null,
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the workflows of a product. Include <c>repository</c>, <c>xcodeVersion</c> and
    /// <c>macOsVersion</c> to read what each one builds.
    /// </summary>
    /// <param name="ciProductId">The opaque resource ID of the product.</param>
    /// <param name="query">Optional query parameters such as fields, includes, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a list of Workflows resources.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-ciproducts-_id_-workflows"/>
    public async Task<ResourceListResponse<CiWorkflow>> ListWorkflowsForCiProductAsync(
        string ciProductId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<CiWorkflow>>(
                path: $"/v1/ciProducts/{ciProductId}/workflows",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the IDs of the workflows of a product.
    /// </summary>
    /// <param name="ciProductId">The opaque resource ID of the product.</param>
    /// <param name="query">Optional query parameters such as a paging limit.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource IDs of the workflows.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-ciproducts-_id_-relationships-workflows"/>
    public async Task<ResourceListResponse<ResourceIdentifier>> ListWorkflowIdsForCiProductAsync(
        string ciProductId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<ResourceIdentifier>>(
                path: $"/v1/ciProducts/{ciProductId}/relationships/workflows",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the primary Git repositories of a product. A workflow builds one of them.
    /// </summary>
    /// <param name="ciProductId">The opaque resource ID of the product.</param>
    /// <param name="query">Optional query parameters such as filters, fields, includes, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a list of Repositories resources.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-ciproducts-_id_-primaryrepositories"/>
    public async Task<ResourceListResponse<ScmRepository>> ListPrimaryRepositoriesForCiProductAsync(
        string ciProductId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<ScmRepository>>(
                path: $"/v1/ciProducts/{ciProductId}/primaryRepositories",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the IDs of the primary Git repositories of a product.
    /// </summary>
    /// <param name="ciProductId">The opaque resource ID of the product.</param>
    /// <param name="query">Optional query parameters such as a paging limit.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource IDs of the repositories.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-ciproducts-_id_-relationships-primaryrepositories"/>
    public async Task<ResourceListResponse<ResourceIdentifier>> ListPrimaryRepositoryIdsForCiProductAsync(
        string ciProductId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<ResourceIdentifier>>(
                path: $"/v1/ciProducts/{ciProductId}/relationships/primaryRepositories",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the other Git repositories that you gave a product access to, such as those of its
    /// dependencies.
    /// </summary>
    /// <param name="ciProductId">The opaque resource ID of the product.</param>
    /// <param name="query">Optional query parameters such as filters, fields, includes, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a list of Repositories resources.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-ciproducts-_id_-additionalrepositories"/>
    public async Task<ResourceListResponse<ScmRepository>> ListAdditionalRepositoriesForCiProductAsync(
        string ciProductId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<ScmRepository>>(
                path: $"/v1/ciProducts/{ciProductId}/additionalRepositories",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the IDs of the other Git repositories that you gave a product access to.
    /// </summary>
    /// <param name="ciProductId">The opaque resource ID of the product.</param>
    /// <param name="query">Optional query parameters such as a paging limit.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource IDs of the repositories.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-ciproducts-_id_-relationships-additionalrepositories"/>
    public async Task<ResourceListResponse<ResourceIdentifier>> ListAdditionalRepositoryIdsForCiProductAsync(
        string ciProductId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<ResourceIdentifier>>(
                path: $"/v1/ciProducts/{ciProductId}/relationships/additionalRepositories",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }
}
