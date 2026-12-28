using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Enjna.AppStoreConnectApi.Models;

namespace Enjna.AppStoreConnectApi;

public partial class AppStoreConnectAPIClient
{
    /// <summary>
    /// Lists the achievements of a game. Narrow the list with <c>filter[archived]</c>,
    /// <c>filter[id]</c>, or <c>filter[referenceName]</c>.
    /// </summary>
    /// <param name="gameCenterDetailId">The opaque resource ID of the Game Center detail.</param>
    /// <param name="query">Optional query parameters such as filters, fields, includes, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a list of Game Center Achievements resources.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-gamecenterdetails-_id_-gamecenterachievementsv2"/>
    public async Task<ResourceListResponse<GameCenterAchievementV2>> ListAchievementsForGameCenterDetailAsync(
        string gameCenterDetailId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<GameCenterAchievementV2>>(
                path: $"/v1/gameCenterDetails/{gameCenterDetailId}/gameCenterAchievementsV2",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the IDs of the achievements of a game.
    /// </summary>
    /// <param name="gameCenterDetailId">The opaque resource ID of the Game Center detail.</param>
    /// <param name="query">Optional query parameters such as a paging limit.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource IDs of the achievements.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-gamecenterdetails-_id_-relationships-gamecenterachievementsv2"/>
    public async Task<ResourceListResponse<ResourceIdentifier>> ListAchievementIdsForGameCenterDetailAsync(
        string gameCenterDetailId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<ResourceIdentifier>>(
                path: $"/v1/gameCenterDetails/{gameCenterDetailId}/relationships/gameCenterAchievementsV2",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Replaces the achievements of a game with the ones you pass.
    /// </summary>
    /// <remarks>
    /// Apple doesn't say what happens to an achievement you leave out, so pass them all.
    /// </remarks>
    /// <param name="gameCenterDetailId">The opaque resource ID of the Game Center detail.</param>
    /// <param name="gameCenterAchievementIds">The opaque resource IDs of the achievements.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task that completes once the App Store Connect API accepts the change.</returns>
    /// <exception cref="ArgumentNullException">Thrown when the achievement IDs are <c>null</c>.</exception>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/patch-v1-gamecenterdetails-_id_-relationships-gamecenterachievementsv2"/>
    public async Task ReplaceAchievementsForGameCenterDetailAsync(
        string gameCenterDetailId,
        string[] gameCenterAchievementIds,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(gameCenterAchievementIds);

        await MakeRequestAsync<object>(
                path: $"/v1/gameCenterDetails/{gameCenterDetailId}/relationships/gameCenterAchievementsV2",
                method: HttpMethod.Patch,
                queryParameters: null,
                body: RelationshipDeclarationList.To("gameCenterAchievements", gameCenterAchievementIds),
                parseResponse: false,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the achievements that a group of games shares. Narrow the list with
    /// <c>filter[archived]</c>, <c>filter[id]</c>, or <c>filter[referenceName]</c>.
    /// </summary>
    /// <param name="gameCenterGroupId">The opaque resource ID of the Game Center group.</param>
    /// <param name="query">Optional query parameters such as filters, fields, includes, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a list of Game Center Achievements resources.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-gamecentergroups-_id_-gamecenterachievementsv2"/>
    public async Task<ResourceListResponse<GameCenterAchievementV2>> ListAchievementsForGameCenterGroupAsync(
        string gameCenterGroupId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<GameCenterAchievementV2>>(
                path: $"/v1/gameCenterGroups/{gameCenterGroupId}/gameCenterAchievementsV2",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the IDs of the achievements that a group of games shares.
    /// </summary>
    /// <param name="gameCenterGroupId">The opaque resource ID of the Game Center group.</param>
    /// <param name="query">Optional query parameters such as a paging limit.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource IDs of the achievements.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-gamecentergroups-_id_-relationships-gamecenterachievementsv2"/>
    public async Task<ResourceListResponse<ResourceIdentifier>> ListAchievementIdsForGameCenterGroupAsync(
        string gameCenterGroupId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<ResourceIdentifier>>(
                path: $"/v1/gameCenterGroups/{gameCenterGroupId}/relationships/gameCenterAchievementsV2",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Replaces the achievements that a group of games shares with the ones you pass.
    /// </summary>
    /// <remarks>
    /// Apple doesn't say what happens to an achievement you leave out, so pass them all.
    /// </remarks>
    /// <param name="gameCenterGroupId">The opaque resource ID of the Game Center group.</param>
    /// <param name="gameCenterAchievementIds">The opaque resource IDs of the achievements.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task that completes once the App Store Connect API accepts the change.</returns>
    /// <exception cref="ArgumentNullException">Thrown when the achievement IDs are <c>null</c>.</exception>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/patch-v1-gamecentergroups-_id_-relationships-gamecenterachievementsv2"/>
    public async Task ReplaceAchievementsForGameCenterGroupAsync(
        string gameCenterGroupId,
        string[] gameCenterAchievementIds,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(gameCenterAchievementIds);

        await MakeRequestAsync<object>(
                path: $"/v1/gameCenterGroups/{gameCenterGroupId}/relationships/gameCenterAchievementsV2",
                method: HttpMethod.Patch,
                queryParameters: null,
                body: RelationshipDeclarationList.To("gameCenterAchievements", gameCenterAchievementIds),
                parseResponse: false,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Creates a Game Center achievement for a game or a group of games, together with its first
    /// version.
    /// </summary>
    /// <param name="request">The achievement to create, its first version, and the game or group it belongs to.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the Game Center Achievements resource you created.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/post-v2-gamecenterachievements"/>
    public async Task<ResourceResponse<GameCenterAchievementV2>> CreateGameCenterAchievementAsync(
        GameCenterAchievementV2CreateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<GameCenterAchievementV2>>(
                path: "/v2/gameCenterAchievements",
                method: HttpMethod.Post,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads one Game Center achievement.
    /// </summary>
    /// <param name="gameCenterAchievementId">The opaque resource ID of the Game Center achievement.</param>
    /// <param name="query">Optional query parameters such as fields, includes, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the Game Center Achievements resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v2-gamecenterachievements-_id_"/>
    public async Task<ResourceResponse<GameCenterAchievementV2>> GetGameCenterAchievementAsync(
        string gameCenterAchievementId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<GameCenterAchievementV2>>(
                path: $"/v2/gameCenterAchievements/{gameCenterAchievementId}",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Changes a Game Center achievement. The name and images that players see are in its versions.
    /// </summary>
    /// <param name="gameCenterAchievementId">The opaque resource ID of the Game Center achievement.</param>
    /// <param name="request">The attributes to change.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the updated Game Center Achievements resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/patch-v2-gamecenterachievements-_id_"/>
    public async Task<ResourceResponse<GameCenterAchievementV2>> UpdateGameCenterAchievementAsync(
        string gameCenterAchievementId,
        GameCenterAchievementV2UpdateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<GameCenterAchievementV2>>(
                path: $"/v2/gameCenterAchievements/{gameCenterAchievementId}",
                method: HttpMethod.Patch,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Deletes a Game Center achievement. You can't remove one that has gone live for any version
    /// of your app.
    /// </summary>
    /// <param name="gameCenterAchievementId">The opaque resource ID of the Game Center achievement.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task that completes once the App Store Connect API accepts the deletion.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/delete-v2-gamecenterachievements-_id_"/>
    public async Task DeleteGameCenterAchievementAsync(
        string gameCenterAchievementId,
        CancellationToken cancellationToken = default)
    {
        await MakeRequestAsync<object>(
                path: $"/v2/gameCenterAchievements/{gameCenterAchievementId}",
                method: HttpMethod.Delete,
                queryParameters: null,
                body: null,
                parseResponse: false,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Links a Game Center achievement to an activity, in place of the one it has.
    /// </summary>
    /// <param name="gameCenterAchievementId">The opaque resource ID of the Game Center achievement.</param>
    /// <param name="gameCenterActivityId">The opaque resource ID of the activity.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task that completes once the App Store Connect API accepts the change.</returns>
    /// <exception cref="ArgumentNullException">Thrown when the activity ID is <c>null</c>.</exception>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/patch-v2-gamecenterachievements-_id_-relationships-activity"/>
    public async Task ReplaceActivityForGameCenterAchievementAsync(
        string gameCenterAchievementId,
        string gameCenterActivityId,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(gameCenterActivityId);

        await MakeRequestAsync<object>(
                path: $"/v2/gameCenterAchievements/{gameCenterAchievementId}/relationships/activity",
                method: HttpMethod.Patch,
                queryParameters: null,
                body: RelationshipDeclaration.To("gameCenterActivities", gameCenterActivityId),
                parseResponse: false,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the versions of a Game Center achievement.
    /// </summary>
    /// <param name="gameCenterAchievementId">The opaque resource ID of the Game Center achievement.</param>
    /// <param name="query">Optional query parameters such as fields, includes, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a list of Game Center Achievement Versions resources.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v2-gamecenterachievements-_id_-versions"/>
    public async Task<ResourceListResponse<GameCenterAchievementVersionV2>> ListVersionsForGameCenterAchievementAsync(
        string gameCenterAchievementId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<GameCenterAchievementVersionV2>>(
                path: $"/v2/gameCenterAchievements/{gameCenterAchievementId}/versions",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the IDs of the versions of a Game Center achievement.
    /// </summary>
    /// <param name="gameCenterAchievementId">The opaque resource ID of the Game Center achievement.</param>
    /// <param name="query">Optional query parameters such as a paging limit.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource IDs of the versions.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v2-gamecenterachievements-_id_-relationships-versions"/>
    public async Task<ResourceListResponse<ResourceIdentifier>> ListVersionIdsForGameCenterAchievementAsync(
        string gameCenterAchievementId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<ResourceIdentifier>>(
                path: $"/v2/gameCenterAchievements/{gameCenterAchievementId}/relationships/versions",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Creates a version of a Game Center achievement, to change what players see of it. Add
    /// localizations with <see cref="CreateGameCenterAchievementLocalizationAsync"/> and images
    /// with <see cref="CreateGameCenterAchievementImageAsync"/>, then have App Review look at the
    /// version by adding it to a review submission with
    /// <see cref="CreateReviewSubmissionItemAsync"/>.
    /// </summary>
    /// <param name="request">The version to create, and the achievement it belongs to.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the Game Center Achievement Versions resource you created.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/post-v2-gamecenterachievementversions"/>
    public async Task<ResourceResponse<GameCenterAchievementVersionV2>> CreateGameCenterAchievementVersionAsync(
        GameCenterAchievementVersionV2CreateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<GameCenterAchievementVersionV2>>(
                path: "/v2/gameCenterAchievementVersions",
                method: HttpMethod.Post,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads one version of a Game Center achievement, including where it sits in review.
    /// </summary>
    /// <param name="gameCenterAchievementVersionId">The opaque resource ID of the Game Center achievement version.</param>
    /// <param name="query">Optional query parameters such as fields, includes, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the Game Center Achievement Versions resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v2-gamecenterachievementversions-_id_"/>
    public async Task<ResourceResponse<GameCenterAchievementVersionV2>> GetGameCenterAchievementVersionAsync(
        string gameCenterAchievementVersionId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<GameCenterAchievementVersionV2>>(
                path: $"/v2/gameCenterAchievementVersions/{gameCenterAchievementVersionId}",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the localizations of a Game Center achievement version, one for each locale.
    /// </summary>
    /// <param name="gameCenterAchievementVersionId">The opaque resource ID of the Game Center achievement version.</param>
    /// <param name="query">Optional query parameters such as fields, includes, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a list of Game Center Achievement Localizations resources.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v2-gamecenterachievementversions-_id_-localizations"/>
    public async Task<ResourceListResponse<GameCenterAchievementLocalizationV2>> ListLocalizationsForGameCenterAchievementVersionAsync(
        string gameCenterAchievementVersionId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<GameCenterAchievementLocalizationV2>>(
                path: $"/v2/gameCenterAchievementVersions/{gameCenterAchievementVersionId}/localizations",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the IDs of the localizations of a Game Center achievement version.
    /// </summary>
    /// <param name="gameCenterAchievementVersionId">The opaque resource ID of the Game Center achievement version.</param>
    /// <param name="query">Optional query parameters such as a paging limit.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource IDs of the localizations.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v2-gamecenterachievementversions-_id_-relationships-localizations"/>
    public async Task<ResourceListResponse<ResourceIdentifier>> ListLocalizationIdsForGameCenterAchievementVersionAsync(
        string gameCenterAchievementVersionId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<ResourceIdentifier>>(
                path: $"/v2/gameCenterAchievementVersions/{gameCenterAchievementVersionId}/relationships/localizations",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Adds the name and descriptions players see for an achievement in one locale to a version of
    /// it.
    /// </summary>
    /// <param name="request">The localization to create, and the version it belongs to.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the Game Center Achievement Localizations resource you created.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/post-v2-gamecenterachievementlocalizations"/>
    public async Task<ResourceResponse<GameCenterAchievementLocalizationV2>> CreateGameCenterAchievementLocalizationAsync(
        GameCenterAchievementLocalizationV2CreateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<GameCenterAchievementLocalizationV2>>(
                path: "/v2/gameCenterAchievementLocalizations",
                method: HttpMethod.Post,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads the name and descriptions players see for an achievement in one locale.
    /// </summary>
    /// <param name="gameCenterAchievementLocalizationId">The opaque resource ID of the Game Center achievement localization.</param>
    /// <param name="query">Optional query parameters such as fields and includes.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the Game Center Achievement Localizations resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v2-gamecenterachievementlocalizations-_id_"/>
    public async Task<ResourceResponse<GameCenterAchievementLocalizationV2>> GetGameCenterAchievementLocalizationAsync(
        string gameCenterAchievementLocalizationId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<GameCenterAchievementLocalizationV2>>(
                path: $"/v2/gameCenterAchievementLocalizations/{gameCenterAchievementLocalizationId}",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Changes the name and descriptions players see for an achievement in one locale.
    /// </summary>
    /// <param name="gameCenterAchievementLocalizationId">The opaque resource ID of the Game Center achievement localization.</param>
    /// <param name="request">The changes to apply.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the updated Game Center Achievement Localizations resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/patch-v2-gamecenterachievementlocalizations-_id_"/>
    public async Task<ResourceResponse<GameCenterAchievementLocalizationV2>> UpdateGameCenterAchievementLocalizationAsync(
        string gameCenterAchievementLocalizationId,
        GameCenterAchievementLocalizationV2UpdateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<GameCenterAchievementLocalizationV2>>(
                path: $"/v2/gameCenterAchievementLocalizations/{gameCenterAchievementLocalizationId}",
                method: HttpMethod.Patch,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Deletes the name and descriptions players see for an achievement in one locale.
    /// </summary>
    /// <param name="gameCenterAchievementLocalizationId">The opaque resource ID of the Game Center achievement localization.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task that completes once the App Store Connect API accepts the deletion.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/delete-v2-gamecenterachievementlocalizations-_id_"/>
    public async Task DeleteGameCenterAchievementLocalizationAsync(
        string gameCenterAchievementLocalizationId,
        CancellationToken cancellationToken = default)
    {
        await MakeRequestAsync<object>(
                path: $"/v2/gameCenterAchievementLocalizations/{gameCenterAchievementLocalizationId}",
                method: HttpMethod.Delete,
                queryParameters: null,
                body: null,
                parseResponse: false,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads the image of a Game Center achievement localization.
    /// </summary>
    /// <param name="gameCenterAchievementLocalizationId">The opaque resource ID of the Game Center achievement localization.</param>
    /// <param name="query">Optional query parameters such as fields and includes.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the Game Center Achievement Images resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v2-gamecenterachievementlocalizations-_id_-image"/>
    public async Task<ResourceResponse<GameCenterAchievementImageV2>> GetImageForGameCenterAchievementLocalizationAsync(
        string gameCenterAchievementLocalizationId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<GameCenterAchievementImageV2>>(
                path: $"/v2/gameCenterAchievementLocalizations/{gameCenterAchievementLocalizationId}/image",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads the ID of the image of a Game Center achievement localization.
    /// </summary>
    /// <param name="gameCenterAchievementLocalizationId">The opaque resource ID of the Game Center achievement localization.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource ID of the image.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v2-gamecenterachievementlocalizations-_id_-relationships-image"/>
    public async Task<ResourceResponse<ResourceIdentifier>> GetImageIdForGameCenterAchievementLocalizationAsync(
        string gameCenterAchievementLocalizationId,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<ResourceIdentifier>>(
                path: $"/v2/gameCenterAchievementLocalizations/{gameCenterAchievementLocalizationId}/relationships/image",
                method: HttpMethod.Get,
                queryParameters: null,
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reserves the image players see for an achievement in one locale. The response carries the
    /// upload operations that say how to split the file and where to send each part. Send them with
    /// <see cref="UploadAssetAsync"/>, then commit the image with
    /// <see cref="UpdateGameCenterAchievementImageAsync"/>.
    /// </summary>
    /// <param name="request">The image to reserve, with its file name, its size, and the localization it belongs to.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the Game Center Achievement Images resource you created.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/post-v2-gamecenterachievementimages"/>
    public async Task<ResourceResponse<GameCenterAchievementImageV2>> CreateGameCenterAchievementImageAsync(
        GameCenterAchievementImageV2CreateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<GameCenterAchievementImageV2>>(
                path: "/v2/gameCenterAchievementImages",
                method: HttpMethod.Post,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads one Game Center achievement image, including how far its upload got.
    /// </summary>
    /// <param name="gameCenterAchievementImageId">The opaque resource ID of the Game Center achievement image.</param>
    /// <param name="query">Optional query parameters such as fields and includes.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the Game Center Achievement Images resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v2-gamecenterachievementimages-_id_"/>
    public async Task<ResourceResponse<GameCenterAchievementImageV2>> GetGameCenterAchievementImageAsync(
        string gameCenterAchievementImageId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<GameCenterAchievementImageV2>>(
                path: $"/v2/gameCenterAchievementImages/{gameCenterAchievementImageId}",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Commits a Game Center achievement image once you send every part of the file with
    /// <see cref="UploadAssetAsync"/>. The commit sets only <c>uploaded</c> and carries no
    /// checksum.
    /// </summary>
    /// <param name="gameCenterAchievementImageId">The opaque resource ID of the Game Center achievement image.</param>
    /// <param name="request">The upload result to record.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the updated Game Center Achievement Images resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/patch-v2-gamecenterachievementimages-_id_"/>
    public async Task<ResourceResponse<GameCenterAchievementImageV2>> UpdateGameCenterAchievementImageAsync(
        string gameCenterAchievementImageId,
        GameCenterAchievementImageV2UpdateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<GameCenterAchievementImageV2>>(
                path: $"/v2/gameCenterAchievementImages/{gameCenterAchievementImageId}",
                method: HttpMethod.Patch,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Deletes a Game Center achievement image, whether or not you finished uploading it.
    /// </summary>
    /// <param name="gameCenterAchievementImageId">The opaque resource ID of the Game Center achievement image.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task that completes once the App Store Connect API accepts the deletion.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/delete-v2-gamecenterachievementimages-_id_"/>
    public async Task DeleteGameCenterAchievementImageAsync(
        string gameCenterAchievementImageId,
        CancellationToken cancellationToken = default)
    {
        await MakeRequestAsync<object>(
                path: $"/v2/gameCenterAchievementImages/{gameCenterAchievementImageId}",
                method: HttpMethod.Delete,
                queryParameters: null,
                body: null,
                parseResponse: false,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Submits a player's progress on an achievement from your server. It overwrites the progress
    /// Game Center has for the player.
    /// </summary>
    /// <param name="request">The progress to submit, the player, and the achievement.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the Game Center Player Achievement Submissions resource you created.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/post-v1-gamecenterplayerachievementsubmissions"/>
    public async Task<ResourceResponse<GameCenterPlayerAchievementSubmission>> CreateGameCenterPlayerAchievementSubmissionAsync(
        GameCenterPlayerAchievementSubmissionCreateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<GameCenterPlayerAchievementSubmission>>(
                path: "/v1/gameCenterPlayerAchievementSubmissions",
                method: HttpMethod.Post,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }
}
