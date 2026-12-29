using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Enjna.AppStoreConnectApi.Models;

namespace Enjna.AppStoreConnectApi;

public partial class AppStoreConnectAPIClient
{
    /// <summary>
    /// Lists the custom product pages of an app. Filter by <c>visible</c> to find the ones people
    /// can see.
    /// </summary>
    /// <param name="appId">The opaque resource ID of the app.</param>
    /// <param name="query">Optional query parameters such as filters, fields, includes, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a list of App Custom Product Pages resources.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-apps-_id_-appcustomproductpages"/>
    public async Task<ResourceListResponse<AppCustomProductPage>> ListAppCustomProductPagesForAppAsync(
        string appId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<AppCustomProductPage>>(
                path: $"/v1/apps/{appId}/appCustomProductPages",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the IDs of the custom product pages of an app.
    /// </summary>
    /// <param name="appId">The opaque resource ID of the app.</param>
    /// <param name="query">Optional query parameters such as a paging limit.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource IDs of the custom product pages.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-apps-_id_-relationships-appcustomproductpages"/>
    public async Task<ResourceListResponse<ResourceIdentifier>> ListAppCustomProductPageIdsForAppAsync(
        string appId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<ResourceIdentifier>>(
                path: $"/v1/apps/{appId}/relationships/appCustomProductPages",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Creates a custom product page, with its first version and the languages of that version.
    /// </summary>
    /// <remarks>
    /// People can't see the page until App Review approves its version. An app can have up to 70
    /// pages. They work on iPhone and iPad.
    /// </remarks>
    /// <param name="request">The page to create, with its first version and at least one localization.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the App Custom Product Pages resource you created.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/post-v1-appcustomproductpages"/>
    public async Task<ResourceResponse<AppCustomProductPage>> CreateAppCustomProductPageAsync(
        AppCustomProductPageCreateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<AppCustomProductPage>>(
                path: "/v1/appCustomProductPages",
                method: HttpMethod.Post,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads one custom product page, including the address to share.
    /// </summary>
    /// <param name="appCustomProductPageId">The opaque resource ID of the custom product page.</param>
    /// <param name="query">Optional query parameters such as fields, includes, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the App Custom Product Pages resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-appcustomproductpages-_id_"/>
    public async Task<ResourceResponse<AppCustomProductPage>> GetAppCustomProductPageAsync(
        string appCustomProductPageId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<AppCustomProductPage>>(
                path: $"/v1/appCustomProductPages/{appCustomProductPageId}",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Renames a custom product page, or shows or hides it.
    /// </summary>
    /// <remarks>
    /// You can hide a page at any time. Its address then opens the app's default product page. To
    /// change what is on the page, edit its version.
    /// </remarks>
    /// <param name="appCustomProductPageId">The opaque resource ID of the custom product page.</param>
    /// <param name="request">The attributes to change.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the updated App Custom Product Pages resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/patch-v1-appcustomproductpages-_id_"/>
    public async Task<ResourceResponse<AppCustomProductPage>> UpdateAppCustomProductPageAsync(
        string appCustomProductPageId,
        AppCustomProductPageUpdateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<AppCustomProductPage>>(
                path: $"/v1/appCustomProductPages/{appCustomProductPageId}",
                method: HttpMethod.Patch,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Deletes a custom product page. You can't undo this.
    /// </summary>
    /// <remarks>
    /// Its address then opens the app's default product page. To take a page down for a while, hide
    /// it with <see cref="UpdateAppCustomProductPageAsync"/> instead.
    /// </remarks>
    /// <param name="appCustomProductPageId">The opaque resource ID of the custom product page.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task that completes once the App Store Connect API accepts the deletion.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/delete-v1-appcustomproductpages-_id_"/>
    public async Task DeleteAppCustomProductPageAsync(
        string appCustomProductPageId,
        CancellationToken cancellationToken = default)
    {
        await MakeRequestAsync<object>(
                path: $"/v1/appCustomProductPages/{appCustomProductPageId}",
                method: HttpMethod.Delete,
                queryParameters: null,
                body: null,
                parseResponse: false,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the versions of a custom product page. Filter by <c>state</c> to find the one you can
    /// edit.
    /// </summary>
    /// <param name="appCustomProductPageId">The opaque resource ID of the custom product page.</param>
    /// <param name="query">Optional query parameters such as filters, fields, includes, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a list of App Custom Product Page Versions resources.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-appcustomproductpages-_id_-appcustomproductpageversions"/>
    public async Task<ResourceListResponse<AppCustomProductPageVersion>> ListVersionsForAppCustomProductPageAsync(
        string appCustomProductPageId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<AppCustomProductPageVersion>>(
                path: $"/v1/appCustomProductPages/{appCustomProductPageId}/appCustomProductPageVersions",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the IDs of the versions of a custom product page.
    /// </summary>
    /// <param name="appCustomProductPageId">The opaque resource ID of the custom product page.</param>
    /// <param name="query">Optional query parameters such as a paging limit.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource IDs of the versions.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-appcustomproductpages-_id_-relationships-appcustomproductpageversions"/>
    public async Task<ResourceListResponse<ResourceIdentifier>> ListVersionIdsForAppCustomProductPageAsync(
        string appCustomProductPageId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<ResourceIdentifier>>(
                path: $"/v1/appCustomProductPages/{appCustomProductPageId}/relationships/appCustomProductPageVersions",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Starts the next version of a custom product page. The one before it stays on the App Store
    /// until App Review approves the new one.
    /// </summary>
    /// <remarks>
    /// Look for a version you can still edit first, with
    /// <see cref="ListVersionsForAppCustomProductPageAsync"/>. Apple doesn't say whether the new
    /// version starts with a copy of the localizations of the one before it, so read them with
    /// <see cref="ListLocalizationsForAppCustomProductPageVersionAsync"/> before you add any.
    /// </remarks>
    /// <param name="request">The version to create, and the page it belongs to.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the App Custom Product Page Versions resource you created.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/post-v1-appcustomproductpageversions"/>
    public async Task<ResourceResponse<AppCustomProductPageVersion>> CreateAppCustomProductPageVersionAsync(
        AppCustomProductPageVersionCreateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<AppCustomProductPageVersion>>(
                path: "/v1/appCustomProductPageVersions",
                method: HttpMethod.Post,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads one version of a custom product page, including where it sits in review.
    /// </summary>
    /// <param name="appCustomProductPageVersionId">The opaque resource ID of the custom product page version.</param>
    /// <param name="query">Optional query parameters such as fields, includes, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the App Custom Product Page Versions resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-appcustomproductpageversions-_id_"/>
    public async Task<ResourceResponse<AppCustomProductPageVersion>> GetAppCustomProductPageVersionAsync(
        string appCustomProductPageVersionId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<AppCustomProductPageVersion>>(
                path: $"/v1/appCustomProductPageVersions/{appCustomProductPageVersionId}",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Changes or clears the deep link of a custom product page version.
    /// </summary>
    /// <param name="appCustomProductPageVersionId">The opaque resource ID of the custom product page version.</param>
    /// <param name="request">The attributes to change.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the updated App Custom Product Page Versions resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/patch-v1-appcustomproductpageversions-_id_"/>
    public async Task<ResourceResponse<AppCustomProductPageVersion>> UpdateAppCustomProductPageVersionAsync(
        string appCustomProductPageVersionId,
        AppCustomProductPageVersionUpdateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<AppCustomProductPageVersion>>(
                path: $"/v1/appCustomProductPageVersions/{appCustomProductPageVersionId}",
                method: HttpMethod.Patch,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the localizations of a custom product page version, one for each language. Filter by
    /// <c>locale</c> to find one.
    /// </summary>
    /// <param name="appCustomProductPageVersionId">The opaque resource ID of the custom product page version.</param>
    /// <param name="query">Optional query parameters such as filters, fields, includes, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a list of App Custom Product Page Localizations resources.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-appcustomproductpageversions-_id_-appcustomproductpagelocalizations"/>
    public async Task<ResourceListResponse<AppCustomProductPageLocalization>> ListLocalizationsForAppCustomProductPageVersionAsync(
        string appCustomProductPageVersionId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<AppCustomProductPageLocalization>>(
                path: $"/v1/appCustomProductPageVersions/{appCustomProductPageVersionId}/appCustomProductPageLocalizations",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the IDs of the localizations of a custom product page version.
    /// </summary>
    /// <param name="appCustomProductPageVersionId">The opaque resource ID of the custom product page version.</param>
    /// <param name="query">Optional query parameters such as a paging limit.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource IDs of the localizations.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-appcustomproductpageversions-_id_-relationships-appcustomproductpagelocalizations"/>
    public async Task<ResourceListResponse<ResourceIdentifier>> ListLocalizationIdsForAppCustomProductPageVersionAsync(
        string appCustomProductPageVersionId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<ResourceIdentifier>>(
                path: $"/v1/appCustomProductPageVersions/{appCustomProductPageVersionId}/relationships/appCustomProductPageLocalizations",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Adds a language to a custom product page version.
    /// </summary>
    /// <param name="request">The localization to create, and the version it belongs to.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the App Custom Product Page Localizations resource you created.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/post-v1-appcustomproductpagelocalizations"/>
    public async Task<ResourceResponse<AppCustomProductPageLocalization>> CreateAppCustomProductPageLocalizationAsync(
        AppCustomProductPageLocalizationCreateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<AppCustomProductPageLocalization>>(
                path: "/v1/appCustomProductPageLocalizations",
                method: HttpMethod.Post,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads a custom product page version in one language.
    /// </summary>
    /// <param name="appCustomProductPageLocalizationId">The opaque resource ID of the localization.</param>
    /// <param name="query">Optional query parameters such as fields, includes, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the App Custom Product Page Localizations resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-appcustomproductpagelocalizations-_id_"/>
    public async Task<ResourceResponse<AppCustomProductPageLocalization>> GetAppCustomProductPageLocalizationAsync(
        string appCustomProductPageLocalizationId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<AppCustomProductPageLocalization>>(
                path: $"/v1/appCustomProductPageLocalizations/{appCustomProductPageLocalizationId}",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Changes the promotional text of a custom product page in one language.
    /// </summary>
    /// <remarks>
    /// Apple disagrees with itself on when you can do this. Its reference says at any time, and App
    /// Store Connect Help says not while the page is under review.
    /// </remarks>
    /// <param name="appCustomProductPageLocalizationId">The opaque resource ID of the localization.</param>
    /// <param name="request">The attributes to change.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the updated App Custom Product Page Localizations resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/patch-v1-appcustomproductpagelocalizations-_id_"/>
    public async Task<ResourceResponse<AppCustomProductPageLocalization>> UpdateAppCustomProductPageLocalizationAsync(
        string appCustomProductPageLocalizationId,
        AppCustomProductPageLocalizationUpdateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<AppCustomProductPageLocalization>>(
                path: $"/v1/appCustomProductPageLocalizations/{appCustomProductPageLocalizationId}",
                method: HttpMethod.Patch,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Removes a language from a custom product page version.
    /// </summary>
    /// <param name="appCustomProductPageLocalizationId">The opaque resource ID of the localization.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task that completes once the App Store Connect API accepts the deletion.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/delete-v1-appcustomproductpagelocalizations-_id_"/>
    public async Task DeleteAppCustomProductPageLocalizationAsync(
        string appCustomProductPageLocalizationId,
        CancellationToken cancellationToken = default)
    {
        await MakeRequestAsync<object>(
                path: $"/v1/appCustomProductPageLocalizations/{appCustomProductPageLocalizationId}",
                method: HttpMethod.Delete,
                queryParameters: null,
                body: null,
                parseResponse: false,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the search keywords of a custom product page in one language.
    /// </summary>
    /// <param name="appCustomProductPageLocalizationId">The opaque resource ID of the localization.</param>
    /// <param name="query">Optional query parameters such as filters, fields, and a paging limit.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a list of App Keywords resources.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-appcustomproductpagelocalizations-_id_-searchkeywords"/>
    public async Task<ResourceListResponse<AppKeyword>> ListSearchKeywordsForAppCustomProductPageLocalizationAsync(
        string appCustomProductPageLocalizationId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<AppKeyword>>(
                path: $"/v1/appCustomProductPageLocalizations/{appCustomProductPageLocalizationId}/searchKeywords",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the IDs of the search keywords of a custom product page in one language.
    /// </summary>
    /// <param name="appCustomProductPageLocalizationId">The opaque resource ID of the localization.</param>
    /// <param name="query">Optional query parameters such as a paging limit.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource IDs of the search keywords.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-appcustomproductpagelocalizations-_id_-relationships-searchkeywords"/>
    public async Task<ResourceListResponse<ResourceIdentifier>> ListSearchKeywordIdsForAppCustomProductPageLocalizationAsync(
        string appCustomProductPageLocalizationId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<ResourceIdentifier>>(
                path: $"/v1/appCustomProductPageLocalizations/{appCustomProductPageLocalizationId}/relationships/searchKeywords",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Adds search keywords to a custom product page in one language, beside the ones it has.
    /// </summary>
    /// <remarks>
    /// People who search for one of them see this page in the results, instead of the app's default
    /// one. That starts once the page is approved and visible. The keywords have to be ones of the
    /// latest approved version of the app, and Apple advises to use each combination on a single
    /// page.
    /// </remarks>
    /// <param name="appCustomProductPageLocalizationId">The opaque resource ID of the localization.</param>
    /// <param name="appKeywordIds">The opaque resource IDs of the search keywords to add. Find them with <see cref="ListSearchKeywordsForAppAsync"/>.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task that completes once the App Store Connect API accepts the change.</returns>
    /// <exception cref="ArgumentNullException">Thrown when the search keyword IDs are <c>null</c>.</exception>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/post-v1-appcustomproductpagelocalizations-_id_-relationships-searchkeywords"/>
    public async Task AddSearchKeywordsToAppCustomProductPageLocalizationAsync(
        string appCustomProductPageLocalizationId,
        string[] appKeywordIds,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(appKeywordIds);

        await MakeRequestAsync<object>(
                path: $"/v1/appCustomProductPageLocalizations/{appCustomProductPageLocalizationId}/relationships/searchKeywords",
                method: HttpMethod.Post,
                queryParameters: null,
                body: RelationshipDeclarationList.To("appKeywords", appKeywordIds),
                parseResponse: false,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Removes search keywords from a custom product page in one language, and leaves its other
    /// ones in place.
    /// </summary>
    /// <param name="appCustomProductPageLocalizationId">The opaque resource ID of the localization.</param>
    /// <param name="appKeywordIds">The opaque resource IDs of the search keywords to remove.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task that completes once the App Store Connect API accepts the change.</returns>
    /// <exception cref="ArgumentNullException">Thrown when the search keyword IDs are <c>null</c>.</exception>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/delete-v1-appcustomproductpagelocalizations-_id_-relationships-searchkeywords"/>
    public async Task RemoveSearchKeywordsFromAppCustomProductPageLocalizationAsync(
        string appCustomProductPageLocalizationId,
        string[] appKeywordIds,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(appKeywordIds);

        await MakeRequestAsync<object>(
                path: $"/v1/appCustomProductPageLocalizations/{appCustomProductPageLocalizationId}/relationships/searchKeywords",
                method: HttpMethod.Delete,
                queryParameters: null,
                body: RelationshipDeclarationList.To("appKeywords", appKeywordIds),
                parseResponse: false,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }
}
