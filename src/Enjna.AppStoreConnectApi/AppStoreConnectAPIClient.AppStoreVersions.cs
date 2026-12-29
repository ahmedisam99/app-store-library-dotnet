using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Enjna.AppStoreConnectApi.Models;
using Enjna.AppStoreConnectApi.Models.Enums;

namespace Enjna.AppStoreConnectApi;

public partial class AppStoreConnectAPIClient
{
    /// <summary>
    /// Lists the App Store versions of an app on every platform. Filter by <c>platform</c> and
    /// <c>appVersionState</c> to find the one you are preparing.
    /// </summary>
    /// <remarks>
    /// Apple deprecated the <c>appStoreState</c> filter in favor of <c>appVersionState</c>.
    /// </remarks>
    /// <param name="appId">The opaque resource ID of the app.</param>
    /// <param name="query">Optional query parameters such as filters, fields, includes, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a list of App Store Versions resources.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-apps-_id_-appstoreversions"/>
    public async Task<ResourceListResponse<AppStoreVersion>> ListAppStoreVersionsForAppAsync(
        string appId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<AppStoreVersion>>(
                path: $"/v1/apps/{appId}/appStoreVersions",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the IDs of the App Store versions of an app.
    /// </summary>
    /// <param name="appId">The opaque resource ID of the app.</param>
    /// <param name="query">Optional query parameters such as a paging limit.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource IDs of the App Store versions.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-apps-_id_-relationships-appstoreversions"/>
    public async Task<ResourceListResponse<ResourceIdentifier>> ListAppStoreVersionIdsForAppAsync(
        string appId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<ResourceIdentifier>>(
                path: $"/v1/apps/{appId}/relationships/appStoreVersions",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads the App Store version a build is attached to.
    /// </summary>
    /// <param name="buildId">The opaque resource ID of the build.</param>
    /// <param name="query">Optional query parameters such as fields, includes, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the App Store Versions resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-builds-_id_-appstoreversion"/>
    public async Task<ResourceResponse<AppStoreVersion>> GetAppStoreVersionForBuildAsync(
        string buildId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<AppStoreVersion>>(
                path: $"/v1/builds/{buildId}/appStoreVersion",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads the ID of the App Store version a build is attached to.
    /// </summary>
    /// <param name="buildId">The opaque resource ID of the build.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource ID of the App Store version.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-builds-_id_-relationships-appstoreversion"/>
    public async Task<ResourceResponse<ResourceIdentifier>> GetAppStoreVersionIdForBuildAsync(
        string buildId,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<ResourceIdentifier>>(
                path: $"/v1/builds/{buildId}/relationships/appStoreVersion",
                method: HttpMethod.Get,
                queryParameters: null,
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Creates the next App Store version of an app, or its first version on another platform.
    /// </summary>
    /// <remarks>
    /// If the platform already has a version, that one has to be
    /// <see cref="AppVersionState.ReadyForDistribution"/> first. The new version starts with a copy
    /// of its metadata, so read its localizations with
    /// <see cref="ListLocalizationsForAppStoreVersionAsync"/> and change those, rather than
    /// creating them again. A version on a platform the app is new to starts with the metadata of
    /// another platform, except its description, promotional text and screenshots.
    /// </remarks>
    /// <param name="request">The version to create, and the app it belongs to.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the App Store Versions resource you created.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/post-v1-appstoreversions"/>
    public async Task<ResourceResponse<AppStoreVersion>> CreateAppStoreVersionAsync(
        AppStoreVersionCreateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<AppStoreVersion>>(
                path: "/v1/appStoreVersions",
                method: HttpMethod.Post,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads one App Store version, including where it sits in review.
    /// </summary>
    /// <param name="appStoreVersionId">The opaque resource ID of the App Store version.</param>
    /// <param name="query">Optional query parameters such as fields, includes, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the App Store Versions resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-appstoreversions-_id_"/>
    public async Task<ResourceResponse<AppStoreVersion>> GetAppStoreVersionAsync(
        string appStoreVersionId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<AppStoreVersion>>(
                path: $"/v1/appStoreVersions/{appStoreVersionId}",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Changes an App Store version, such as its version number or how it goes live. Its text is in
    /// its localizations, which <see cref="UpdateAppStoreVersionLocalizationAsync"/> changes.
    /// </summary>
    /// <remarks>
    /// Apple accepts most changes only in some states, which <see cref="AppVersionState"/> lists.
    /// </remarks>
    /// <param name="appStoreVersionId">The opaque resource ID of the App Store version.</param>
    /// <param name="request">The attributes and relationships to change.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the updated App Store Versions resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/patch-v1-appstoreversions-_id_"/>
    public async Task<ResourceResponse<AppStoreVersion>> UpdateAppStoreVersionAsync(
        string appStoreVersionId,
        AppStoreVersionUpdateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<AppStoreVersion>>(
                path: $"/v1/appStoreVersions/{appStoreVersionId}",
                method: HttpMethod.Patch,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Deletes an App Store version.
    /// </summary>
    /// <param name="appStoreVersionId">The opaque resource ID of the App Store version.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task that completes once the App Store Connect API accepts the deletion.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/delete-v1-appstoreversions-_id_"/>
    public async Task DeleteAppStoreVersionAsync(
        string appStoreVersionId,
        CancellationToken cancellationToken = default)
    {
        await MakeRequestAsync<object>(
                path: $"/v1/appStoreVersions/{appStoreVersionId}",
                method: HttpMethod.Delete,
                queryParameters: null,
                body: null,
                parseResponse: false,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads the build attached to an App Store version.
    /// </summary>
    /// <param name="appStoreVersionId">The opaque resource ID of the App Store version.</param>
    /// <param name="query">Optional query parameters such as fields.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the Builds resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-appstoreversions-_id_-build"/>
    public async Task<ResourceResponse<Build>> GetBuildForAppStoreVersionAsync(
        string appStoreVersionId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<Build>>(
                path: $"/v1/appStoreVersions/{appStoreVersionId}/build",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads the ID of the build attached to an App Store version.
    /// </summary>
    /// <param name="appStoreVersionId">The opaque resource ID of the App Store version.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource ID of the build.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-appstoreversions-_id_-relationships-build"/>
    public async Task<ResourceResponse<ResourceIdentifier>> GetBuildIdForAppStoreVersionAsync(
        string appStoreVersionId,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<ResourceIdentifier>>(
                path: $"/v1/appStoreVersions/{appStoreVersionId}/relationships/build",
                method: HttpMethod.Get,
                queryParameters: null,
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Attaches a build to an App Store version, in place of the one it has, or removes the one it
    /// has.
    /// </summary>
    /// <remarks>
    /// The build is the one people install. You can change it as often as you like until you submit
    /// the version to App Review. A build you replace or remove stays in App Store Connect.
    /// </remarks>
    /// <param name="appStoreVersionId">The opaque resource ID of the App Store version.</param>
    /// <param name="buildId">The opaque resource ID of the build to attach, or <c>null</c> to leave the version without one.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task that completes once the App Store Connect API accepts the change.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/patch-v1-appstoreversions-_id_-relationships-build"/>
    public async Task ReplaceBuildForAppStoreVersionAsync(
        string appStoreVersionId,
        string? buildId,
        CancellationToken cancellationToken = default)
    {
        await MakeRequestAsync<object>(
                path: $"/v1/appStoreVersions/{appStoreVersionId}/relationships/build",
                method: HttpMethod.Patch,
                queryParameters: null,
                body: buildId is null ? new RelationshipDeclaration { Data = null } : RelationshipDeclaration.To("builds", buildId),
                parseResponse: false,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads the customer reviews people wrote for one App Store version.
    /// </summary>
    /// <param name="appStoreVersionId">The opaque resource ID of the App Store version.</param>
    /// <param name="query">Optional query parameters such as filters, fields, includes, sorting, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a list of Customer Reviews resources.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-appstoreversions-_id_-customerreviews"/>
    public async Task<ResourceListResponse<CustomerReview>> ListCustomerReviewsForAppStoreVersionAsync(
        string appStoreVersionId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<CustomerReview>>(
                path: $"/v1/appStoreVersions/{appStoreVersionId}/customerReviews",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the IDs of the customer reviews of an App Store version.
    /// </summary>
    /// <param name="appStoreVersionId">The opaque resource ID of the App Store version.</param>
    /// <param name="query">Optional query parameters such as a paging limit.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource IDs of the customer reviews.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-appstoreversions-_id_-relationships-customerreviews"/>
    public async Task<ResourceListResponse<ResourceIdentifier>> ListCustomerReviewIdsForAppStoreVersionAsync(
        string appStoreVersionId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<ResourceIdentifier>>(
                path: $"/v1/appStoreVersions/{appStoreVersionId}/relationships/customerReviews",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the localizations of an App Store version, one for each language. Filter by
    /// <c>locale</c> to find one.
    /// </summary>
    /// <param name="appStoreVersionId">The opaque resource ID of the App Store version.</param>
    /// <param name="query">Optional query parameters such as filters, fields, includes, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a list of App Store Version Localizations resources.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-appstoreversions-_id_-appstoreversionlocalizations"/>
    public async Task<ResourceListResponse<AppStoreVersionLocalization>> ListLocalizationsForAppStoreVersionAsync(
        string appStoreVersionId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<AppStoreVersionLocalization>>(
                path: $"/v1/appStoreVersions/{appStoreVersionId}/appStoreVersionLocalizations",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the IDs of the localizations of an App Store version.
    /// </summary>
    /// <param name="appStoreVersionId">The opaque resource ID of the App Store version.</param>
    /// <param name="query">Optional query parameters such as a paging limit.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource IDs of the localizations.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-appstoreversions-_id_-relationships-appstoreversionlocalizations"/>
    public async Task<ResourceListResponse<ResourceIdentifier>> ListLocalizationIdsForAppStoreVersionAsync(
        string appStoreVersionId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<ResourceIdentifier>>(
                path: $"/v1/appStoreVersions/{appStoreVersionId}/relationships/appStoreVersionLocalizations",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Adds a language to an App Store version.
    /// </summary>
    /// <remarks>
    /// Add the same language to the app information too, with
    /// <see cref="CreateAppInfoLocalizationAsync"/>, or Apple answers with an error when you submit
    /// the version.
    /// </remarks>
    /// <param name="request">The localization to create, and the version it belongs to.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the App Store Version Localizations resource you created.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/post-v1-appstoreversionlocalizations"/>
    public async Task<ResourceResponse<AppStoreVersionLocalization>> CreateAppStoreVersionLocalizationAsync(
        AppStoreVersionLocalizationCreateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<AppStoreVersionLocalization>>(
                path: "/v1/appStoreVersionLocalizations",
                method: HttpMethod.Post,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads one localization of an App Store version.
    /// </summary>
    /// <param name="appStoreVersionLocalizationId">The opaque resource ID of the App Store version localization.</param>
    /// <param name="query">Optional query parameters such as fields, includes, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the App Store Version Localizations resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-appstoreversionlocalizations-_id_"/>
    public async Task<ResourceResponse<AppStoreVersionLocalization>> GetAppStoreVersionLocalizationAsync(
        string appStoreVersionLocalizationId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<AppStoreVersionLocalization>>(
                path: $"/v1/appStoreVersionLocalizations/{appStoreVersionLocalizationId}",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Changes the text of an App Store version in one language.
    /// </summary>
    /// <remarks>
    /// You can change the promotional text at any time, and the rest only in some states, which
    /// <see cref="AppVersionState"/> lists.
    /// </remarks>
    /// <param name="appStoreVersionLocalizationId">The opaque resource ID of the App Store version localization.</param>
    /// <param name="request">The attributes to change.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the updated App Store Version Localizations resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/patch-v1-appstoreversionlocalizations-_id_"/>
    public async Task<ResourceResponse<AppStoreVersionLocalization>> UpdateAppStoreVersionLocalizationAsync(
        string appStoreVersionLocalizationId,
        AppStoreVersionLocalizationUpdateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<AppStoreVersionLocalization>>(
                path: $"/v1/appStoreVersionLocalizations/{appStoreVersionLocalizationId}",
                method: HttpMethod.Patch,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Deletes a language from an App Store version. Delete it from the app information too, with
    /// <see cref="DeleteAppInfoLocalizationAsync"/>, since both need the same languages. Keep it
    /// there if the version of another platform still has it, because they share that information.
    /// </summary>
    /// <param name="appStoreVersionLocalizationId">The opaque resource ID of the App Store version localization.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task that completes once the App Store Connect API accepts the deletion.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/delete-v1-appstoreversionlocalizations-_id_"/>
    public async Task DeleteAppStoreVersionLocalizationAsync(
        string appStoreVersionLocalizationId,
        CancellationToken cancellationToken = default)
    {
        await MakeRequestAsync<object>(
                path: $"/v1/appStoreVersionLocalizations/{appStoreVersionLocalizationId}",
                method: HttpMethod.Delete,
                queryParameters: null,
                body: null,
                parseResponse: false,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the search keywords of an app. Filter by <c>platform</c> and <c>locale</c>.
    /// </summary>
    /// <param name="appId">The opaque resource ID of the app.</param>
    /// <param name="query">Optional query parameters such as filters, fields, and a paging limit.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a list of App Keywords resources.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-apps-_id_-searchkeywords"/>
    public async Task<ResourceListResponse<AppKeyword>> ListSearchKeywordsForAppAsync(
        string appId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<AppKeyword>>(
                path: $"/v1/apps/{appId}/searchKeywords",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the IDs of the search keywords of an app.
    /// </summary>
    /// <param name="appId">The opaque resource ID of the app.</param>
    /// <param name="query">Optional query parameters such as a paging limit.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource IDs of the search keywords.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-apps-_id_-relationships-searchkeywords"/>
    public async Task<ResourceListResponse<ResourceIdentifier>> ListSearchKeywordIdsForAppAsync(
        string appId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<ResourceIdentifier>>(
                path: $"/v1/apps/{appId}/relationships/searchKeywords",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the search keywords of an App Store version localization.
    /// </summary>
    /// <param name="appStoreVersionLocalizationId">The opaque resource ID of the App Store version localization.</param>
    /// <param name="query">Optional query parameters such as filters, fields, and a paging limit.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a list of App Keywords resources.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-appstoreversionlocalizations-_id_-searchkeywords"/>
    public async Task<ResourceListResponse<AppKeyword>> ListSearchKeywordsForAppStoreVersionLocalizationAsync(
        string appStoreVersionLocalizationId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<AppKeyword>>(
                path: $"/v1/appStoreVersionLocalizations/{appStoreVersionLocalizationId}/searchKeywords",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the IDs of the search keywords of an App Store version localization.
    /// </summary>
    /// <param name="appStoreVersionLocalizationId">The opaque resource ID of the App Store version localization.</param>
    /// <param name="query">Optional query parameters such as a paging limit.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource IDs of the search keywords.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-appstoreversionlocalizations-_id_-relationships-searchkeywords"/>
    public async Task<ResourceListResponse<ResourceIdentifier>> ListSearchKeywordIdsForAppStoreVersionLocalizationAsync(
        string appStoreVersionLocalizationId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<ResourceIdentifier>>(
                path: $"/v1/appStoreVersionLocalizations/{appStoreVersionLocalizationId}/relationships/searchKeywords",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Adds search keywords to an App Store version localization, beside the ones it has.
    /// </summary>
    /// <param name="appStoreVersionLocalizationId">The opaque resource ID of the App Store version localization.</param>
    /// <param name="appKeywordIds">The opaque resource IDs of the search keywords to add. Find them with <see cref="ListSearchKeywordsForAppAsync"/>.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task that completes once the App Store Connect API accepts the change.</returns>
    /// <exception cref="ArgumentNullException">Thrown when the search keyword IDs are <c>null</c>.</exception>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/post-v1-appstoreversionlocalizations-_id_-relationships-searchkeywords"/>
    public async Task AddSearchKeywordsToAppStoreVersionLocalizationAsync(
        string appStoreVersionLocalizationId,
        string[] appKeywordIds,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(appKeywordIds);

        await MakeRequestAsync<object>(
                path: $"/v1/appStoreVersionLocalizations/{appStoreVersionLocalizationId}/relationships/searchKeywords",
                method: HttpMethod.Post,
                queryParameters: null,
                body: RelationshipDeclarationList.To("appKeywords", appKeywordIds),
                parseResponse: false,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Removes search keywords from an App Store version localization, and leaves its other ones in
    /// place.
    /// </summary>
    /// <param name="appStoreVersionLocalizationId">The opaque resource ID of the App Store version localization.</param>
    /// <param name="appKeywordIds">The opaque resource IDs of the search keywords to remove.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task that completes once the App Store Connect API accepts the change.</returns>
    /// <exception cref="ArgumentNullException">Thrown when the search keyword IDs are <c>null</c>.</exception>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/delete-v1-appstoreversionlocalizations-_id_-relationships-searchkeywords"/>
    public async Task RemoveSearchKeywordsFromAppStoreVersionLocalizationAsync(
        string appStoreVersionLocalizationId,
        string[] appKeywordIds,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(appKeywordIds);

        await MakeRequestAsync<object>(
                path: $"/v1/appStoreVersionLocalizations/{appStoreVersionLocalizationId}/relationships/searchKeywords",
                method: HttpMethod.Delete,
                queryParameters: null,
                body: RelationshipDeclarationList.To("appKeywords", appKeywordIds),
                parseResponse: false,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads the phased release of an App Store version, including its state and the day it is on.
    /// </summary>
    /// <param name="appStoreVersionId">The opaque resource ID of the App Store version.</param>
    /// <param name="query">Optional query parameters such as fields.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the App Store Version Phased Releases resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-appstoreversions-_id_-appstoreversionphasedrelease"/>
    public async Task<ResourceResponse<AppStoreVersionPhasedRelease>> GetPhasedReleaseForAppStoreVersionAsync(
        string appStoreVersionId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<AppStoreVersionPhasedRelease>>(
                path: $"/v1/appStoreVersions/{appStoreVersionId}/appStoreVersionPhasedRelease",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads the ID of the phased release of an App Store version.
    /// </summary>
    /// <param name="appStoreVersionId">The opaque resource ID of the App Store version.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource ID of the phased release.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-appstoreversions-_id_-relationships-appstoreversionphasedrelease"/>
    public async Task<ResourceResponse<ResourceIdentifier>> GetPhasedReleaseIdForAppStoreVersionAsync(
        string appStoreVersionId,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<ResourceIdentifier>>(
                path: $"/v1/appStoreVersions/{appStoreVersionId}/relationships/appStoreVersionPhasedRelease",
                method: HttpMethod.Get,
                queryParameters: null,
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Turns on phased release for an App Store version, so that it reaches people with automatic
    /// updates over 7 days once it goes live.
    /// </summary>
    /// <remarks>
    /// Apple offers this for updates on iOS, macOS and tvOS, and not for the first version of an
    /// app. Turn it on while the version is <see cref="AppVersionState.PrepareForSubmission"/>,
    /// <see cref="AppVersionState.WaitingForReview"/>, <see cref="AppVersionState.InReview"/>,
    /// <see cref="AppVersionState.WaitingForExportCompliance"/>,
    /// <see cref="AppVersionState.PendingDeveloperRelease"/>,
    /// <see cref="AppVersionState.DeveloperRejected"/>, <see cref="AppVersionState.Rejected"/> or
    /// <see cref="AppVersionState.MetadataRejected"/>. Anyone can still download the version by
    /// hand from the first day.
    /// </remarks>
    /// <param name="request">The phased release to create, and the version it is for.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the App Store Version Phased Releases resource you created.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/post-v1-appstoreversionphasedreleases"/>
    public async Task<ResourceResponse<AppStoreVersionPhasedRelease>> CreateAppStoreVersionPhasedReleaseAsync(
        AppStoreVersionPhasedReleaseCreateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<AppStoreVersionPhasedRelease>>(
                path: "/v1/appStoreVersionPhasedReleases",
                method: HttpMethod.Post,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Pauses or resumes a phased release, or ends it early by releasing the version to everyone.
    /// </summary>
    /// <remarks>
    /// This works once the version is live, as <see cref="AppVersionState.ReadyForDistribution"/>.
    /// You can pause as often as you like, for up to 30 days in total. A resumed release goes on
    /// from the day it stopped on. Removing the app from sale ends the phased release, and that
    /// version can't have another.
    /// </remarks>
    /// <param name="appStoreVersionPhasedReleaseId">The opaque resource ID of the phased release.</param>
    /// <param name="request">The state to move the phased release to.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the updated App Store Version Phased Releases resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/patch-v1-appstoreversionphasedreleases-_id_"/>
    public async Task<ResourceResponse<AppStoreVersionPhasedRelease>> UpdateAppStoreVersionPhasedReleaseAsync(
        string appStoreVersionPhasedReleaseId,
        AppStoreVersionPhasedReleaseUpdateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<AppStoreVersionPhasedRelease>>(
                path: $"/v1/appStoreVersionPhasedReleases/{appStoreVersionPhasedReleaseId}",
                method: HttpMethod.Patch,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Cancels a phased release that hasn't started. To end one that has, change its state with
    /// <see cref="UpdateAppStoreVersionPhasedReleaseAsync"/>.
    /// </summary>
    /// <param name="appStoreVersionPhasedReleaseId">The opaque resource ID of the phased release.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task that completes once the App Store Connect API accepts the deletion.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/delete-v1-appstoreversionphasedreleases-_id_"/>
    public async Task DeleteAppStoreVersionPhasedReleaseAsync(
        string appStoreVersionPhasedReleaseId,
        CancellationToken cancellationToken = default)
    {
        await MakeRequestAsync<object>(
                path: $"/v1/appStoreVersionPhasedReleases/{appStoreVersionPhasedReleaseId}",
                method: HttpMethod.Delete,
                queryParameters: null,
                body: null,
                parseResponse: false,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Releases an approved App Store version to the App Store. The API can't cancel it.
    /// </summary>
    /// <remarks>
    /// The version has to be <see cref="AppVersionState.PendingDeveloperRelease"/>, which is where
    /// approval leaves one with a release type of <see cref="AppStoreVersionReleaseType.Manual"/>.
    /// One that is <see cref="AppStoreVersionReleaseType.Scheduled"/> waits there too until its
    /// date, so check the release type, or you could release it early. Every platform has its own
    /// version, so release each of them. A version can take up to 24 hours to appear. You can't
    /// push a pre-order live through the API, only on the App Store Connect website.
    /// </remarks>
    /// <param name="request">The version to release.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the App Store Version Release Requests resource you created.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/post-v1-appstoreversionreleaserequests"/>
    public async Task<ResourceResponse<AppStoreVersionReleaseRequest>> CreateAppStoreVersionReleaseRequestAsync(
        AppStoreVersionReleaseRequestCreateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<AppStoreVersionReleaseRequest>>(
                path: "/v1/appStoreVersionReleaseRequests",
                method: HttpMethod.Post,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }
}
