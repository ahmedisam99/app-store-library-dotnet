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
    /// Lists the leaderboard sets of a game. Narrow the list with <c>filter[id]</c> or
    /// <c>filter[referenceName]</c>.
    /// </summary>
    /// <param name="gameCenterDetailId">The opaque resource ID of the Game Center detail.</param>
    /// <param name="query">Optional query parameters such as filters, fields, includes, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a list of Game Center Leaderboard Sets resources.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-gamecenterdetails-_id_-gamecenterleaderboardsetsv2"/>
    public async Task<ResourceListResponse<GameCenterLeaderboardSetV2>> ListLeaderboardSetsForGameCenterDetailAsync(
        string gameCenterDetailId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<GameCenterLeaderboardSetV2>>(
                path: $"/v1/gameCenterDetails/{gameCenterDetailId}/gameCenterLeaderboardSetsV2",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the IDs of the leaderboard sets of a game.
    /// </summary>
    /// <param name="gameCenterDetailId">The opaque resource ID of the Game Center detail.</param>
    /// <param name="query">Optional query parameters such as a paging limit.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource IDs of the leaderboard sets.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-gamecenterdetails-_id_-relationships-gamecenterleaderboardsetsv2"/>
    public async Task<ResourceListResponse<ResourceIdentifier>> ListLeaderboardSetIdsForGameCenterDetailAsync(
        string gameCenterDetailId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<ResourceIdentifier>>(
                path: $"/v1/gameCenterDetails/{gameCenterDetailId}/relationships/gameCenterLeaderboardSetsV2",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Replaces the leaderboard sets of a game with the ones you pass.
    /// </summary>
    /// <remarks>
    /// Apple doesn't say what happens to a leaderboard set you leave out, so pass them all.
    /// </remarks>
    /// <param name="gameCenterDetailId">The opaque resource ID of the Game Center detail.</param>
    /// <param name="gameCenterLeaderboardSetIds">The opaque resource IDs of the leaderboard sets.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task that completes once the App Store Connect API accepts the change.</returns>
    /// <exception cref="ArgumentNullException">Thrown when the leaderboard set IDs are <c>null</c>.</exception>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/patch-v1-gamecenterdetails-_id_-relationships-gamecenterleaderboardsetsv2"/>
    public async Task ReplaceLeaderboardSetsForGameCenterDetailAsync(
        string gameCenterDetailId,
        string[] gameCenterLeaderboardSetIds,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(gameCenterLeaderboardSetIds);

        await MakeRequestAsync<object>(
                path: $"/v1/gameCenterDetails/{gameCenterDetailId}/relationships/gameCenterLeaderboardSetsV2",
                method: HttpMethod.Patch,
                queryParameters: null,
                body: RelationshipDeclarationList.To("gameCenterLeaderboardSets", gameCenterLeaderboardSetIds),
                parseResponse: false,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the leaderboard sets that a group of games shares. Narrow the list with
    /// <c>filter[id]</c> or <c>filter[referenceName]</c>.
    /// </summary>
    /// <param name="gameCenterGroupId">The opaque resource ID of the Game Center group.</param>
    /// <param name="query">Optional query parameters such as filters, fields, includes, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a list of Game Center Leaderboard Sets resources.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-gamecentergroups-_id_-gamecenterleaderboardsetsv2"/>
    public async Task<ResourceListResponse<GameCenterLeaderboardSetV2>> ListLeaderboardSetsForGameCenterGroupAsync(
        string gameCenterGroupId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<GameCenterLeaderboardSetV2>>(
                path: $"/v1/gameCenterGroups/{gameCenterGroupId}/gameCenterLeaderboardSetsV2",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the IDs of the leaderboard sets that a group of games shares.
    /// </summary>
    /// <param name="gameCenterGroupId">The opaque resource ID of the Game Center group.</param>
    /// <param name="query">Optional query parameters such as a paging limit.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource IDs of the leaderboard sets.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-gamecentergroups-_id_-relationships-gamecenterleaderboardsetsv2"/>
    public async Task<ResourceListResponse<ResourceIdentifier>> ListLeaderboardSetIdsForGameCenterGroupAsync(
        string gameCenterGroupId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<ResourceIdentifier>>(
                path: $"/v1/gameCenterGroups/{gameCenterGroupId}/relationships/gameCenterLeaderboardSetsV2",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Replaces the leaderboard sets that a group of games shares with the ones you pass.
    /// </summary>
    /// <remarks>
    /// Apple doesn't say what happens to a leaderboard set you leave out, so pass them all.
    /// </remarks>
    /// <param name="gameCenterGroupId">The opaque resource ID of the Game Center group.</param>
    /// <param name="gameCenterLeaderboardSetIds">The opaque resource IDs of the leaderboard sets.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task that completes once the App Store Connect API accepts the change.</returns>
    /// <exception cref="ArgumentNullException">Thrown when the leaderboard set IDs are <c>null</c>.</exception>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/patch-v1-gamecentergroups-_id_-relationships-gamecenterleaderboardsetsv2"/>
    public async Task ReplaceLeaderboardSetsForGameCenterGroupAsync(
        string gameCenterGroupId,
        string[] gameCenterLeaderboardSetIds,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(gameCenterLeaderboardSetIds);

        await MakeRequestAsync<object>(
                path: $"/v1/gameCenterGroups/{gameCenterGroupId}/relationships/gameCenterLeaderboardSetsV2",
                method: HttpMethod.Patch,
                queryParameters: null,
                body: RelationshipDeclarationList.To("gameCenterLeaderboardSets", gameCenterLeaderboardSetIds),
                parseResponse: false,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Creates a Game Center leaderboard set for a game or a group of games, together with its
    /// first version. You need at least one leaderboard first.
    /// </summary>
    /// <param name="request">The leaderboard set to create, its first version, and its game, group, or leaderboards.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the Game Center Leaderboard Sets resource you created.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/post-v2-gamecenterleaderboardsets"/>
    public async Task<ResourceResponse<GameCenterLeaderboardSetV2>> CreateGameCenterLeaderboardSetAsync(
        GameCenterLeaderboardSetV2CreateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<GameCenterLeaderboardSetV2>>(
                path: "/v2/gameCenterLeaderboardSets",
                method: HttpMethod.Post,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads one Game Center leaderboard set.
    /// </summary>
    /// <param name="gameCenterLeaderboardSetId">The opaque resource ID of the Game Center leaderboard set.</param>
    /// <param name="query">Optional query parameters such as fields, includes, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the Game Center Leaderboard Sets resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v2-gamecenterleaderboardsets-_id_"/>
    public async Task<ResourceResponse<GameCenterLeaderboardSetV2>> GetGameCenterLeaderboardSetAsync(
        string gameCenterLeaderboardSetId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<GameCenterLeaderboardSetV2>>(
                path: $"/v2/gameCenterLeaderboardSets/{gameCenterLeaderboardSetId}",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Renames a Game Center leaderboard set in App Store Connect. The name and images that players
    /// see are in its versions.
    /// </summary>
    /// <param name="gameCenterLeaderboardSetId">The opaque resource ID of the Game Center leaderboard set.</param>
    /// <param name="request">The new name.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the updated Game Center Leaderboard Sets resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/patch-v2-gamecenterleaderboardsets-_id_"/>
    public async Task<ResourceResponse<GameCenterLeaderboardSetV2>> UpdateGameCenterLeaderboardSetAsync(
        string gameCenterLeaderboardSetId,
        GameCenterLeaderboardSetV2UpdateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<GameCenterLeaderboardSetV2>>(
                path: $"/v2/gameCenterLeaderboardSets/{gameCenterLeaderboardSetId}",
                method: HttpMethod.Patch,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Deletes a Game Center leaderboard set.
    /// </summary>
    /// <param name="gameCenterLeaderboardSetId">The opaque resource ID of the Game Center leaderboard set.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task that completes once the App Store Connect API accepts the deletion.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/delete-v2-gamecenterleaderboardsets-_id_"/>
    public async Task DeleteGameCenterLeaderboardSetAsync(
        string gameCenterLeaderboardSetId,
        CancellationToken cancellationToken = default)
    {
        await MakeRequestAsync<object>(
                path: $"/v2/gameCenterLeaderboardSets/{gameCenterLeaderboardSetId}",
                method: HttpMethod.Delete,
                queryParameters: null,
                body: null,
                parseResponse: false,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the leaderboards in a set. Narrow the list with <c>filter[archived]</c>,
    /// <c>filter[id]</c>, or <c>filter[referenceName]</c>.
    /// </summary>
    /// <param name="gameCenterLeaderboardSetId">The opaque resource ID of the Game Center leaderboard set.</param>
    /// <param name="query">Optional query parameters such as filters, fields, includes, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a list of Game Center Leaderboards resources.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v2-gamecenterleaderboardsets-_id_-gamecenterleaderboards"/>
    public async Task<ResourceListResponse<GameCenterLeaderboardV2>> ListLeaderboardsForGameCenterLeaderboardSetAsync(
        string gameCenterLeaderboardSetId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<GameCenterLeaderboardV2>>(
                path: $"/v2/gameCenterLeaderboardSets/{gameCenterLeaderboardSetId}/gameCenterLeaderboards",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the IDs of the leaderboards in a set.
    /// </summary>
    /// <param name="gameCenterLeaderboardSetId">The opaque resource ID of the Game Center leaderboard set.</param>
    /// <param name="query">Optional query parameters such as a paging limit.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource IDs of the leaderboards.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v2-gamecenterleaderboardsets-_id_-relationships-gamecenterleaderboards"/>
    public async Task<ResourceListResponse<ResourceIdentifier>> ListLeaderboardIdsForGameCenterLeaderboardSetAsync(
        string gameCenterLeaderboardSetId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<ResourceIdentifier>>(
                path: $"/v2/gameCenterLeaderboardSets/{gameCenterLeaderboardSetId}/relationships/gameCenterLeaderboards",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Adds leaderboards to a set.
    /// </summary>
    /// <remarks>
    /// If the set belongs to a group, the leaderboards have to be in the same group.
    /// </remarks>
    /// <param name="gameCenterLeaderboardSetId">The opaque resource ID of the Game Center leaderboard set.</param>
    /// <param name="gameCenterLeaderboardIds">The opaque resource IDs of the leaderboards to add.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task that completes once the App Store Connect API accepts the change.</returns>
    /// <exception cref="ArgumentNullException">Thrown when the leaderboard IDs are <c>null</c>.</exception>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/post-v2-gamecenterleaderboardsets-_id_-relationships-gamecenterleaderboards"/>
    public async Task AddLeaderboardsToGameCenterLeaderboardSetAsync(
        string gameCenterLeaderboardSetId,
        string[] gameCenterLeaderboardIds,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(gameCenterLeaderboardIds);

        await MakeRequestAsync<object>(
                path: $"/v2/gameCenterLeaderboardSets/{gameCenterLeaderboardSetId}/relationships/gameCenterLeaderboards",
                method: HttpMethod.Post,
                queryParameters: null,
                body: RelationshipDeclarationList.To("gameCenterLeaderboards", gameCenterLeaderboardIds),
                parseResponse: false,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Replaces the leaderboards in a set with the ones you pass, in the order you pass them.
    /// </summary>
    /// <remarks>
    /// Apple says that version 1 of this endpoint edits the positions of the leaderboards, and
    /// doesn't say what happens to one you leave out, so pass them all.
    /// </remarks>
    /// <param name="gameCenterLeaderboardSetId">The opaque resource ID of the Game Center leaderboard set.</param>
    /// <param name="gameCenterLeaderboardIds">The opaque resource IDs of the leaderboards, in the order they appear in the set.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task that completes once the App Store Connect API accepts the change.</returns>
    /// <exception cref="ArgumentNullException">Thrown when the leaderboard IDs are <c>null</c>.</exception>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/patch-v2-gamecenterleaderboardsets-_id_-relationships-gamecenterleaderboards"/>
    public async Task ReplaceLeaderboardsForGameCenterLeaderboardSetAsync(
        string gameCenterLeaderboardSetId,
        string[] gameCenterLeaderboardIds,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(gameCenterLeaderboardIds);

        await MakeRequestAsync<object>(
                path: $"/v2/gameCenterLeaderboardSets/{gameCenterLeaderboardSetId}/relationships/gameCenterLeaderboards",
                method: HttpMethod.Patch,
                queryParameters: null,
                body: RelationshipDeclarationList.To("gameCenterLeaderboards", gameCenterLeaderboardIds),
                parseResponse: false,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Removes leaderboards from a set. It doesn't delete the leaderboards.
    /// </summary>
    /// <remarks>
    /// Apple's page for this endpoint says it deletes the leaderboard set, but the request takes
    /// leaderboards, and version 1 of the endpoint removes them from the set.
    /// </remarks>
    /// <param name="gameCenterLeaderboardSetId">The opaque resource ID of the Game Center leaderboard set.</param>
    /// <param name="gameCenterLeaderboardIds">The opaque resource IDs of the leaderboards to remove.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task that completes once the App Store Connect API accepts the change.</returns>
    /// <exception cref="ArgumentNullException">Thrown when the leaderboard IDs are <c>null</c>.</exception>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/delete-v2-gamecenterleaderboardsets-_id_-relationships-gamecenterleaderboards"/>
    public async Task RemoveLeaderboardsFromGameCenterLeaderboardSetAsync(
        string gameCenterLeaderboardSetId,
        string[] gameCenterLeaderboardIds,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(gameCenterLeaderboardIds);

        await MakeRequestAsync<object>(
                path: $"/v2/gameCenterLeaderboardSets/{gameCenterLeaderboardSetId}/relationships/gameCenterLeaderboards",
                method: HttpMethod.Delete,
                queryParameters: null,
                body: RelationshipDeclarationList.To("gameCenterLeaderboards", gameCenterLeaderboardIds),
                parseResponse: false,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the versions of a Game Center leaderboard set.
    /// </summary>
    /// <param name="gameCenterLeaderboardSetId">The opaque resource ID of the Game Center leaderboard set.</param>
    /// <param name="query">Optional query parameters such as fields, includes, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a list of Game Center Leaderboard Set Versions resources.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v2-gamecenterleaderboardsets-_id_-versions"/>
    public async Task<ResourceListResponse<GameCenterLeaderboardSetVersionV2>> ListVersionsForGameCenterLeaderboardSetAsync(
        string gameCenterLeaderboardSetId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<GameCenterLeaderboardSetVersionV2>>(
                path: $"/v2/gameCenterLeaderboardSets/{gameCenterLeaderboardSetId}/versions",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the IDs of the versions of a Game Center leaderboard set.
    /// </summary>
    /// <param name="gameCenterLeaderboardSetId">The opaque resource ID of the Game Center leaderboard set.</param>
    /// <param name="query">Optional query parameters such as a paging limit.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource IDs of the versions.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v2-gamecenterleaderboardsets-_id_-relationships-versions"/>
    public async Task<ResourceListResponse<ResourceIdentifier>> ListVersionIdsForGameCenterLeaderboardSetAsync(
        string gameCenterLeaderboardSetId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<ResourceIdentifier>>(
                path: $"/v2/gameCenterLeaderboardSets/{gameCenterLeaderboardSetId}/relationships/versions",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Creates a version of a Game Center leaderboard set, to change what players see of it. Add
    /// localizations with <see cref="CreateGameCenterLeaderboardSetLocalizationAsync"/> and images
    /// with <see cref="CreateGameCenterLeaderboardSetImageAsync"/>, then have App Review look at
    /// the version by adding it to a review submission with
    /// <see cref="CreateReviewSubmissionItemAsync"/>.
    /// </summary>
    /// <param name="request">The version to create, and the leaderboard set it belongs to.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the Game Center Leaderboard Set Versions resource you created.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/post-v2-gamecenterleaderboardsetversions"/>
    public async Task<ResourceResponse<GameCenterLeaderboardSetVersionV2>> CreateGameCenterLeaderboardSetVersionAsync(
        GameCenterLeaderboardSetVersionV2CreateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<GameCenterLeaderboardSetVersionV2>>(
                path: "/v2/gameCenterLeaderboardSetVersions",
                method: HttpMethod.Post,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads one version of a Game Center leaderboard set, including where it sits in review.
    /// </summary>
    /// <param name="gameCenterLeaderboardSetVersionId">The opaque resource ID of the Game Center leaderboard set version.</param>
    /// <param name="query">Optional query parameters such as fields, includes, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the Game Center Leaderboard Set Versions resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v2-gamecenterleaderboardsetversions-_id_"/>
    public async Task<ResourceResponse<GameCenterLeaderboardSetVersionV2>> GetGameCenterLeaderboardSetVersionAsync(
        string gameCenterLeaderboardSetVersionId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<GameCenterLeaderboardSetVersionV2>>(
                path: $"/v2/gameCenterLeaderboardSetVersions/{gameCenterLeaderboardSetVersionId}",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the localizations of a Game Center leaderboard set version, one for each locale.
    /// </summary>
    /// <param name="gameCenterLeaderboardSetVersionId">The opaque resource ID of the Game Center leaderboard set version.</param>
    /// <param name="query">Optional query parameters such as fields, includes, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a list of Game Center Leaderboard Set Localizations resources.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v2-gamecenterleaderboardsetversions-_id_-localizations"/>
    public async Task<ResourceListResponse<GameCenterLeaderboardSetLocalizationV2>> ListLocalizationsForGameCenterLeaderboardSetVersionAsync(
        string gameCenterLeaderboardSetVersionId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<GameCenterLeaderboardSetLocalizationV2>>(
                path: $"/v2/gameCenterLeaderboardSetVersions/{gameCenterLeaderboardSetVersionId}/localizations",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the IDs of the localizations of a Game Center leaderboard set version.
    /// </summary>
    /// <param name="gameCenterLeaderboardSetVersionId">The opaque resource ID of the Game Center leaderboard set version.</param>
    /// <param name="query">Optional query parameters such as a paging limit.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource IDs of the localizations.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v2-gamecenterleaderboardsetversions-_id_-relationships-localizations"/>
    public async Task<ResourceListResponse<ResourceIdentifier>> ListLocalizationIdsForGameCenterLeaderboardSetVersionAsync(
        string gameCenterLeaderboardSetVersionId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<ResourceIdentifier>>(
                path: $"/v2/gameCenterLeaderboardSetVersions/{gameCenterLeaderboardSetVersionId}/relationships/localizations",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Adds the name players see for a leaderboard set in one locale to a version of it.
    /// </summary>
    /// <param name="request">The localization to create, and the version it belongs to.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the Game Center Leaderboard Set Localizations resource you created.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/post-v2-gamecenterleaderboardsetlocalizations"/>
    public async Task<ResourceResponse<GameCenterLeaderboardSetLocalizationV2>> CreateGameCenterLeaderboardSetLocalizationAsync(
        GameCenterLeaderboardSetLocalizationV2CreateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<GameCenterLeaderboardSetLocalizationV2>>(
                path: "/v2/gameCenterLeaderboardSetLocalizations",
                method: HttpMethod.Post,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads the name players see for a leaderboard set in one locale.
    /// </summary>
    /// <param name="gameCenterLeaderboardSetLocalizationId">The opaque resource ID of the Game Center leaderboard set localization.</param>
    /// <param name="query">Optional query parameters such as fields and includes.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the Game Center Leaderboard Set Localizations resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v2-gamecenterleaderboardsetlocalizations-_id_"/>
    public async Task<ResourceResponse<GameCenterLeaderboardSetLocalizationV2>> GetGameCenterLeaderboardSetLocalizationAsync(
        string gameCenterLeaderboardSetLocalizationId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<GameCenterLeaderboardSetLocalizationV2>>(
                path: $"/v2/gameCenterLeaderboardSetLocalizations/{gameCenterLeaderboardSetLocalizationId}",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Changes the name players see for a leaderboard set in one locale.
    /// </summary>
    /// <param name="gameCenterLeaderboardSetLocalizationId">The opaque resource ID of the Game Center leaderboard set localization.</param>
    /// <param name="request">The changes to apply.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the updated Game Center Leaderboard Set Localizations resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/patch-v2-gamecenterleaderboardsetlocalizations-_id_"/>
    public async Task<ResourceResponse<GameCenterLeaderboardSetLocalizationV2>> UpdateGameCenterLeaderboardSetLocalizationAsync(
        string gameCenterLeaderboardSetLocalizationId,
        GameCenterLeaderboardSetLocalizationV2UpdateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<GameCenterLeaderboardSetLocalizationV2>>(
                path: $"/v2/gameCenterLeaderboardSetLocalizations/{gameCenterLeaderboardSetLocalizationId}",
                method: HttpMethod.Patch,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Deletes the name players see for a leaderboard set in one locale.
    /// </summary>
    /// <param name="gameCenterLeaderboardSetLocalizationId">The opaque resource ID of the Game Center leaderboard set localization.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task that completes once the App Store Connect API accepts the deletion.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/delete-v2-gamecenterleaderboardsetlocalizations-_id_"/>
    public async Task DeleteGameCenterLeaderboardSetLocalizationAsync(
        string gameCenterLeaderboardSetLocalizationId,
        CancellationToken cancellationToken = default)
    {
        await MakeRequestAsync<object>(
                path: $"/v2/gameCenterLeaderboardSetLocalizations/{gameCenterLeaderboardSetLocalizationId}",
                method: HttpMethod.Delete,
                queryParameters: null,
                body: null,
                parseResponse: false,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads the image of a Game Center leaderboard set localization.
    /// </summary>
    /// <param name="gameCenterLeaderboardSetLocalizationId">The opaque resource ID of the Game Center leaderboard set localization.</param>
    /// <param name="query">Optional query parameters such as fields and includes.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the Game Center Leaderboard Set Images resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v2-gamecenterleaderboardsetlocalizations-_id_-image"/>
    public async Task<ResourceResponse<GameCenterLeaderboardSetImageV2>> GetImageForGameCenterLeaderboardSetLocalizationAsync(
        string gameCenterLeaderboardSetLocalizationId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<GameCenterLeaderboardSetImageV2>>(
                path: $"/v2/gameCenterLeaderboardSetLocalizations/{gameCenterLeaderboardSetLocalizationId}/image",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads the ID of the image of a Game Center leaderboard set localization.
    /// </summary>
    /// <param name="gameCenterLeaderboardSetLocalizationId">The opaque resource ID of the Game Center leaderboard set localization.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource ID of the image.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v2-gamecenterleaderboardsetlocalizations-_id_-relationships-image"/>
    public async Task<ResourceResponse<ResourceIdentifier>> GetImageIdForGameCenterLeaderboardSetLocalizationAsync(
        string gameCenterLeaderboardSetLocalizationId,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<ResourceIdentifier>>(
                path: $"/v2/gameCenterLeaderboardSetLocalizations/{gameCenterLeaderboardSetLocalizationId}/relationships/image",
                method: HttpMethod.Get,
                queryParameters: null,
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reserves the image players see for a leaderboard set in one locale. The response carries the
    /// upload operations that say how to split the file and where to send each part. Send them with
    /// <see cref="UploadAssetAsync"/>, then commit the image with
    /// <see cref="UpdateGameCenterLeaderboardSetImageAsync"/>.
    /// </summary>
    /// <param name="request">The image to reserve, with its file name, its size, and the localization it belongs to.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the Game Center Leaderboard Set Images resource you created.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/post-v2-gamecenterleaderboardsetimages"/>
    public async Task<ResourceResponse<GameCenterLeaderboardSetImageV2>> CreateGameCenterLeaderboardSetImageAsync(
        GameCenterLeaderboardSetImageV2CreateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<GameCenterLeaderboardSetImageV2>>(
                path: "/v2/gameCenterLeaderboardSetImages",
                method: HttpMethod.Post,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads one Game Center leaderboard set image, including how far its upload got.
    /// </summary>
    /// <param name="gameCenterLeaderboardSetImageId">The opaque resource ID of the Game Center leaderboard set image.</param>
    /// <param name="query">Optional query parameters such as fields and includes.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the Game Center Leaderboard Set Images resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v2-gamecenterleaderboardsetimages-_id_"/>
    public async Task<ResourceResponse<GameCenterLeaderboardSetImageV2>> GetGameCenterLeaderboardSetImageAsync(
        string gameCenterLeaderboardSetImageId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<GameCenterLeaderboardSetImageV2>>(
                path: $"/v2/gameCenterLeaderboardSetImages/{gameCenterLeaderboardSetImageId}",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Commits a Game Center leaderboard set image once you send every part of the file with
    /// <see cref="UploadAssetAsync"/>. The commit sets only <c>uploaded</c> and carries no
    /// checksum.
    /// </summary>
    /// <param name="gameCenterLeaderboardSetImageId">The opaque resource ID of the Game Center leaderboard set image.</param>
    /// <param name="request">The upload result to record.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the updated Game Center Leaderboard Set Images resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/patch-v2-gamecenterleaderboardsetimages-_id_"/>
    public async Task<ResourceResponse<GameCenterLeaderboardSetImageV2>> UpdateGameCenterLeaderboardSetImageAsync(
        string gameCenterLeaderboardSetImageId,
        GameCenterLeaderboardSetImageV2UpdateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<GameCenterLeaderboardSetImageV2>>(
                path: $"/v2/gameCenterLeaderboardSetImages/{gameCenterLeaderboardSetImageId}",
                method: HttpMethod.Patch,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Deletes a Game Center leaderboard set image, whether or not you finished uploading it.
    /// </summary>
    /// <param name="gameCenterLeaderboardSetImageId">The opaque resource ID of the Game Center leaderboard set image.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task that completes once the App Store Connect API accepts the deletion.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/delete-v2-gamecenterleaderboardsetimages-_id_"/>
    public async Task DeleteGameCenterLeaderboardSetImageAsync(
        string gameCenterLeaderboardSetImageId,
        CancellationToken cancellationToken = default)
    {
        await MakeRequestAsync<object>(
                path: $"/v2/gameCenterLeaderboardSetImages/{gameCenterLeaderboardSetImageId}",
                method: HttpMethod.Delete,
                queryParameters: null,
                body: null,
                parseResponse: false,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the names players see for one leaderboard when it appears in one leaderboard set, one
    /// for each locale.
    /// </summary>
    /// <remarks>
    /// This endpoint is still version 1, so the fields you can ask for on the leaderboard and the set
    /// are Apple's version 1 fields.
    /// </remarks>
    /// <param name="gameCenterLeaderboardSetId">The opaque resource ID of the leaderboard set. It goes out as <c>filter[gameCenterLeaderboardSet]</c>, which the endpoint requires.</param>
    /// <param name="gameCenterLeaderboardId">The opaque resource ID of the leaderboard. It goes out as <c>filter[gameCenterLeaderboard]</c>, which the endpoint requires.</param>
    /// <param name="query">Optional query parameters such as fields, includes, and paging limits. Leave <c>filter[gameCenterLeaderboardSet]</c> and <c>filter[gameCenterLeaderboard]</c> out, because <paramref name="gameCenterLeaderboardSetId"/> and <paramref name="gameCenterLeaderboardId"/> supply them.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a list of Game Center Leaderboard Set Member Localizations resources.</returns>
    /// <exception cref="ArgumentException">Thrown when the query already sets <c>filter[gameCenterLeaderboardSet]</c> or <c>filter[gameCenterLeaderboard]</c> to something other than <paramref name="gameCenterLeaderboardSetId"/> or <paramref name="gameCenterLeaderboardId"/>.</exception>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-gamecenterleaderboardsetmemberlocalizations"/>
    public async Task<ResourceListResponse<GameCenterLeaderboardSetMemberLocalization>> ListGameCenterLeaderboardSetMemberLocalizationsAsync(
        string gameCenterLeaderboardSetId,
        string gameCenterLeaderboardId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        var queryParameters = query?.ToQueryParameters() ?? new Dictionary<string, string[]>(StringComparer.Ordinal);
        SetRequiredFilter(queryParameters, "filter[gameCenterLeaderboardSet]", gameCenterLeaderboardSetId, nameof(query));
        SetRequiredFilter(queryParameters, "filter[gameCenterLeaderboard]", gameCenterLeaderboardId, nameof(query));

        return await MakeRequestAsync<ResourceListResponse<GameCenterLeaderboardSetMemberLocalization>>(
                path: "/v1/gameCenterLeaderboardSetMemberLocalizations",
                method: HttpMethod.Get,
                queryParameters: queryParameters,
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Deletes the name players see in one locale for a leaderboard when it appears in a
    /// leaderboard set.
    /// </summary>
    /// <param name="gameCenterLeaderboardSetMemberLocalizationId">The opaque resource ID of the Game Center leaderboard set member localization.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task that completes once the App Store Connect API accepts the deletion.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/delete-v1-gamecenterleaderboardsetmemberlocalizations-_id_"/>
    public async Task DeleteGameCenterLeaderboardSetMemberLocalizationAsync(
        string gameCenterLeaderboardSetMemberLocalizationId,
        CancellationToken cancellationToken = default)
    {
        await MakeRequestAsync<object>(
                path: $"/v1/gameCenterLeaderboardSetMemberLocalizations/{gameCenterLeaderboardSetMemberLocalizationId}",
                method: HttpMethod.Delete,
                queryParameters: null,
                body: null,
                parseResponse: false,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }
}
