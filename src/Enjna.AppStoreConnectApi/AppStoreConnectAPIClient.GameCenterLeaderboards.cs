using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Enjna.AppStoreConnectApi.Models;

namespace Enjna.AppStoreConnectApi;

public partial class AppStoreConnectAPIClient
{
    /// <summary>
    /// Lists the leaderboards of a game. Narrow the list with <c>filter[archived]</c>,
    /// <c>filter[id]</c>, or <c>filter[referenceName]</c>.
    /// </summary>
    /// <param name="gameCenterDetailId">The opaque resource ID of the Game Center detail.</param>
    /// <param name="query">Optional query parameters such as filters, fields, includes, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a list of Game Center Leaderboards resources.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-gamecenterdetails-_id_-gamecenterleaderboardsv2"/>
    public async Task<ResourceListResponse<GameCenterLeaderboardV2>> ListLeaderboardsForGameCenterDetailAsync(
        string gameCenterDetailId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<GameCenterLeaderboardV2>>(
                path: $"/v1/gameCenterDetails/{gameCenterDetailId}/gameCenterLeaderboardsV2",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the IDs of the leaderboards of a game.
    /// </summary>
    /// <param name="gameCenterDetailId">The opaque resource ID of the Game Center detail.</param>
    /// <param name="query">Optional query parameters such as a paging limit.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource IDs of the leaderboards.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-gamecenterdetails-_id_-relationships-gamecenterleaderboardsv2"/>
    public async Task<ResourceListResponse<ResourceIdentifier>> ListLeaderboardIdsForGameCenterDetailAsync(
        string gameCenterDetailId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<ResourceIdentifier>>(
                path: $"/v1/gameCenterDetails/{gameCenterDetailId}/relationships/gameCenterLeaderboardsV2",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Replaces the leaderboards of a game with the ones you pass.
    /// </summary>
    /// <remarks>
    /// Apple doesn't say what happens to a leaderboard you leave out, so pass them all.
    /// </remarks>
    /// <param name="gameCenterDetailId">The opaque resource ID of the Game Center detail.</param>
    /// <param name="gameCenterLeaderboardIds">The opaque resource IDs of the leaderboards.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task that completes once the App Store Connect API accepts the change.</returns>
    /// <exception cref="ArgumentNullException">Thrown when the leaderboard IDs are <c>null</c>.</exception>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/patch-v1-gamecenterdetails-_id_-relationships-gamecenterleaderboardsv2"/>
    public async Task ReplaceLeaderboardsForGameCenterDetailAsync(
        string gameCenterDetailId,
        string[] gameCenterLeaderboardIds,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(gameCenterLeaderboardIds);

        await MakeRequestAsync<object>(
                path: $"/v1/gameCenterDetails/{gameCenterDetailId}/relationships/gameCenterLeaderboardsV2",
                method: HttpMethod.Patch,
                queryParameters: null,
                body: RelationshipDeclarationList.To("gameCenterLeaderboards", gameCenterLeaderboardIds),
                parseResponse: false,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the leaderboards that a group of games shares. Narrow the list with
    /// <c>filter[archived]</c>, <c>filter[id]</c>, or <c>filter[referenceName]</c>.
    /// </summary>
    /// <param name="gameCenterGroupId">The opaque resource ID of the Game Center group.</param>
    /// <param name="query">Optional query parameters such as filters, fields, includes, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a list of Game Center Leaderboards resources.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-gamecentergroups-_id_-gamecenterleaderboardsv2"/>
    public async Task<ResourceListResponse<GameCenterLeaderboardV2>> ListLeaderboardsForGameCenterGroupAsync(
        string gameCenterGroupId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<GameCenterLeaderboardV2>>(
                path: $"/v1/gameCenterGroups/{gameCenterGroupId}/gameCenterLeaderboardsV2",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the IDs of the leaderboards that a group of games shares.
    /// </summary>
    /// <param name="gameCenterGroupId">The opaque resource ID of the Game Center group.</param>
    /// <param name="query">Optional query parameters such as a paging limit.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource IDs of the leaderboards.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-gamecentergroups-_id_-relationships-gamecenterleaderboardsv2"/>
    public async Task<ResourceListResponse<ResourceIdentifier>> ListLeaderboardIdsForGameCenterGroupAsync(
        string gameCenterGroupId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<ResourceIdentifier>>(
                path: $"/v1/gameCenterGroups/{gameCenterGroupId}/relationships/gameCenterLeaderboardsV2",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Replaces the leaderboards that a group of games shares with the ones you pass.
    /// </summary>
    /// <remarks>
    /// Apple doesn't say what happens to a leaderboard you leave out, so pass them all.
    /// </remarks>
    /// <param name="gameCenterGroupId">The opaque resource ID of the Game Center group.</param>
    /// <param name="gameCenterLeaderboardIds">The opaque resource IDs of the leaderboards.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task that completes once the App Store Connect API accepts the change.</returns>
    /// <exception cref="ArgumentNullException">Thrown when the leaderboard IDs are <c>null</c>.</exception>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/patch-v1-gamecentergroups-_id_-relationships-gamecenterleaderboardsv2"/>
    public async Task ReplaceLeaderboardsForGameCenterGroupAsync(
        string gameCenterGroupId,
        string[] gameCenterLeaderboardIds,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(gameCenterLeaderboardIds);

        await MakeRequestAsync<object>(
                path: $"/v1/gameCenterGroups/{gameCenterGroupId}/relationships/gameCenterLeaderboardsV2",
                method: HttpMethod.Patch,
                queryParameters: null,
                body: RelationshipDeclarationList.To("gameCenterLeaderboards", gameCenterLeaderboardIds),
                parseResponse: false,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Creates a Game Center leaderboard for a game or a group of games, together with its first
    /// version.
    /// </summary>
    /// <param name="request">The leaderboard to create, its first version, and the game or group it belongs to.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the Game Center Leaderboards resource you created.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/post-v2-gamecenterleaderboards"/>
    public async Task<ResourceResponse<GameCenterLeaderboardV2>> CreateGameCenterLeaderboardAsync(
        GameCenterLeaderboardV2CreateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<GameCenterLeaderboardV2>>(
                path: "/v2/gameCenterLeaderboards",
                method: HttpMethod.Post,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads one Game Center leaderboard.
    /// </summary>
    /// <param name="gameCenterLeaderboardId">The opaque resource ID of the Game Center leaderboard.</param>
    /// <param name="query">Optional query parameters such as fields, includes, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the Game Center Leaderboards resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v2-gamecenterleaderboards-_id_"/>
    public async Task<ResourceResponse<GameCenterLeaderboardV2>> GetGameCenterLeaderboardAsync(
        string gameCenterLeaderboardId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<GameCenterLeaderboardV2>>(
                path: $"/v2/gameCenterLeaderboards/{gameCenterLeaderboardId}",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Changes a Game Center leaderboard. The name and images that players see are in its versions.
    /// </summary>
    /// <param name="gameCenterLeaderboardId">The opaque resource ID of the Game Center leaderboard.</param>
    /// <param name="request">The attributes to change.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the updated Game Center Leaderboards resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/patch-v2-gamecenterleaderboards-_id_"/>
    public async Task<ResourceResponse<GameCenterLeaderboardV2>> UpdateGameCenterLeaderboardAsync(
        string gameCenterLeaderboardId,
        GameCenterLeaderboardV2UpdateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<GameCenterLeaderboardV2>>(
                path: $"/v2/gameCenterLeaderboards/{gameCenterLeaderboardId}",
                method: HttpMethod.Patch,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Deletes a Game Center leaderboard.
    /// </summary>
    /// <param name="gameCenterLeaderboardId">The opaque resource ID of the Game Center leaderboard.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task that completes once the App Store Connect API accepts the deletion.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/delete-v2-gamecenterleaderboards-_id_"/>
    public async Task DeleteGameCenterLeaderboardAsync(
        string gameCenterLeaderboardId,
        CancellationToken cancellationToken = default)
    {
        await MakeRequestAsync<object>(
                path: $"/v2/gameCenterLeaderboards/{gameCenterLeaderboardId}",
                method: HttpMethod.Delete,
                queryParameters: null,
                body: null,
                parseResponse: false,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Links a Game Center leaderboard to an activity, in place of the one it has.
    /// </summary>
    /// <param name="gameCenterLeaderboardId">The opaque resource ID of the Game Center leaderboard.</param>
    /// <param name="gameCenterActivityId">The opaque resource ID of the activity.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task that completes once the App Store Connect API accepts the change.</returns>
    /// <exception cref="ArgumentNullException">Thrown when the activity ID is <c>null</c>.</exception>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/patch-v2-gamecenterleaderboards-_id_-relationships-activity"/>
    public async Task ReplaceActivityForGameCenterLeaderboardAsync(
        string gameCenterLeaderboardId,
        string gameCenterActivityId,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(gameCenterActivityId);

        await MakeRequestAsync<object>(
                path: $"/v2/gameCenterLeaderboards/{gameCenterLeaderboardId}/relationships/activity",
                method: HttpMethod.Patch,
                queryParameters: null,
                body: RelationshipDeclaration.To("gameCenterActivities", gameCenterActivityId),
                parseResponse: false,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Links a Game Center leaderboard to a challenge, in place of the one it has.
    /// </summary>
    /// <param name="gameCenterLeaderboardId">The opaque resource ID of the Game Center leaderboard.</param>
    /// <param name="gameCenterChallengeId">The opaque resource ID of the challenge.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task that completes once the App Store Connect API accepts the change.</returns>
    /// <exception cref="ArgumentNullException">Thrown when the challenge ID is <c>null</c>.</exception>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/patch-v2-gamecenterleaderboards-_id_-relationships-challenge"/>
    public async Task ReplaceChallengeForGameCenterLeaderboardAsync(
        string gameCenterLeaderboardId,
        string gameCenterChallengeId,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(gameCenterChallengeId);

        await MakeRequestAsync<object>(
                path: $"/v2/gameCenterLeaderboards/{gameCenterLeaderboardId}/relationships/challenge",
                method: HttpMethod.Patch,
                queryParameters: null,
                body: RelationshipDeclaration.To("gameCenterChallenges", gameCenterChallengeId),
                parseResponse: false,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the versions of a Game Center leaderboard.
    /// </summary>
    /// <param name="gameCenterLeaderboardId">The opaque resource ID of the Game Center leaderboard.</param>
    /// <param name="query">Optional query parameters such as fields, includes, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a list of Game Center Leaderboard Versions resources.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v2-gamecenterleaderboards-_id_-versions"/>
    public async Task<ResourceListResponse<GameCenterLeaderboardVersionV2>> ListVersionsForGameCenterLeaderboardAsync(
        string gameCenterLeaderboardId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<GameCenterLeaderboardVersionV2>>(
                path: $"/v2/gameCenterLeaderboards/{gameCenterLeaderboardId}/versions",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the IDs of the versions of a Game Center leaderboard.
    /// </summary>
    /// <param name="gameCenterLeaderboardId">The opaque resource ID of the Game Center leaderboard.</param>
    /// <param name="query">Optional query parameters such as a paging limit.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource IDs of the versions.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v2-gamecenterleaderboards-_id_-relationships-versions"/>
    public async Task<ResourceListResponse<ResourceIdentifier>> ListVersionIdsForGameCenterLeaderboardAsync(
        string gameCenterLeaderboardId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<ResourceIdentifier>>(
                path: $"/v2/gameCenterLeaderboards/{gameCenterLeaderboardId}/relationships/versions",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Creates a version of a Game Center leaderboard, to change what players see of it. Add
    /// localizations with <see cref="CreateGameCenterLeaderboardLocalizationAsync"/> and images
    /// with <see cref="CreateGameCenterLeaderboardImageAsync"/>, then have App Review look at the
    /// version by adding it to a review submission with
    /// <see cref="CreateReviewSubmissionItemAsync"/>.
    /// </summary>
    /// <param name="request">The version to create, and the leaderboard it belongs to.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the Game Center Leaderboard Versions resource you created.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/post-v2-gamecenterleaderboardversions"/>
    public async Task<ResourceResponse<GameCenterLeaderboardVersionV2>> CreateGameCenterLeaderboardVersionAsync(
        GameCenterLeaderboardVersionV2CreateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<GameCenterLeaderboardVersionV2>>(
                path: "/v2/gameCenterLeaderboardVersions",
                method: HttpMethod.Post,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads one version of a Game Center leaderboard, including where it sits in review.
    /// </summary>
    /// <param name="gameCenterLeaderboardVersionId">The opaque resource ID of the Game Center leaderboard version.</param>
    /// <param name="query">Optional query parameters such as fields, includes, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the Game Center Leaderboard Versions resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v2-gamecenterleaderboardversions-_id_"/>
    public async Task<ResourceResponse<GameCenterLeaderboardVersionV2>> GetGameCenterLeaderboardVersionAsync(
        string gameCenterLeaderboardVersionId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<GameCenterLeaderboardVersionV2>>(
                path: $"/v2/gameCenterLeaderboardVersions/{gameCenterLeaderboardVersionId}",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the localizations of a Game Center leaderboard version, one for each locale.
    /// </summary>
    /// <param name="gameCenterLeaderboardVersionId">The opaque resource ID of the Game Center leaderboard version.</param>
    /// <param name="query">Optional query parameters such as fields, includes, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a list of Game Center Leaderboard Localizations resources.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v2-gamecenterleaderboardversions-_id_-localizations"/>
    public async Task<ResourceListResponse<GameCenterLeaderboardLocalizationV2>> ListLocalizationsForGameCenterLeaderboardVersionAsync(
        string gameCenterLeaderboardVersionId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<GameCenterLeaderboardLocalizationV2>>(
                path: $"/v2/gameCenterLeaderboardVersions/{gameCenterLeaderboardVersionId}/localizations",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the IDs of the localizations of a Game Center leaderboard version.
    /// </summary>
    /// <param name="gameCenterLeaderboardVersionId">The opaque resource ID of the Game Center leaderboard version.</param>
    /// <param name="query">Optional query parameters such as a paging limit.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource IDs of the localizations.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v2-gamecenterleaderboardversions-_id_-relationships-localizations"/>
    public async Task<ResourceListResponse<ResourceIdentifier>> ListLocalizationIdsForGameCenterLeaderboardVersionAsync(
        string gameCenterLeaderboardVersionId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<ResourceIdentifier>>(
                path: $"/v2/gameCenterLeaderboardVersions/{gameCenterLeaderboardVersionId}/relationships/localizations",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Adds the name, description, and score format players see for a leaderboard in one locale to
    /// a version of it.
    /// </summary>
    /// <param name="request">The localization to create, and the version it belongs to.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the Game Center Leaderboard Localizations resource you created.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/post-v2-gamecenterleaderboardlocalizations"/>
    public async Task<ResourceResponse<GameCenterLeaderboardLocalizationV2>> CreateGameCenterLeaderboardLocalizationAsync(
        GameCenterLeaderboardLocalizationV2CreateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<GameCenterLeaderboardLocalizationV2>>(
                path: "/v2/gameCenterLeaderboardLocalizations",
                method: HttpMethod.Post,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads the name, description, and score format players see for a leaderboard in one locale.
    /// </summary>
    /// <param name="gameCenterLeaderboardLocalizationId">The opaque resource ID of the Game Center leaderboard localization.</param>
    /// <param name="query">Optional query parameters such as fields and includes.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the Game Center Leaderboard Localizations resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v2-gamecenterleaderboardlocalizations-_id_"/>
    public async Task<ResourceResponse<GameCenterLeaderboardLocalizationV2>> GetGameCenterLeaderboardLocalizationAsync(
        string gameCenterLeaderboardLocalizationId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<GameCenterLeaderboardLocalizationV2>>(
                path: $"/v2/gameCenterLeaderboardLocalizations/{gameCenterLeaderboardLocalizationId}",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Changes the name, description, and score format players see for a leaderboard in one locale.
    /// </summary>
    /// <param name="gameCenterLeaderboardLocalizationId">The opaque resource ID of the Game Center leaderboard localization.</param>
    /// <param name="request">The changes to apply.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the updated Game Center Leaderboard Localizations resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/patch-v2-gamecenterleaderboardlocalizations-_id_"/>
    public async Task<ResourceResponse<GameCenterLeaderboardLocalizationV2>> UpdateGameCenterLeaderboardLocalizationAsync(
        string gameCenterLeaderboardLocalizationId,
        GameCenterLeaderboardLocalizationV2UpdateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<GameCenterLeaderboardLocalizationV2>>(
                path: $"/v2/gameCenterLeaderboardLocalizations/{gameCenterLeaderboardLocalizationId}",
                method: HttpMethod.Patch,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Deletes the name, description, and score format players see for a leaderboard in one locale.
    /// </summary>
    /// <param name="gameCenterLeaderboardLocalizationId">The opaque resource ID of the Game Center leaderboard localization.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task that completes once the App Store Connect API accepts the deletion.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/delete-v2-gamecenterleaderboardlocalizations-_id_"/>
    public async Task DeleteGameCenterLeaderboardLocalizationAsync(
        string gameCenterLeaderboardLocalizationId,
        CancellationToken cancellationToken = default)
    {
        await MakeRequestAsync<object>(
                path: $"/v2/gameCenterLeaderboardLocalizations/{gameCenterLeaderboardLocalizationId}",
                method: HttpMethod.Delete,
                queryParameters: null,
                body: null,
                parseResponse: false,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads the image of a Game Center leaderboard localization.
    /// </summary>
    /// <param name="gameCenterLeaderboardLocalizationId">The opaque resource ID of the Game Center leaderboard localization.</param>
    /// <param name="query">Optional query parameters such as fields and includes.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the Game Center Leaderboard Images resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v2-gamecenterleaderboardlocalizations-_id_-image"/>
    public async Task<ResourceResponse<GameCenterLeaderboardImageV2>> GetImageForGameCenterLeaderboardLocalizationAsync(
        string gameCenterLeaderboardLocalizationId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<GameCenterLeaderboardImageV2>>(
                path: $"/v2/gameCenterLeaderboardLocalizations/{gameCenterLeaderboardLocalizationId}/image",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads the ID of the image of a Game Center leaderboard localization.
    /// </summary>
    /// <param name="gameCenterLeaderboardLocalizationId">The opaque resource ID of the Game Center leaderboard localization.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource ID of the image.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v2-gamecenterleaderboardlocalizations-_id_-relationships-image"/>
    public async Task<ResourceResponse<ResourceIdentifier>> GetImageIdForGameCenterLeaderboardLocalizationAsync(
        string gameCenterLeaderboardLocalizationId,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<ResourceIdentifier>>(
                path: $"/v2/gameCenterLeaderboardLocalizations/{gameCenterLeaderboardLocalizationId}/relationships/image",
                method: HttpMethod.Get,
                queryParameters: null,
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reserves the image players see for a leaderboard in one locale. The response carries the
    /// upload operations that say how to split the file and where to send each part. Send them with
    /// <see cref="UploadAssetAsync"/>, then commit the image with
    /// <see cref="UpdateGameCenterLeaderboardImageAsync"/>.
    /// </summary>
    /// <param name="request">The image to reserve, with its file name, its size, and the localization it belongs to.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the Game Center Leaderboard Images resource you created.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/post-v2-gamecenterleaderboardimages"/>
    public async Task<ResourceResponse<GameCenterLeaderboardImageV2>> CreateGameCenterLeaderboardImageAsync(
        GameCenterLeaderboardImageV2CreateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<GameCenterLeaderboardImageV2>>(
                path: "/v2/gameCenterLeaderboardImages",
                method: HttpMethod.Post,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads one Game Center leaderboard image, including how far its upload got.
    /// </summary>
    /// <param name="gameCenterLeaderboardImageId">The opaque resource ID of the Game Center leaderboard image.</param>
    /// <param name="query">Optional query parameters such as fields and includes.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the Game Center Leaderboard Images resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v2-gamecenterleaderboardimages-_id_"/>
    public async Task<ResourceResponse<GameCenterLeaderboardImageV2>> GetGameCenterLeaderboardImageAsync(
        string gameCenterLeaderboardImageId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<GameCenterLeaderboardImageV2>>(
                path: $"/v2/gameCenterLeaderboardImages/{gameCenterLeaderboardImageId}",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Commits a Game Center leaderboard image once you send every part of the file with
    /// <see cref="UploadAssetAsync"/>. The commit sets only <c>uploaded</c> and carries no
    /// checksum.
    /// </summary>
    /// <param name="gameCenterLeaderboardImageId">The opaque resource ID of the Game Center leaderboard image.</param>
    /// <param name="request">The upload result to record.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the updated Game Center Leaderboard Images resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/patch-v2-gamecenterleaderboardimages-_id_"/>
    public async Task<ResourceResponse<GameCenterLeaderboardImageV2>> UpdateGameCenterLeaderboardImageAsync(
        string gameCenterLeaderboardImageId,
        GameCenterLeaderboardImageV2UpdateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<GameCenterLeaderboardImageV2>>(
                path: $"/v2/gameCenterLeaderboardImages/{gameCenterLeaderboardImageId}",
                method: HttpMethod.Patch,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Deletes a Game Center leaderboard image, whether or not you finished uploading it.
    /// </summary>
    /// <param name="gameCenterLeaderboardImageId">The opaque resource ID of the Game Center leaderboard image.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task that completes once the App Store Connect API accepts the deletion.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/delete-v2-gamecenterleaderboardimages-_id_"/>
    public async Task DeleteGameCenterLeaderboardImageAsync(
        string gameCenterLeaderboardImageId,
        CancellationToken cancellationToken = default)
    {
        await MakeRequestAsync<object>(
                path: $"/v2/gameCenterLeaderboardImages/{gameCenterLeaderboardImageId}",
                method: HttpMethod.Delete,
                queryParameters: null,
                body: null,
                parseResponse: false,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Submits a player's score to a leaderboard from your server. It overwrites the score Game
    /// Center has for the player.
    /// </summary>
    /// <param name="request">The score to submit, the player, and the leaderboard.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the Game Center Leaderboard Entry Submissions resource you created.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/post-v1-gamecenterleaderboardentrysubmissions"/>
    public async Task<ResourceResponse<GameCenterLeaderboardEntrySubmission>> CreateGameCenterLeaderboardEntrySubmissionAsync(
        GameCenterLeaderboardEntrySubmissionCreateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<GameCenterLeaderboardEntrySubmission>>(
                path: "/v1/gameCenterLeaderboardEntrySubmissions",
                method: HttpMethod.Post,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the scores players submitted to a leaderboard, so you can review them. List only the
    /// blocked ones, or only the others, with <c>exists[blocked]</c>.
    /// </summary>
    /// <param name="gameCenterLeaderboardId">The opaque resource ID of the Game Center leaderboard.</param>
    /// <param name="query">Optional query parameters such as filters, fields, includes, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a list of Game Center Score Moderations resources.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v2-gamecenterleaderboards-_id_-gamecenterscoremoderations"/>
    public async Task<ResourceListResponse<GameCenterScoreModeration>> ListScoreModerationsForGameCenterLeaderboardAsync(
        string gameCenterLeaderboardId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<GameCenterScoreModeration>>(
                path: $"/v2/gameCenterLeaderboards/{gameCenterLeaderboardId}/gameCenterScoreModerations",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the IDs of the scores players submitted to a leaderboard.
    /// </summary>
    /// <param name="gameCenterLeaderboardId">The opaque resource ID of the Game Center leaderboard.</param>
    /// <param name="query">Optional query parameters such as a paging limit.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource IDs of the scores.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v2-gamecenterleaderboards-_id_-relationships-gamecenterscoremoderations"/>
    public async Task<ResourceListResponse<ResourceIdentifier>> ListScoreModerationIdsForGameCenterLeaderboardAsync(
        string gameCenterLeaderboardId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<ResourceIdentifier>>(
                path: $"/v2/gameCenterLeaderboards/{gameCenterLeaderboardId}/relationships/gameCenterScoreModerations",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Blocks a score, which removes it from its leaderboard, or puts it back.
    /// </summary>
    /// <param name="gameCenterScoreModerationId">The opaque resource ID of the Game Center score moderation.</param>
    /// <param name="request">Whether to block the score.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the updated Game Center Score Moderations resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/patch-v1-gamecenterscoremoderations-_id_"/>
    public async Task<ResourceResponse<GameCenterScoreModeration>> UpdateGameCenterScoreModerationAsync(
        string gameCenterScoreModerationId,
        GameCenterScoreModerationUpdateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<GameCenterScoreModeration>>(
                path: $"/v1/gameCenterScoreModerations/{gameCenterScoreModerationId}",
                method: HttpMethod.Patch,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }
}
