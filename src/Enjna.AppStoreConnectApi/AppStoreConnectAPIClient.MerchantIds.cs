using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Enjna.AppStoreConnectApi.Models;

namespace Enjna.AppStoreConnectApi;

public partial class AppStoreConnectAPIClient
{
    /// <summary>
    /// Lists the merchant IDs of your team, which it takes payments with through Apple Pay.
    /// </summary>
    /// <param name="query">Optional query parameters such as filters, fields, includes, sorting, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a list of Merchant IDs resources.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-merchantids"/>
    public async Task<ResourceListResponse<MerchantId>> ListMerchantIdsAsync(
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<MerchantId>>(
                path: "/v1/merchantIds",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Creates a merchant ID, which you need before you can create its Apple Pay certificates.
    /// </summary>
    /// <remarks>
    /// A merchant ID never expires, and several apps can use the same one. The API can't assign it
    /// to a bundle ID, so do that on Apple's website.
    /// </remarks>
    /// <param name="request">The merchant ID to create.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the Merchant IDs resource you created.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/post-v1-merchantids"/>
    public async Task<ResourceResponse<MerchantId>> CreateMerchantIdAsync(
        MerchantIdCreateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<MerchantId>>(
                path: "/v1/merchantIds",
                method: HttpMethod.Post,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads a single merchant ID.
    /// </summary>
    /// <param name="merchantIdId">The opaque resource ID of the merchant ID, and not its identifier, such as <c>merchant.com.example.trails</c>.</param>
    /// <param name="query">Optional query parameters such as fields, includes, and the limits on included resources.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a single Merchant IDs resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-merchantids-_id_"/>
    public async Task<ResourceResponse<MerchantId>> GetMerchantIdAsync(
        string merchantIdId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<MerchantId>>(
                path: $"/v1/merchantIds/{merchantIdId}",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Renames a merchant ID in your developer account. Its identifier can't change.
    /// </summary>
    /// <param name="merchantIdId">The opaque resource ID of the merchant ID, and not its identifier, such as <c>merchant.com.example.trails</c>.</param>
    /// <param name="request">The changes to apply.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the updated Merchant IDs resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/patch-v1-merchantids-_id_"/>
    public async Task<ResourceResponse<MerchantId>> UpdateMerchantIdAsync(
        string merchantIdId,
        MerchantIdUpdateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<MerchantId>>(
                path: $"/v1/merchantIds/{merchantIdId}",
                method: HttpMethod.Patch,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Deletes a merchant ID. Apple describes no way to undo this.
    /// </summary>
    /// <remarks>
    /// Apple doesn't say what happens to its certificates, or to Apple Pay in the apps and on the
    /// websites that use it, so expect their payments to fail. It also doesn't say whether you can
    /// create the same identifier again.
    /// </remarks>
    /// <param name="merchantIdId">The opaque resource ID of the merchant ID, and not its identifier, such as <c>merchant.com.example.trails</c>.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task that completes once the App Store Connect API accepts the deletion.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/delete-v1-merchantids-_id_"/>
    public async Task DeleteMerchantIdAsync(
        string merchantIdId,
        CancellationToken cancellationToken = default)
    {
        await MakeRequestAsync<object>(
                path: $"/v1/merchantIds/{merchantIdId}",
                method: HttpMethod.Delete,
                queryParameters: null,
                body: null,
                parseResponse: false,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the certificates of a merchant ID, with their content.
    /// </summary>
    /// <param name="merchantIdId">The opaque resource ID of the merchant ID, and not its identifier, such as <c>merchant.com.example.trails</c>.</param>
    /// <param name="query">Optional query parameters such as filters, fields, includes, sorting, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a list of Certificates resources.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-merchantids-_id_-certificates"/>
    public async Task<ResourceListResponse<Certificate>> ListCertificatesForMerchantIdAsync(
        string merchantIdId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<Certificate>>(
                path: $"/v1/merchantIds/{merchantIdId}/certificates",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the IDs of the certificates of a merchant ID.
    /// </summary>
    /// <param name="merchantIdId">The opaque resource ID of the merchant ID, and not its identifier, such as <c>merchant.com.example.trails</c>.</param>
    /// <param name="query">Optional query parameters such as a paging limit.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource IDs of the certificates.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-merchantids-_id_-relationships-certificates"/>
    public async Task<ResourceListResponse<ResourceIdentifier>> ListCertificateIdsForMerchantIdAsync(
        string merchantIdId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<ResourceIdentifier>>(
                path: $"/v1/merchantIds/{merchantIdId}/relationships/certificates",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }
}
