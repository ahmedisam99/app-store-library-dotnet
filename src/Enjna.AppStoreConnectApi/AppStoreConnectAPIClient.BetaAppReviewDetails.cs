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
    /// Finds and lists what App Review has to know to test the beta builds of one or more apps, one
    /// entry for each app.
    /// </summary>
    /// <param name="appIds">The opaque resource IDs of the apps. At least one app ID is required.</param>
    /// <param name="query">Optional query parameters such as filters, fields, includes, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a list of Beta App Review Details resources.</returns>
    /// <exception cref="ArgumentNullException">Thrown when the app IDs are <c>null</c>.</exception>
    /// <exception cref="ArgumentException">Thrown when the app IDs are empty, one of them is <c>null</c> or blank, or the query filters by other apps.</exception>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-betaappreviewdetails"/>
    public async Task<ResourceListResponse<BetaAppReviewDetail>> ListBetaAppReviewDetailsAsync(
        string[] appIds,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(appIds);

        if (appIds.Length == 0)
        {
            throw new ArgumentException("At least one app ID is required.", nameof(appIds));
        }

        foreach (var appId in appIds)
        {
            if (string.IsNullOrWhiteSpace(appId))
            {
                throw new ArgumentException("An app ID is null or blank.", nameof(appIds));
            }
        }

        var queryParameters = query?.ToQueryParameters() ?? new Dictionary<string, string[]>(StringComparer.Ordinal);
        SetRequiredFilter(queryParameters, "filter[app]", appIds, nameof(query));

        return await MakeRequestAsync<ResourceListResponse<BetaAppReviewDetail>>(
                path: "/v1/betaAppReviewDetails",
                method: HttpMethod.Get,
                queryParameters: queryParameters,
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads what App Review has to know to test the beta builds of an app: who to contact, and how
    /// to sign in.
    /// </summary>
    /// <param name="appId">The opaque resource ID of the app.</param>
    /// <param name="query">Optional query parameters such as fields.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a single Beta App Review Details resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-apps-_id_-betaappreviewdetail"/>
    public async Task<ResourceResponse<BetaAppReviewDetail>> GetBetaAppReviewDetailForAppAsync(
        string appId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<BetaAppReviewDetail>>(
                path: $"/v1/apps/{appId}/betaAppReviewDetail",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads the ID of the beta app review detail of an app.
    /// </summary>
    /// <param name="appId">The opaque resource ID of the app.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource ID of the beta app review detail.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-apps-_id_-relationships-betaappreviewdetail"/>
    public async Task<ResourceResponse<ResourceIdentifier>> GetBetaAppReviewDetailIdForAppAsync(
        string appId,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<ResourceIdentifier>>(
                path: $"/v1/apps/{appId}/relationships/betaAppReviewDetail",
                method: HttpMethod.Get,
                queryParameters: null,
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads a single beta app review detail.
    /// </summary>
    /// <param name="betaAppReviewDetailId">The opaque resource ID of the review detail.</param>
    /// <param name="query">Optional query parameters such as fields and includes.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a single Beta App Review Details resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-betaappreviewdetails-_id_"/>
    public async Task<ResourceResponse<BetaAppReviewDetail>> GetBetaAppReviewDetailAsync(
        string betaAppReviewDetailId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<BetaAppReviewDetail>>(
                path: $"/v1/betaAppReviewDetails/{betaAppReviewDetailId}",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Changes who App Review can contact about the beta builds of an app, and how it signs in.
    /// </summary>
    /// <remarks>
    /// This is separate from the review detail of an App Store version, which
    /// <see cref="UpdateAppStoreReviewDetailAsync"/> changes.
    /// </remarks>
    /// <param name="betaAppReviewDetailId">The opaque resource ID of the review detail.</param>
    /// <param name="request">The attributes to change.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the updated Beta App Review Details resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/patch-v1-betaappreviewdetails-_id_"/>
    public async Task<ResourceResponse<BetaAppReviewDetail>> UpdateBetaAppReviewDetailAsync(
        string betaAppReviewDetailId,
        BetaAppReviewDetailUpdateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<BetaAppReviewDetail>>(
                path: $"/v1/betaAppReviewDetails/{betaAppReviewDetailId}",
                method: HttpMethod.Patch,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads the app a beta app review detail belongs to.
    /// </summary>
    /// <param name="betaAppReviewDetailId">The opaque resource ID of the review detail.</param>
    /// <param name="query">Optional query parameters such as fields.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a single Apps resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-betaappreviewdetails-_id_-app"/>
    public async Task<ResourceResponse<App>> GetAppForBetaAppReviewDetailAsync(
        string betaAppReviewDetailId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<App>>(
                path: $"/v1/betaAppReviewDetails/{betaAppReviewDetailId}/app",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads the ID of the app a beta app review detail belongs to.
    /// </summary>
    /// <param name="betaAppReviewDetailId">The opaque resource ID of the review detail.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource ID of the app.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-betaappreviewdetails-_id_-relationships-app"/>
    public async Task<ResourceResponse<ResourceIdentifier>> GetAppIdForBetaAppReviewDetailAsync(
        string betaAppReviewDetailId,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<ResourceIdentifier>>(
                path: $"/v1/betaAppReviewDetails/{betaAppReviewDetailId}/relationships/app",
                method: HttpMethod.Get,
                queryParameters: null,
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }
}
