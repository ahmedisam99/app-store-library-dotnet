using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Enjna.AppStoreConnectApi.Models;

namespace Enjna.AppStoreConnectApi;

public partial class AppStoreConnectAPIClient
{
    /// <summary>
    /// Finds and lists what testers read about your apps in TestFlight, one entry for each app and
    /// language.
    /// </summary>
    /// <param name="query">Optional query parameters such as filters, fields, includes, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a list of Beta App Localizations resources.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-betaapplocalizations"/>
    public async Task<ResourceListResponse<BetaAppLocalization>> ListBetaAppLocalizationsAsync(
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<BetaAppLocalization>>(
                path: "/v1/betaAppLocalizations",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists what testers read about an app in TestFlight, one entry for each language.
    /// </summary>
    /// <param name="appId">The opaque resource ID of the app.</param>
    /// <param name="query">Optional query parameters such as fields and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a list of Beta App Localizations resources.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-apps-_id_-betaapplocalizations"/>
    public async Task<ResourceListResponse<BetaAppLocalization>> ListBetaAppLocalizationsForAppAsync(
        string appId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<BetaAppLocalization>>(
                path: $"/v1/apps/{appId}/betaAppLocalizations",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the IDs of the beta app localizations of an app.
    /// </summary>
    /// <param name="appId">The opaque resource ID of the app.</param>
    /// <param name="query">Optional query parameters such as a paging limit.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource IDs of the localizations.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-apps-_id_-relationships-betaapplocalizations"/>
    public async Task<ResourceListResponse<ResourceIdentifier>> ListBetaAppLocalizationIdsForAppAsync(
        string appId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<ResourceIdentifier>>(
                path: $"/v1/apps/{appId}/relationships/betaAppLocalizations",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Writes what testers read about an app in TestFlight, in a language it doesn't have yet.
    /// </summary>
    /// <remarks>
    /// Give every language a description before you submit a build for beta review. Apple requires
    /// it.
    /// </remarks>
    /// <param name="request">The localization to create, with its app.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the Beta App Localizations resource you created.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/post-v1-betaapplocalizations"/>
    public async Task<ResourceResponse<BetaAppLocalization>> CreateBetaAppLocalizationAsync(
        BetaAppLocalizationCreateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<BetaAppLocalization>>(
                path: "/v1/betaAppLocalizations",
                method: HttpMethod.Post,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads what testers read about an app in one language.
    /// </summary>
    /// <param name="betaAppLocalizationId">The opaque resource ID of the localization.</param>
    /// <param name="query">Optional query parameters such as fields and includes.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a single Beta App Localizations resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-betaapplocalizations-_id_"/>
    public async Task<ResourceResponse<BetaAppLocalization>> GetBetaAppLocalizationAsync(
        string betaAppLocalizationId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<BetaAppLocalization>>(
                path: $"/v1/betaAppLocalizations/{betaAppLocalizationId}",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Changes what testers read about an app in one language. You can do this at any time, and
    /// testers see the change in TestFlight.
    /// </summary>
    /// <remarks>
    /// Once an attribute has a value, Apple lets you change it but not remove it.
    /// </remarks>
    /// <param name="betaAppLocalizationId">The opaque resource ID of the localization.</param>
    /// <param name="request">The attributes to change.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the updated Beta App Localizations resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/patch-v1-betaapplocalizations-_id_"/>
    public async Task<ResourceResponse<BetaAppLocalization>> UpdateBetaAppLocalizationAsync(
        string betaAppLocalizationId,
        BetaAppLocalizationUpdateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<BetaAppLocalization>>(
                path: $"/v1/betaAppLocalizations/{betaAppLocalizationId}",
                method: HttpMethod.Patch,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Deletes what testers read about an app in one language.
    /// </summary>
    /// <param name="betaAppLocalizationId">The opaque resource ID of the localization.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task that completes once the App Store Connect API accepts the deletion.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/delete-v1-betaapplocalizations-_id_"/>
    public async Task DeleteBetaAppLocalizationAsync(
        string betaAppLocalizationId,
        CancellationToken cancellationToken = default)
    {
        await MakeRequestAsync<object>(
                path: $"/v1/betaAppLocalizations/{betaAppLocalizationId}",
                method: HttpMethod.Delete,
                queryParameters: null,
                body: null,
                parseResponse: false,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads the app a beta app localization belongs to.
    /// </summary>
    /// <param name="betaAppLocalizationId">The opaque resource ID of the localization.</param>
    /// <param name="query">Optional query parameters such as fields.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a single Apps resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-betaapplocalizations-_id_-app"/>
    public async Task<ResourceResponse<App>> GetAppForBetaAppLocalizationAsync(
        string betaAppLocalizationId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<App>>(
                path: $"/v1/betaAppLocalizations/{betaAppLocalizationId}/app",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads the ID of the app a beta app localization belongs to.
    /// </summary>
    /// <param name="betaAppLocalizationId">The opaque resource ID of the localization.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource ID of the app.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-betaapplocalizations-_id_-relationships-app"/>
    public async Task<ResourceResponse<ResourceIdentifier>> GetAppIdForBetaAppLocalizationAsync(
        string betaAppLocalizationId,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<ResourceIdentifier>>(
                path: $"/v1/betaAppLocalizations/{betaAppLocalizationId}/relationships/app",
                method: HttpMethod.Get,
                queryParameters: null,
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }
}
