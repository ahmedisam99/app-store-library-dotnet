using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Enjna.AppStoreConnectApi.Models;

namespace Enjna.AppStoreConnectApi;

public partial class AppStoreConnectAPIClient
{
    /// <summary>
    /// Reads the license agreement of your own that an app has.
    /// </summary>
    /// <param name="appId">The opaque resource ID of the app.</param>
    /// <param name="query">Optional query parameters such as fields.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the End User License Agreements resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-apps-_id_-enduserlicenseagreement"/>
    public async Task<ResourceResponse<EndUserLicenseAgreement>> GetEndUserLicenseAgreementForAppAsync(
        string appId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<EndUserLicenseAgreement>>(
                path: $"/v1/apps/{appId}/endUserLicenseAgreement",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads the ID of the license agreement of your own that an app has.
    /// </summary>
    /// <param name="appId">The opaque resource ID of the app.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource ID of the end user license agreement.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-apps-_id_-relationships-enduserlicenseagreement"/>
    public async Task<ResourceResponse<ResourceIdentifier>> GetEndUserLicenseAgreementIdForAppAsync(
        string appId,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<ResourceIdentifier>>(
                path: $"/v1/apps/{appId}/relationships/endUserLicenseAgreement",
                method: HttpMethod.Get,
                queryParameters: null,
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Gives an app a license agreement of your own in the territories you name.
    /// </summary>
    /// <remarks>
    /// Apple's standard agreement applies everywhere else. You can change the agreement at any
    /// time, without a new version of the app. If it asks for a higher minimum age than the app's
    /// rating, raise the rating with
    /// <see cref="AgeRatingDeclarationUpdateRequestDataAttributes.AgeRatingOverrideV2"/>.
    /// </remarks>
    /// <param name="request">The agreement to create, with its app and its territories.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the End User License Agreements resource you created.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/post-v1-enduserlicenseagreements"/>
    public async Task<ResourceResponse<EndUserLicenseAgreement>> CreateEndUserLicenseAgreementAsync(
        EndUserLicenseAgreementCreateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<EndUserLicenseAgreement>>(
                path: "/v1/endUserLicenseAgreements",
                method: HttpMethod.Post,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads one end user license agreement.
    /// </summary>
    /// <param name="endUserLicenseAgreementId">The opaque resource ID of the end user license agreement.</param>
    /// <param name="query">Optional query parameters such as fields, includes, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the End User License Agreements resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-enduserlicenseagreements-_id_"/>
    public async Task<ResourceResponse<EndUserLicenseAgreement>> GetEndUserLicenseAgreementAsync(
        string endUserLicenseAgreementId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<EndUserLicenseAgreement>>(
                path: $"/v1/endUserLicenseAgreements/{endUserLicenseAgreementId}",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Changes the text of an end user license agreement, or the territories it applies in. The
    /// territories you send replace the ones it has.
    /// </summary>
    /// <param name="endUserLicenseAgreementId">The opaque resource ID of the end user license agreement.</param>
    /// <param name="request">The attributes and relationships to change.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the updated End User License Agreements resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/patch-v1-enduserlicenseagreements-_id_"/>
    public async Task<ResourceResponse<EndUserLicenseAgreement>> UpdateEndUserLicenseAgreementAsync(
        string endUserLicenseAgreementId,
        EndUserLicenseAgreementUpdateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<EndUserLicenseAgreement>>(
                path: $"/v1/endUserLicenseAgreements/{endUserLicenseAgreementId}",
                method: HttpMethod.Patch,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Deletes the license agreement of your own that an app has. Apple's standard one applies
    /// again.
    /// </summary>
    /// <param name="endUserLicenseAgreementId">The opaque resource ID of the end user license agreement.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task that completes once the App Store Connect API accepts the deletion.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/delete-v1-enduserlicenseagreements-_id_"/>
    public async Task DeleteEndUserLicenseAgreementAsync(
        string endUserLicenseAgreementId,
        CancellationToken cancellationToken = default)
    {
        await MakeRequestAsync<object>(
                path: $"/v1/endUserLicenseAgreements/{endUserLicenseAgreementId}",
                method: HttpMethod.Delete,
                queryParameters: null,
                body: null,
                parseResponse: false,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the territories an end user license agreement applies in.
    /// </summary>
    /// <param name="endUserLicenseAgreementId">The opaque resource ID of the end user license agreement.</param>
    /// <param name="query">Optional query parameters such as fields and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a list of Territories resources.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-enduserlicenseagreements-_id_-territories"/>
    public async Task<ResourceListResponse<Territory>> ListTerritoriesForEndUserLicenseAgreementAsync(
        string endUserLicenseAgreementId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<Territory>>(
                path: $"/v1/endUserLicenseAgreements/{endUserLicenseAgreementId}/territories",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the IDs of the territories an end user license agreement applies in.
    /// </summary>
    /// <param name="endUserLicenseAgreementId">The opaque resource ID of the end user license agreement.</param>
    /// <param name="query">Optional query parameters such as a paging limit.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource IDs of the territories.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-enduserlicenseagreements-_id_-relationships-territories"/>
    public async Task<ResourceListResponse<ResourceIdentifier>> ListTerritoryIdsForEndUserLicenseAgreementAsync(
        string endUserLicenseAgreementId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<ResourceIdentifier>>(
                path: $"/v1/endUserLicenseAgreements/{endUserLicenseAgreementId}/relationships/territories",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }
}
