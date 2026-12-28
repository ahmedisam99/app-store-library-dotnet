using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Enjna.AppStoreConnectApi.Models;

namespace Enjna.AppStoreConnectApi;

public partial class AppStoreConnectAPIClient
{
    /// <summary>
    /// Reads the Game Center detail of an app, which its achievements, leaderboards, and other Game
    /// Center content belong to.
    /// </summary>
    /// <param name="appId">The opaque resource ID of the app.</param>
    /// <param name="query">Optional query parameters such as fields, includes, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the Game Center Details resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-apps-_id_-gamecenterdetail"/>
    public async Task<ResourceResponse<GameCenterDetail>> GetGameCenterDetailForAppAsync(
        string appId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<GameCenterDetail>>(
                path: $"/v1/apps/{appId}/gameCenterDetail",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads the ID of the Game Center detail of an app.
    /// </summary>
    /// <param name="appId">The opaque resource ID of the app.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource ID of the Game Center detail.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-apps-_id_-relationships-gamecenterdetail"/>
    public async Task<ResourceResponse<ResourceIdentifier>> GetGameCenterDetailIdForAppAsync(
        string appId,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<ResourceIdentifier>>(
                path: $"/v1/apps/{appId}/relationships/gameCenterDetail",
                method: HttpMethod.Get,
                queryParameters: null,
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Enables Game Center for an app, by creating its Game Center detail. Do this first:
    /// achievements, leaderboards, and the rest belong to the detail, or to a group it is in.
    /// </summary>
    /// <param name="request">The Game Center detail to create, and the app it belongs to.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the Game Center Details resource you created.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/post-v1-gamecenterdetails"/>
    public async Task<ResourceResponse<GameCenterDetail>> CreateGameCenterDetailAsync(
        GameCenterDetailCreateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<GameCenterDetail>>(
                path: "/v1/gameCenterDetails",
                method: HttpMethod.Post,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads one Game Center detail.
    /// </summary>
    /// <param name="gameCenterDetailId">The opaque resource ID of the Game Center detail.</param>
    /// <param name="query">Optional query parameters such as fields, includes, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the Game Center Details resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-gamecenterdetails-_id_"/>
    public async Task<ResourceResponse<GameCenterDetail>> GetGameCenterDetailAsync(
        string gameCenterDetailId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<GameCenterDetail>>(
                path: $"/v1/gameCenterDetails/{gameCenterDetailId}",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Changes which group a game shares its Game Center content with, and which leaderboards Game
    /// Center shows by default.
    /// </summary>
    /// <param name="gameCenterDetailId">The opaque resource ID of the Game Center detail.</param>
    /// <param name="request">The relationships to change.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the updated Game Center Details resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/patch-v1-gamecenterdetails-_id_"/>
    public async Task<ResourceResponse<GameCenterDetail>> UpdateGameCenterDetailAsync(
        string gameCenterDetailId,
        GameCenterDetailUpdateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<GameCenterDetail>>(
                path: $"/v1/gameCenterDetails/{gameCenterDetailId}",
                method: HttpMethod.Patch,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads the group a game shares its Game Center content with.
    /// </summary>
    /// <param name="gameCenterDetailId">The opaque resource ID of the Game Center detail.</param>
    /// <param name="query">Optional query parameters such as fields, includes, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the Game Center Groups resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-gamecenterdetails-_id_-gamecentergroup"/>
    public async Task<ResourceResponse<GameCenterGroup>> GetGroupForGameCenterDetailAsync(
        string gameCenterDetailId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<GameCenterGroup>>(
                path: $"/v1/gameCenterDetails/{gameCenterDetailId}/gameCenterGroup",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads the ID of the group a game shares its Game Center content with.
    /// </summary>
    /// <param name="gameCenterDetailId">The opaque resource ID of the Game Center detail.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource ID of the group.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-gamecenterdetails-_id_-relationships-gamecentergroup"/>
    public async Task<ResourceResponse<ResourceIdentifier>> GetGroupIdForGameCenterDetailAsync(
        string gameCenterDetailId,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<ResourceIdentifier>>(
                path: $"/v1/gameCenterDetails/{gameCenterDetailId}/relationships/gameCenterGroup",
                method: HttpMethod.Get,
                queryParameters: null,
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the versions of a game, and whether Game Center is enabled for each. Narrow the list
    /// with <c>filter[enabled]</c>.
    /// </summary>
    /// <param name="gameCenterDetailId">The opaque resource ID of the Game Center detail.</param>
    /// <param name="query">Optional query parameters such as filters, fields, includes, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a list of Game Center App Versions resources.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-gamecenterdetails-_id_-gamecenterappversions"/>
    public async Task<ResourceListResponse<GameCenterAppVersion>> ListAppVersionsForGameCenterDetailAsync(
        string gameCenterDetailId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<GameCenterAppVersion>>(
                path: $"/v1/gameCenterDetails/{gameCenterDetailId}/gameCenterAppVersions",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the IDs of the Game Center app versions of a game.
    /// </summary>
    /// <param name="gameCenterDetailId">The opaque resource ID of the Game Center detail.</param>
    /// <param name="query">Optional query parameters such as a paging limit.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource IDs of the Game Center app versions.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-gamecenterdetails-_id_-relationships-gamecenterappversions"/>
    public async Task<ResourceListResponse<ResourceIdentifier>> ListAppVersionIdsForGameCenterDetailAsync(
        string gameCenterDetailId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<ResourceIdentifier>>(
                path: $"/v1/gameCenterDetails/{gameCenterDetailId}/relationships/gameCenterAppVersions",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the players you block from playing a game.
    /// </summary>
    /// <param name="gameCenterDetailId">The opaque resource ID of the Game Center detail.</param>
    /// <param name="query">Optional query parameters such as fields and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a list of Game Center Detail Players resources.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-gamecenterdetails-_id_-blockedplayers"/>
    public async Task<ResourceListResponse<GameCenterDetailPlayer>> ListBlockedPlayersForGameCenterDetailAsync(
        string gameCenterDetailId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<GameCenterDetailPlayer>>(
                path: $"/v1/gameCenterDetails/{gameCenterDetailId}/blockedPlayers",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the IDs of the players you block from playing a game.
    /// </summary>
    /// <param name="gameCenterDetailId">The opaque resource ID of the Game Center detail.</param>
    /// <param name="query">Optional query parameters such as a paging limit.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource IDs of the players.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-gamecenterdetails-_id_-relationships-blockedplayers"/>
    public async Task<ResourceListResponse<ResourceIdentifier>> ListBlockedPlayerIdsForGameCenterDetailAsync(
        string gameCenterDetailId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<ResourceIdentifier>>(
                path: $"/v1/gameCenterDetails/{gameCenterDetailId}/relationships/blockedPlayers",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Blocks a player from playing a game, or lets them play it again.
    /// </summary>
    /// <param name="gamePlayerId">The opaque resource ID of the player. It is their game-scoped ID, which GameKit calls <c>gamePlayerID</c>.</param>
    /// <param name="request">Whether to block the player, and the game.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the updated Game Center Detail Players resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/patch-v1-gamecenterdetailplayers-_id_"/>
    public async Task<ResourceResponse<GameCenterDetailPlayer>> UpdateGameCenterDetailPlayerAsync(
        string gamePlayerId,
        GameCenterDetailPlayerUpdateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<GameCenterDetailPlayer>>(
                path: $"/v1/gameCenterDetailPlayers/{gamePlayerId}",
                method: HttpMethod.Patch,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Adds a version of a game to Game Center. Enable Game Center for it with
    /// <see cref="UpdateGameCenterAppVersionAsync"/>.
    /// </summary>
    /// <param name="request">The Game Center app version to create, and the App Store version it stands for.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the Game Center App Versions resource you created.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/post-v1-gamecenterappversions"/>
    public async Task<ResourceResponse<GameCenterAppVersion>> CreateGameCenterAppVersionAsync(
        GameCenterAppVersionCreateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<GameCenterAppVersion>>(
                path: "/v1/gameCenterAppVersions",
                method: HttpMethod.Post,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads whether Game Center is enabled for one version of a game.
    /// </summary>
    /// <param name="gameCenterAppVersionId">The opaque resource ID of the Game Center app version.</param>
    /// <param name="query">Optional query parameters such as fields, includes, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the Game Center App Versions resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-gamecenterappversions-_id_"/>
    public async Task<ResourceResponse<GameCenterAppVersion>> GetGameCenterAppVersionAsync(
        string gameCenterAppVersionId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<GameCenterAppVersion>>(
                path: $"/v1/gameCenterAppVersions/{gameCenterAppVersionId}",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Enables or disables Game Center for one version of a game.
    /// </summary>
    /// <param name="gameCenterAppVersionId">The opaque resource ID of the Game Center app version.</param>
    /// <param name="request">Whether Game Center is enabled.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the updated Game Center App Versions resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/patch-v1-gamecenterappversions-_id_"/>
    public async Task<ResourceResponse<GameCenterAppVersion>> UpdateGameCenterAppVersionAsync(
        string gameCenterAppVersionId,
        GameCenterAppVersionUpdateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<GameCenterAppVersion>>(
                path: $"/v1/gameCenterAppVersions/{gameCenterAppVersionId}",
                method: HttpMethod.Patch,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads the App Store version that a Game Center app version stands for.
    /// </summary>
    /// <param name="gameCenterAppVersionId">The opaque resource ID of the Game Center app version.</param>
    /// <param name="query">Optional query parameters such as fields, includes, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the App Store Versions resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-gamecenterappversions-_id_-appstoreversion"/>
    public async Task<ResourceResponse<AppStoreVersion>> GetAppStoreVersionForGameCenterAppVersionAsync(
        string gameCenterAppVersionId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<AppStoreVersion>>(
                path: $"/v1/gameCenterAppVersions/{gameCenterAppVersionId}/appStoreVersion",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads the ID of the App Store version that a Game Center app version stands for.
    /// </summary>
    /// <param name="gameCenterAppVersionId">The opaque resource ID of the Game Center app version.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource ID of the App Store version.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-gamecenterappversions-_id_-relationships-appstoreversion"/>
    public async Task<ResourceResponse<ResourceIdentifier>> GetAppStoreVersionIdForGameCenterAppVersionAsync(
        string gameCenterAppVersionId,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<ResourceIdentifier>>(
                path: $"/v1/gameCenterAppVersions/{gameCenterAppVersionId}/relationships/appStoreVersion",
                method: HttpMethod.Get,
                queryParameters: null,
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads whether Game Center is enabled for an App Store version.
    /// </summary>
    /// <param name="appStoreVersionId">The opaque resource ID of the App Store version.</param>
    /// <param name="query">Optional query parameters such as fields, includes, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the Game Center App Versions resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-appstoreversions-_id_-gamecenterappversion"/>
    public async Task<ResourceResponse<GameCenterAppVersion>> GetGameCenterAppVersionForAppStoreVersionAsync(
        string appStoreVersionId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<GameCenterAppVersion>>(
                path: $"/v1/appStoreVersions/{appStoreVersionId}/gameCenterAppVersion",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads the ID of the Game Center app version of an App Store version.
    /// </summary>
    /// <param name="appStoreVersionId">The opaque resource ID of the App Store version.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource ID of the Game Center app version.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-appstoreversions-_id_-relationships-gamecenterappversion"/>
    public async Task<ResourceResponse<ResourceIdentifier>> GetGameCenterAppVersionIdForAppStoreVersionAsync(
        string appStoreVersionId,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<ResourceIdentifier>>(
                path: $"/v1/appStoreVersions/{appStoreVersionId}/relationships/gameCenterAppVersion",
                method: HttpMethod.Get,
                queryParameters: null,
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the versions of a game that one version is compatible with. Narrow the list with
    /// <c>filter[enabled]</c>.
    /// </summary>
    /// <param name="gameCenterAppVersionId">The opaque resource ID of the Game Center app version.</param>
    /// <param name="query">Optional query parameters such as filters, fields, includes, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a list of Game Center App Versions resources.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-gamecenterappversions-_id_-compatibilityversions"/>
    public async Task<ResourceListResponse<GameCenterAppVersion>> ListCompatibilityVersionsForGameCenterAppVersionAsync(
        string gameCenterAppVersionId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<GameCenterAppVersion>>(
                path: $"/v1/gameCenterAppVersions/{gameCenterAppVersionId}/compatibilityVersions",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the IDs of the versions of a game that one version is compatible with.
    /// </summary>
    /// <param name="gameCenterAppVersionId">The opaque resource ID of the Game Center app version.</param>
    /// <param name="query">Optional query parameters such as a paging limit.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource IDs of the compatible Game Center app versions.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-gamecenterappversions-_id_-relationships-compatibilityversions"/>
    public async Task<ResourceListResponse<ResourceIdentifier>> ListCompatibilityVersionIdsForGameCenterAppVersionAsync(
        string gameCenterAppVersionId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<ResourceIdentifier>>(
                path: $"/v1/gameCenterAppVersions/{gameCenterAppVersionId}/relationships/compatibilityVersions",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Marks other versions of a game as compatible with one version.
    /// </summary>
    /// <param name="gameCenterAppVersionId">The opaque resource ID of the Game Center app version.</param>
    /// <param name="compatibilityVersionIds">The opaque resource IDs of the Game Center app versions to add.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task that completes once the App Store Connect API accepts the change.</returns>
    /// <exception cref="ArgumentNullException">Thrown when the compatibility version IDs are <c>null</c>.</exception>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/post-v1-gamecenterappversions-_id_-relationships-compatibilityversions"/>
    public async Task AddCompatibilityVersionsToGameCenterAppVersionAsync(
        string gameCenterAppVersionId,
        string[] compatibilityVersionIds,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(compatibilityVersionIds);

        await MakeRequestAsync<object>(
                path: $"/v1/gameCenterAppVersions/{gameCenterAppVersionId}/relationships/compatibilityVersions",
                method: HttpMethod.Post,
                queryParameters: null,
                body: RelationshipDeclarationList.To("gameCenterAppVersions", compatibilityVersionIds),
                parseResponse: false,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Marks other versions of a game as no longer compatible with one version.
    /// </summary>
    /// <param name="gameCenterAppVersionId">The opaque resource ID of the Game Center app version.</param>
    /// <param name="compatibilityVersionIds">The opaque resource IDs of the Game Center app versions to remove.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task that completes once the App Store Connect API accepts the change.</returns>
    /// <exception cref="ArgumentNullException">Thrown when the compatibility version IDs are <c>null</c>.</exception>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/delete-v1-gamecenterappversions-_id_-relationships-compatibilityversions"/>
    public async Task RemoveCompatibilityVersionsFromGameCenterAppVersionAsync(
        string gameCenterAppVersionId,
        string[] compatibilityVersionIds,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(compatibilityVersionIds);

        await MakeRequestAsync<object>(
                path: $"/v1/gameCenterAppVersions/{gameCenterAppVersionId}/relationships/compatibilityVersions",
                method: HttpMethod.Delete,
                queryParameters: null,
                body: RelationshipDeclarationList.To("gameCenterAppVersions", compatibilityVersionIds),
                parseResponse: false,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists your Game Center groups. Find the group of one game with
    /// <c>filter[gameCenterDetails]</c>.
    /// </summary>
    /// <param name="query">Optional query parameters such as filters, fields, includes, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a list of Game Center Groups resources.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-gamecentergroups"/>
    public async Task<ResourceListResponse<GameCenterGroup>> ListGameCenterGroupsAsync(
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<GameCenterGroup>>(
                path: "/v1/gameCenterGroups",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Creates a group that games can share achievements, leaderboards, and other Game Center
    /// content through. Add a game to it with <see cref="UpdateGameCenterDetailAsync"/>.
    /// </summary>
    /// <param name="request">The group to create.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the Game Center Groups resource you created.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/post-v1-gamecentergroups"/>
    public async Task<ResourceResponse<GameCenterGroup>> CreateGameCenterGroupAsync(
        GameCenterGroupCreateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<GameCenterGroup>>(
                path: "/v1/gameCenterGroups",
                method: HttpMethod.Post,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads one Game Center group.
    /// </summary>
    /// <param name="gameCenterGroupId">The opaque resource ID of the Game Center group.</param>
    /// <param name="query">Optional query parameters such as fields, includes, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the Game Center Groups resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-gamecentergroups-_id_"/>
    public async Task<ResourceResponse<GameCenterGroup>> GetGameCenterGroupAsync(
        string gameCenterGroupId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<GameCenterGroup>>(
                path: $"/v1/gameCenterGroups/{gameCenterGroupId}",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Renames a Game Center group.
    /// </summary>
    /// <param name="gameCenterGroupId">The opaque resource ID of the Game Center group.</param>
    /// <param name="request">The new name.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the updated Game Center Groups resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/patch-v1-gamecentergroups-_id_"/>
    public async Task<ResourceResponse<GameCenterGroup>> UpdateGameCenterGroupAsync(
        string gameCenterGroupId,
        GameCenterGroupUpdateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<GameCenterGroup>>(
                path: $"/v1/gameCenterGroups/{gameCenterGroupId}",
                method: HttpMethod.Patch,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Deletes a Game Center group.
    /// </summary>
    /// <param name="gameCenterGroupId">The opaque resource ID of the Game Center group.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task that completes once the App Store Connect API accepts the deletion.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/delete-v1-gamecentergroups-_id_"/>
    public async Task DeleteGameCenterGroupAsync(
        string gameCenterGroupId,
        CancellationToken cancellationToken = default)
    {
        await MakeRequestAsync<object>(
                path: $"/v1/gameCenterGroups/{gameCenterGroupId}",
                method: HttpMethod.Delete,
                queryParameters: null,
                body: null,
                parseResponse: false,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the Game Center details of the games in a group. Narrow the list to games with an
    /// enabled version with <c>filter[gameCenterAppVersions.enabled]</c>.
    /// </summary>
    /// <param name="gameCenterGroupId">The opaque resource ID of the Game Center group.</param>
    /// <param name="query">Optional query parameters such as filters, fields, includes, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a list of Game Center Details resources.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-gamecentergroups-_id_-gamecenterdetails"/>
    public async Task<ResourceListResponse<GameCenterDetail>> ListDetailsForGameCenterGroupAsync(
        string gameCenterGroupId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<GameCenterDetail>>(
                path: $"/v1/gameCenterGroups/{gameCenterGroupId}/gameCenterDetails",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the IDs of the Game Center details of the games in a group.
    /// </summary>
    /// <param name="gameCenterGroupId">The opaque resource ID of the Game Center group.</param>
    /// <param name="query">Optional query parameters such as a paging limit.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource IDs of the Game Center details.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-gamecentergroups-_id_-relationships-gamecenterdetails"/>
    public async Task<ResourceListResponse<ResourceIdentifier>> ListDetailIdsForGameCenterGroupAsync(
        string gameCenterGroupId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<ResourceIdentifier>>(
                path: $"/v1/gameCenterGroups/{gameCenterGroupId}/relationships/gameCenterDetails",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }
}
