using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Enjna.AppStoreConnectApi.Models;

namespace Enjna.AppStoreConnectApi;

public partial class AppStoreConnectAPIClient
{
    /// <summary>
    /// Lists the pass type IDs of your team, which stand for the kinds of passes it makes for
    /// Wallet.
    /// </summary>
    /// <param name="query">Optional query parameters such as filters, fields, includes, sorting, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a list of Pass Type IDs resources.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-passtypeids"/>
    public async Task<ResourceListResponse<PassTypeId>> ListPassTypeIdsAsync(
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<PassTypeId>>(
                path: "/v1/passTypeIds",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Creates a pass type ID, which you need before you can create the certificate that signs its
    /// passes.
    /// </summary>
    /// <param name="request">The pass type ID to create.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the Pass Type IDs resource you created.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/post-v1-passtypeids"/>
    public async Task<ResourceResponse<PassTypeId>> CreatePassTypeIdAsync(
        PassTypeIdCreateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<PassTypeId>>(
                path: "/v1/passTypeIds",
                method: HttpMethod.Post,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads a single pass type ID.
    /// </summary>
    /// <param name="passTypeIdId">The opaque resource ID of the pass type ID, and not its identifier, such as <c>pass.com.example.trails</c>.</param>
    /// <param name="query">Optional query parameters such as fields, includes, and the limits on included resources.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a single Pass Type IDs resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-passtypeids-_id_"/>
    public async Task<ResourceResponse<PassTypeId>> GetPassTypeIdAsync(
        string passTypeIdId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<PassTypeId>>(
                path: $"/v1/passTypeIds/{passTypeIdId}",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Renames a pass type ID in your developer account. Its identifier can't change.
    /// </summary>
    /// <param name="passTypeIdId">The opaque resource ID of the pass type ID, and not its identifier, such as <c>pass.com.example.trails</c>.</param>
    /// <param name="request">The changes to apply.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the updated Pass Type IDs resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/patch-v1-passtypeids-_id_"/>
    public async Task<ResourceResponse<PassTypeId>> UpdatePassTypeIdAsync(
        string passTypeIdId,
        PassTypeIdUpdateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<PassTypeId>>(
                path: $"/v1/passTypeIds/{passTypeIdId}",
                method: HttpMethod.Patch,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Deletes a pass type ID. Apple describes no way to undo this.
    /// </summary>
    /// <remarks>
    /// Apple doesn't say what happens to its certificates, or to the passes that people already
    /// have, so expect that you can no longer update those. It also doesn't say whether you can
    /// create the same identifier again.
    /// </remarks>
    /// <param name="passTypeIdId">The opaque resource ID of the pass type ID, and not its identifier, such as <c>pass.com.example.trails</c>.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task that completes once the App Store Connect API accepts the deletion.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/delete-v1-passtypeids-_id_"/>
    public async Task DeletePassTypeIdAsync(
        string passTypeIdId,
        CancellationToken cancellationToken = default)
    {
        await MakeRequestAsync<object>(
                path: $"/v1/passTypeIds/{passTypeIdId}",
                method: HttpMethod.Delete,
                queryParameters: null,
                body: null,
                parseResponse: false,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the certificates of a pass type ID, with their content.
    /// </summary>
    /// <param name="passTypeIdId">The opaque resource ID of the pass type ID, and not its identifier, such as <c>pass.com.example.trails</c>.</param>
    /// <param name="query">Optional query parameters such as filters, fields, includes, sorting, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a list of Certificates resources.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-passtypeids-_id_-certificates"/>
    public async Task<ResourceListResponse<Certificate>> ListCertificatesForPassTypeIdAsync(
        string passTypeIdId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<Certificate>>(
                path: $"/v1/passTypeIds/{passTypeIdId}/certificates",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the IDs of the certificates of a pass type ID.
    /// </summary>
    /// <param name="passTypeIdId">The opaque resource ID of the pass type ID, and not its identifier, such as <c>pass.com.example.trails</c>.</param>
    /// <param name="query">Optional query parameters such as a paging limit.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource IDs of the certificates.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-passtypeids-_id_-relationships-certificates"/>
    public async Task<ResourceListResponse<ResourceIdentifier>> ListCertificateIdsForPassTypeIdAsync(
        string passTypeIdId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<ResourceIdentifier>>(
                path: $"/v1/passTypeIds/{passTypeIdId}/relationships/certificates",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }
}
