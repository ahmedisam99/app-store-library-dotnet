using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Enjna.AppStoreConnectApi.Models;
using Enjna.AppStoreConnectApi.Models.Enums;

namespace Enjna.AppStoreConnectApi;

public partial class AppStoreConnectAPIClient
{
    /// <summary>
    /// Lists the app information of an app. An app that is on the App Store has two while you
    /// prepare its next version, so check <see cref="AppInfoAttributes.State"/> before you change
    /// one.
    /// </summary>
    /// <param name="appId">The opaque resource ID of the app.</param>
    /// <param name="query">Optional query parameters such as fields, includes, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a list of App Infos resources.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-apps-_id_-appinfos"/>
    public async Task<ResourceListResponse<AppInfo>> ListAppInfosForAppAsync(
        string appId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<AppInfo>>(
                path: $"/v1/apps/{appId}/appInfos",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the IDs of the app information of an app.
    /// </summary>
    /// <param name="appId">The opaque resource ID of the app.</param>
    /// <param name="query">Optional query parameters such as a paging limit.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource IDs of the app information.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-apps-_id_-relationships-appinfos"/>
    public async Task<ResourceListResponse<ResourceIdentifier>> ListAppInfoIdsForAppAsync(
        string appId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<ResourceIdentifier>>(
                path: $"/v1/apps/{appId}/relationships/appInfos",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads one App Infos resource, including whether you can edit it.
    /// </summary>
    /// <param name="appInfoId">The opaque resource ID of the app information.</param>
    /// <param name="query">Optional query parameters such as fields, includes, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the App Infos resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-appinfos-_id_"/>
    public async Task<ResourceResponse<AppInfo>> GetAppInfoAsync(
        string appInfoId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<AppInfo>>(
                path: $"/v1/appInfos/{appInfoId}",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Changes the App Store categories of an app. Find them with
    /// <see cref="ListAppCategoriesAsync"/>.
    /// </summary>
    /// <remarks>
    /// Apple accepts this only while the app information can be edited, which
    /// <see cref="AppInfoState"/> explains. The name and the privacy policy are in its
    /// localizations, and the age rating comes from its age rating declaration.
    /// </remarks>
    /// <param name="appInfoId">The opaque resource ID of the app information.</param>
    /// <param name="request">The categories to change.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the updated App Infos resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/patch-v1-appinfos-_id_"/>
    public async Task<ResourceResponse<AppInfo>> UpdateAppInfoAsync(
        string appInfoId,
        AppInfoUpdateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<AppInfo>>(
                path: $"/v1/appInfos/{appInfoId}",
                method: HttpMethod.Patch,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads the primary category of an app.
    /// </summary>
    /// <param name="appInfoId">The opaque resource ID of the app information.</param>
    /// <param name="query">Optional query parameters such as fields, includes, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the App Categories resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-appinfos-_id_-primarycategory"/>
    public async Task<ResourceResponse<AppCategory>> GetPrimaryCategoryForAppInfoAsync(
        string appInfoId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<AppCategory>>(
                path: $"/v1/appInfos/{appInfoId}/primaryCategory",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads the ID of the primary category of an app.
    /// </summary>
    /// <param name="appInfoId">The opaque resource ID of the app information.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource ID of the category.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-appinfos-_id_-relationships-primarycategory"/>
    public async Task<ResourceResponse<ResourceIdentifier>> GetPrimaryCategoryIdForAppInfoAsync(
        string appInfoId,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<ResourceIdentifier>>(
                path: $"/v1/appInfos/{appInfoId}/relationships/primaryCategory",
                method: HttpMethod.Get,
                queryParameters: null,
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads the first subcategory of the primary category of an app.
    /// </summary>
    /// <param name="appInfoId">The opaque resource ID of the app information.</param>
    /// <param name="query">Optional query parameters such as fields, includes, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the App Categories resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-appinfos-_id_-primarysubcategoryone"/>
    public async Task<ResourceResponse<AppCategory>> GetPrimarySubcategoryOneForAppInfoAsync(
        string appInfoId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<AppCategory>>(
                path: $"/v1/appInfos/{appInfoId}/primarySubcategoryOne",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads the ID of the first subcategory of the primary category of an app.
    /// </summary>
    /// <param name="appInfoId">The opaque resource ID of the app information.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource ID of the category.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-appinfos-_id_-relationships-primarysubcategoryone"/>
    public async Task<ResourceResponse<ResourceIdentifier>> GetPrimarySubcategoryOneIdForAppInfoAsync(
        string appInfoId,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<ResourceIdentifier>>(
                path: $"/v1/appInfos/{appInfoId}/relationships/primarySubcategoryOne",
                method: HttpMethod.Get,
                queryParameters: null,
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads the second subcategory of the primary category of an app.
    /// </summary>
    /// <param name="appInfoId">The opaque resource ID of the app information.</param>
    /// <param name="query">Optional query parameters such as fields, includes, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the App Categories resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-appinfos-_id_-primarysubcategorytwo"/>
    public async Task<ResourceResponse<AppCategory>> GetPrimarySubcategoryTwoForAppInfoAsync(
        string appInfoId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<AppCategory>>(
                path: $"/v1/appInfos/{appInfoId}/primarySubcategoryTwo",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads the ID of the second subcategory of the primary category of an app.
    /// </summary>
    /// <param name="appInfoId">The opaque resource ID of the app information.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource ID of the category.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-appinfos-_id_-relationships-primarysubcategorytwo"/>
    public async Task<ResourceResponse<ResourceIdentifier>> GetPrimarySubcategoryTwoIdForAppInfoAsync(
        string appInfoId,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<ResourceIdentifier>>(
                path: $"/v1/appInfos/{appInfoId}/relationships/primarySubcategoryTwo",
                method: HttpMethod.Get,
                queryParameters: null,
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads the secondary category of an app.
    /// </summary>
    /// <param name="appInfoId">The opaque resource ID of the app information.</param>
    /// <param name="query">Optional query parameters such as fields, includes, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the App Categories resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-appinfos-_id_-secondarycategory"/>
    public async Task<ResourceResponse<AppCategory>> GetSecondaryCategoryForAppInfoAsync(
        string appInfoId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<AppCategory>>(
                path: $"/v1/appInfos/{appInfoId}/secondaryCategory",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads the ID of the secondary category of an app.
    /// </summary>
    /// <param name="appInfoId">The opaque resource ID of the app information.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource ID of the category.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-appinfos-_id_-relationships-secondarycategory"/>
    public async Task<ResourceResponse<ResourceIdentifier>> GetSecondaryCategoryIdForAppInfoAsync(
        string appInfoId,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<ResourceIdentifier>>(
                path: $"/v1/appInfos/{appInfoId}/relationships/secondaryCategory",
                method: HttpMethod.Get,
                queryParameters: null,
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads the first subcategory of the secondary category of an app.
    /// </summary>
    /// <param name="appInfoId">The opaque resource ID of the app information.</param>
    /// <param name="query">Optional query parameters such as fields, includes, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the App Categories resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-appinfos-_id_-secondarysubcategoryone"/>
    public async Task<ResourceResponse<AppCategory>> GetSecondarySubcategoryOneForAppInfoAsync(
        string appInfoId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<AppCategory>>(
                path: $"/v1/appInfos/{appInfoId}/secondarySubcategoryOne",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads the ID of the first subcategory of the secondary category of an app.
    /// </summary>
    /// <param name="appInfoId">The opaque resource ID of the app information.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource ID of the category.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-appinfos-_id_-relationships-secondarysubcategoryone"/>
    public async Task<ResourceResponse<ResourceIdentifier>> GetSecondarySubcategoryOneIdForAppInfoAsync(
        string appInfoId,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<ResourceIdentifier>>(
                path: $"/v1/appInfos/{appInfoId}/relationships/secondarySubcategoryOne",
                method: HttpMethod.Get,
                queryParameters: null,
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads the second subcategory of the secondary category of an app.
    /// </summary>
    /// <param name="appInfoId">The opaque resource ID of the app information.</param>
    /// <param name="query">Optional query parameters such as fields, includes, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the App Categories resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-appinfos-_id_-secondarysubcategorytwo"/>
    public async Task<ResourceResponse<AppCategory>> GetSecondarySubcategoryTwoForAppInfoAsync(
        string appInfoId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<AppCategory>>(
                path: $"/v1/appInfos/{appInfoId}/secondarySubcategoryTwo",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads the ID of the second subcategory of the secondary category of an app.
    /// </summary>
    /// <param name="appInfoId">The opaque resource ID of the app information.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource ID of the category.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-appinfos-_id_-relationships-secondarysubcategorytwo"/>
    public async Task<ResourceResponse<ResourceIdentifier>> GetSecondarySubcategoryTwoIdForAppInfoAsync(
        string appInfoId,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<ResourceIdentifier>>(
                path: $"/v1/appInfos/{appInfoId}/relationships/secondarySubcategoryTwo",
                method: HttpMethod.Get,
                queryParameters: null,
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the localizations of app information, one for each language. Filter by <c>locale</c>
    /// to find one.
    /// </summary>
    /// <param name="appInfoId">The opaque resource ID of the app information.</param>
    /// <param name="query">Optional query parameters such as filters, fields, includes, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a list of App Info Localizations resources.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-appinfos-_id_-appinfolocalizations"/>
    public async Task<ResourceListResponse<AppInfoLocalization>> ListLocalizationsForAppInfoAsync(
        string appInfoId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<AppInfoLocalization>>(
                path: $"/v1/appInfos/{appInfoId}/appInfoLocalizations",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the IDs of the localizations of app information.
    /// </summary>
    /// <param name="appInfoId">The opaque resource ID of the app information.</param>
    /// <param name="query">Optional query parameters such as a paging limit.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource IDs of the localizations.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-appinfos-_id_-relationships-appinfolocalizations"/>
    public async Task<ResourceListResponse<ResourceIdentifier>> ListLocalizationIdsForAppInfoAsync(
        string appInfoId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<ResourceIdentifier>>(
                path: $"/v1/appInfos/{appInfoId}/relationships/appInfoLocalizations",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Adds a language to app information.
    /// </summary>
    /// <remarks>
    /// Add the same language to the App Store version with
    /// <see cref="CreateAppStoreVersionLocalizationAsync"/>. Apple answers with an error when you
    /// submit a version whose languages differ from those of the app information. Apple accepts
    /// this only while the app information can be edited, which <see cref="AppInfoState"/>
    /// explains.
    /// </remarks>
    /// <param name="request">The localization to create, and the app information it belongs to.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the App Info Localizations resource you created.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/post-v1-appinfolocalizations"/>
    public async Task<ResourceResponse<AppInfoLocalization>> CreateAppInfoLocalizationAsync(
        AppInfoLocalizationCreateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<AppInfoLocalization>>(
                path: "/v1/appInfoLocalizations",
                method: HttpMethod.Post,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads one localization of app information.
    /// </summary>
    /// <param name="appInfoLocalizationId">The opaque resource ID of the app info localization.</param>
    /// <param name="query">Optional query parameters such as fields and includes.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the App Info Localizations resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-appinfolocalizations-_id_"/>
    public async Task<ResourceResponse<AppInfoLocalization>> GetAppInfoLocalizationAsync(
        string appInfoLocalizationId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<AppInfoLocalization>>(
                path: $"/v1/appInfoLocalizations/{appInfoLocalizationId}",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Changes the name, subtitle or privacy policy of an app in one language.
    /// </summary>
    /// <remarks>
    /// Apple accepts this only while the app information can be edited, which
    /// <see cref="AppInfoState"/> explains.
    /// </remarks>
    /// <param name="appInfoLocalizationId">The opaque resource ID of the app info localization.</param>
    /// <param name="request">The attributes to change.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the updated App Info Localizations resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/patch-v1-appinfolocalizations-_id_"/>
    public async Task<ResourceResponse<AppInfoLocalization>> UpdateAppInfoLocalizationAsync(
        string appInfoLocalizationId,
        AppInfoLocalizationUpdateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<AppInfoLocalization>>(
                path: $"/v1/appInfoLocalizations/{appInfoLocalizationId}",
                method: HttpMethod.Patch,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Deletes a language from app information. Delete it from the App Store version too, with
    /// <see cref="DeleteAppStoreVersionLocalizationAsync"/>, since both need the same languages.
    /// </summary>
    /// <remarks>
    /// Apple accepts this only while the app information can be edited, which
    /// <see cref="AppInfoState"/> explains.
    /// </remarks>
    /// <param name="appInfoLocalizationId">The opaque resource ID of the app info localization.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task that completes once the App Store Connect API accepts the deletion.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/delete-v1-appinfolocalizations-_id_"/>
    public async Task DeleteAppInfoLocalizationAsync(
        string appInfoLocalizationId,
        CancellationToken cancellationToken = default)
    {
        await MakeRequestAsync<object>(
                path: $"/v1/appInfoLocalizations/{appInfoLocalizationId}",
                method: HttpMethod.Delete,
                queryParameters: null,
                body: null,
                parseResponse: false,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads your answers to the questions that decide the age rating of an app.
    /// </summary>
    /// <param name="appInfoId">The opaque resource ID of the app information.</param>
    /// <param name="query">Optional query parameters such as fields.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the Age Rating Declarations resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-appinfos-_id_-ageratingdeclaration"/>
    public async Task<ResourceResponse<AgeRatingDeclaration>> GetAgeRatingDeclarationForAppInfoAsync(
        string appInfoId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<AgeRatingDeclaration>>(
                path: $"/v1/appInfos/{appInfoId}/ageRatingDeclaration",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads the ID of the age rating declaration of an app.
    /// </summary>
    /// <param name="appInfoId">The opaque resource ID of the app information.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource ID of the age rating declaration.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-appinfos-_id_-relationships-ageratingdeclaration"/>
    public async Task<ResourceResponse<ResourceIdentifier>> GetAgeRatingDeclarationIdForAppInfoAsync(
        string appInfoId,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<ResourceIdentifier>>(
                path: $"/v1/appInfos/{appInfoId}/relationships/ageRatingDeclaration",
                method: HttpMethod.Get,
                queryParameters: null,
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Answers the questions that decide the age rating of an app. The declaration is always there,
    /// so you never create one.
    /// </summary>
    /// <remarks>
    /// Every question needs an answer before you submit the app. You can send only the answers that
    /// change once the others have one. Apple adds questions over time, so for an update, look for
    /// answers that are <c>null</c> too. App Store Connect works out a rating for each territory
    /// from them, which <see cref="ListTerritoryAgeRatingsForAppInfoAsync"/> reads. Apple accepts
    /// this only while the app information can be edited, which <see cref="AppInfoState"/> explains.
    /// </remarks>
    /// <param name="ageRatingDeclarationId">The opaque resource ID of the age rating declaration.</param>
    /// <param name="request">The answers to change.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the updated Age Rating Declarations resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/patch-v1-ageratingdeclarations-_id_"/>
    public async Task<ResourceResponse<AgeRatingDeclaration>> UpdateAgeRatingDeclarationAsync(
        string ageRatingDeclarationId,
        AgeRatingDeclarationUpdateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<AgeRatingDeclaration>>(
                path: $"/v1/ageRatingDeclarations/{ageRatingDeclarationId}",
                method: HttpMethod.Patch,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the age rating of an app in each territory. Include <c>territory</c> to see which one
    /// each is for, and set a limit of 200, or follow the pages, to get them all.
    /// </summary>
    /// <param name="appInfoId">The opaque resource ID of the app information.</param>
    /// <param name="query">Optional query parameters such as fields, includes, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a list of Territory Age Ratings resources.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-appinfos-_id_-territoryageratings"/>
    public async Task<ResourceListResponse<TerritoryAgeRating>> ListTerritoryAgeRatingsForAppInfoAsync(
        string appInfoId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<TerritoryAgeRating>>(
                path: $"/v1/appInfos/{appInfoId}/territoryAgeRatings",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the IDs of the territory age ratings of an app.
    /// </summary>
    /// <param name="appInfoId">The opaque resource ID of the app information.</param>
    /// <param name="query">Optional query parameters such as a paging limit.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource IDs of the territory age ratings.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-appinfos-_id_-relationships-territoryageratings"/>
    public async Task<ResourceListResponse<ResourceIdentifier>> ListTerritoryAgeRatingIdsForAppInfoAsync(
        string appInfoId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<ResourceIdentifier>>(
                path: $"/v1/appInfos/{appInfoId}/relationships/territoryAgeRatings",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }
}
