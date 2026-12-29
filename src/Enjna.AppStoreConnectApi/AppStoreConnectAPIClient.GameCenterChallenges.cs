using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Enjna.AppStoreConnectApi.Models;

namespace Enjna.AppStoreConnectApi;

public partial class AppStoreConnectAPIClient
{
    /// <summary>
    /// Lists the challenges of a game. Narrow the list with <c>filter[archived]</c>,
    /// <c>filter[id]</c>, or <c>filter[referenceName]</c>.
    /// </summary>
    /// <param name="gameCenterDetailId">The opaque resource ID of the Game Center detail.</param>
    /// <param name="query">Optional query parameters such as filters, fields, includes, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a list of Game Center Challenges resources.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-gamecenterdetails-_id_-gamecenterchallenges"/>
    public async Task<ResourceListResponse<GameCenterChallenge>> ListChallengesForGameCenterDetailAsync(
        string gameCenterDetailId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<GameCenterChallenge>>(
                path: $"/v1/gameCenterDetails/{gameCenterDetailId}/gameCenterChallenges",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the IDs of the challenges of a game.
    /// </summary>
    /// <param name="gameCenterDetailId">The opaque resource ID of the Game Center detail.</param>
    /// <param name="query">Optional query parameters such as a paging limit.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource IDs of the challenges.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-gamecenterdetails-_id_-relationships-gamecenterchallenges"/>
    public async Task<ResourceListResponse<ResourceIdentifier>> ListChallengeIdsForGameCenterDetailAsync(
        string gameCenterDetailId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<ResourceIdentifier>>(
                path: $"/v1/gameCenterDetails/{gameCenterDetailId}/relationships/gameCenterChallenges",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the challenges that a group of games shares. Narrow the list with
    /// <c>filter[archived]</c>, <c>filter[id]</c>, or <c>filter[referenceName]</c>.
    /// </summary>
    /// <param name="gameCenterGroupId">The opaque resource ID of the Game Center group.</param>
    /// <param name="query">Optional query parameters such as filters, fields, includes, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a list of Game Center Challenges resources.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-gamecentergroups-_id_-gamecenterchallenges"/>
    public async Task<ResourceListResponse<GameCenterChallenge>> ListChallengesForGameCenterGroupAsync(
        string gameCenterGroupId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<GameCenterChallenge>>(
                path: $"/v1/gameCenterGroups/{gameCenterGroupId}/gameCenterChallenges",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the IDs of the challenges that a group of games shares.
    /// </summary>
    /// <param name="gameCenterGroupId">The opaque resource ID of the Game Center group.</param>
    /// <param name="query">Optional query parameters such as a paging limit.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource IDs of the challenges.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-gamecentergroups-_id_-relationships-gamecenterchallenges"/>
    public async Task<ResourceListResponse<ResourceIdentifier>> ListChallengeIdsForGameCenterGroupAsync(
        string gameCenterGroupId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<ResourceIdentifier>>(
                path: $"/v1/gameCenterGroups/{gameCenterGroupId}/relationships/gameCenterChallenges",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Replaces the earliest App Store versions of a game that support challenges.
    /// </summary>
    /// <remarks>
    /// Apple doesn't say what happens to a version you leave out, so pass them all. To read the
    /// current ones, include <c>challengesMinimumPlatformVersions</c> when you read the Game Center
    /// detail.
    /// </remarks>
    /// <param name="gameCenterDetailId">The opaque resource ID of the Game Center detail.</param>
    /// <param name="appStoreVersionIds">The opaque resource IDs of the App Store versions.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task that completes once the App Store Connect API accepts the change.</returns>
    /// <exception cref="ArgumentNullException">Thrown when the App Store version IDs are <c>null</c>.</exception>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/patch-v1-gamecenterdetails-_id_-relationships-challengesminimumplatformversions"/>
    public async Task ReplaceChallengesMinimumPlatformVersionsForGameCenterDetailAsync(
        string gameCenterDetailId,
        string[] appStoreVersionIds,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(appStoreVersionIds);

        await MakeRequestAsync<object>(
                path: $"/v1/gameCenterDetails/{gameCenterDetailId}/relationships/challengesMinimumPlatformVersions",
                method: HttpMethod.Patch,
                queryParameters: null,
                body: RelationshipDeclarationList.To("appStoreVersions", appStoreVersionIds),
                parseResponse: false,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Creates a Game Center challenge for a game or a group of games, on top of a leaderboard.
    /// Create its first version in the same request, or later with
    /// <see cref="CreateGameCenterChallengeVersionAsync"/>.
    /// </summary>
    /// <remarks>
    /// App Review needs the version of a challenge to have a default image and at least one
    /// localization.
    /// </remarks>
    /// <param name="request">The challenge to create, its leaderboard, and the game or group it belongs to.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the Game Center Challenges resource you created.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/post-v1-gamecenterchallenges"/>
    public async Task<ResourceResponse<GameCenterChallenge>> CreateGameCenterChallengeAsync(
        GameCenterChallengeCreateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<GameCenterChallenge>>(
                path: "/v1/gameCenterChallenges",
                method: HttpMethod.Post,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads one Game Center challenge.
    /// </summary>
    /// <param name="gameCenterChallengeId">The opaque resource ID of the Game Center challenge.</param>
    /// <param name="query">Optional query parameters such as fields, includes, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the Game Center Challenges resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-gamecenterchallenges-_id_"/>
    public async Task<ResourceResponse<GameCenterChallenge>> GetGameCenterChallengeAsync(
        string gameCenterChallengeId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<GameCenterChallenge>>(
                path: $"/v1/gameCenterChallenges/{gameCenterChallengeId}",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Changes a Game Center challenge. The name and images that players see are in its versions.
    /// </summary>
    /// <param name="gameCenterChallengeId">The opaque resource ID of the Game Center challenge.</param>
    /// <param name="request">The attributes and relationships to change.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the updated Game Center Challenges resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/patch-v1-gamecenterchallenges-_id_"/>
    public async Task<ResourceResponse<GameCenterChallenge>> UpdateGameCenterChallengeAsync(
        string gameCenterChallengeId,
        GameCenterChallengeUpdateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<GameCenterChallenge>>(
                path: $"/v1/gameCenterChallenges/{gameCenterChallengeId}",
                method: HttpMethod.Patch,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Deletes a Game Center challenge.
    /// </summary>
    /// <param name="gameCenterChallengeId">The opaque resource ID of the Game Center challenge.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task that completes once the App Store Connect API accepts the deletion.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/delete-v1-gamecenterchallenges-_id_"/>
    public async Task DeleteGameCenterChallengeAsync(
        string gameCenterChallengeId,
        CancellationToken cancellationToken = default)
    {
        await MakeRequestAsync<object>(
                path: $"/v1/gameCenterChallenges/{gameCenterChallengeId}",
                method: HttpMethod.Delete,
                queryParameters: null,
                body: null,
                parseResponse: false,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Builds a Game Center challenge on another leaderboard.
    /// </summary>
    /// <param name="gameCenterChallengeId">The opaque resource ID of the Game Center challenge.</param>
    /// <param name="gameCenterLeaderboardId">The opaque resource ID of the leaderboard.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task that completes once the App Store Connect API accepts the change.</returns>
    /// <exception cref="ArgumentNullException">Thrown when the leaderboard ID is <c>null</c>.</exception>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/patch-v1-gamecenterchallenges-_id_-relationships-leaderboardv2"/>
    public async Task ReplaceLeaderboardForGameCenterChallengeAsync(
        string gameCenterChallengeId,
        string gameCenterLeaderboardId,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(gameCenterLeaderboardId);

        await MakeRequestAsync<object>(
                path: $"/v1/gameCenterChallenges/{gameCenterChallengeId}/relationships/leaderboardV2",
                method: HttpMethod.Patch,
                queryParameters: null,
                body: RelationshipDeclaration.To("gameCenterLeaderboards", gameCenterLeaderboardId),
                parseResponse: false,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the versions of a Game Center challenge.
    /// </summary>
    /// <param name="gameCenterChallengeId">The opaque resource ID of the Game Center challenge.</param>
    /// <param name="query">Optional query parameters such as fields, includes, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a list of Game Center Challenge Versions resources.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-gamecenterchallenges-_id_-versions"/>
    public async Task<ResourceListResponse<GameCenterChallengeVersion>> ListVersionsForGameCenterChallengeAsync(
        string gameCenterChallengeId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<GameCenterChallengeVersion>>(
                path: $"/v1/gameCenterChallenges/{gameCenterChallengeId}/versions",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the IDs of the versions of a Game Center challenge.
    /// </summary>
    /// <param name="gameCenterChallengeId">The opaque resource ID of the Game Center challenge.</param>
    /// <param name="query">Optional query parameters such as a paging limit.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource IDs of the versions.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-gamecenterchallenges-_id_-relationships-versions"/>
    public async Task<ResourceListResponse<ResourceIdentifier>> ListVersionIdsForGameCenterChallengeAsync(
        string gameCenterChallengeId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<ResourceIdentifier>>(
                path: $"/v1/gameCenterChallenges/{gameCenterChallengeId}/relationships/versions",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Creates a version of a Game Center challenge, to change what players see of it. Add
    /// localizations with <see cref="CreateGameCenterChallengeLocalizationAsync"/> and images with
    /// <see cref="CreateGameCenterChallengeImageAsync"/>, then have App Review look at the version
    /// by adding it to a review submission with <see cref="CreateReviewSubmissionItemAsync"/>.
    /// </summary>
    /// <remarks>
    /// The new version starts with the default image of the one before it.
    /// </remarks>
    /// <param name="request">The version to create, and the challenge it belongs to.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the Game Center Challenge Versions resource you created.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/post-v1-gamecenterchallengeversions"/>
    public async Task<ResourceResponse<GameCenterChallengeVersion>> CreateGameCenterChallengeVersionAsync(
        GameCenterChallengeVersionCreateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<GameCenterChallengeVersion>>(
                path: "/v1/gameCenterChallengeVersions",
                method: HttpMethod.Post,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads one version of a Game Center challenge, including where it sits in review.
    /// </summary>
    /// <param name="gameCenterChallengeVersionId">The opaque resource ID of the Game Center challenge version.</param>
    /// <param name="query">Optional query parameters such as fields, includes, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the Game Center Challenge Versions resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-gamecenterchallengeversions-_id_"/>
    public async Task<ResourceResponse<GameCenterChallengeVersion>> GetGameCenterChallengeVersionAsync(
        string gameCenterChallengeVersionId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<GameCenterChallengeVersion>>(
                path: $"/v1/gameCenterChallengeVersions/{gameCenterChallengeVersionId}",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads the image that a Game Center challenge version shows in every locale without one of
    /// its own.
    /// </summary>
    /// <param name="gameCenterChallengeVersionId">The opaque resource ID of the Game Center challenge version.</param>
    /// <param name="query">Optional query parameters such as fields.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the Game Center Challenge Images resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-gamecenterchallengeversions-_id_-defaultimage"/>
    public async Task<ResourceResponse<GameCenterChallengeImage>> GetDefaultImageForGameCenterChallengeVersionAsync(
        string gameCenterChallengeVersionId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<GameCenterChallengeImage>>(
                path: $"/v1/gameCenterChallengeVersions/{gameCenterChallengeVersionId}/defaultImage",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads the ID of the default image of a Game Center challenge version.
    /// </summary>
    /// <param name="gameCenterChallengeVersionId">The opaque resource ID of the Game Center challenge version.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource ID of the image.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-gamecenterchallengeversions-_id_-relationships-defaultimage"/>
    public async Task<ResourceResponse<ResourceIdentifier>> GetDefaultImageIdForGameCenterChallengeVersionAsync(
        string gameCenterChallengeVersionId,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<ResourceIdentifier>>(
                path: $"/v1/gameCenterChallengeVersions/{gameCenterChallengeVersionId}/relationships/defaultImage",
                method: HttpMethod.Get,
                queryParameters: null,
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the localizations of a Game Center challenge version, one for each locale.
    /// </summary>
    /// <param name="gameCenterChallengeVersionId">The opaque resource ID of the Game Center challenge version.</param>
    /// <param name="query">Optional query parameters such as fields, includes, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a list of Game Center Challenge Localizations resources.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-gamecenterchallengeversions-_id_-localizations"/>
    public async Task<ResourceListResponse<GameCenterChallengeLocalization>> ListLocalizationsForGameCenterChallengeVersionAsync(
        string gameCenterChallengeVersionId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<GameCenterChallengeLocalization>>(
                path: $"/v1/gameCenterChallengeVersions/{gameCenterChallengeVersionId}/localizations",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the IDs of the localizations of a Game Center challenge version.
    /// </summary>
    /// <param name="gameCenterChallengeVersionId">The opaque resource ID of the Game Center challenge version.</param>
    /// <param name="query">Optional query parameters such as a paging limit.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource IDs of the localizations.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-gamecenterchallengeversions-_id_-relationships-localizations"/>
    public async Task<ResourceListResponse<ResourceIdentifier>> ListLocalizationIdsForGameCenterChallengeVersionAsync(
        string gameCenterChallengeVersionId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<ResourceIdentifier>>(
                path: $"/v1/gameCenterChallengeVersions/{gameCenterChallengeVersionId}/relationships/localizations",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Adds the name and description players see for a challenge in one locale to a version of it.
    /// </summary>
    /// <param name="request">The localization to create, and the version it belongs to.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the Game Center Challenge Localizations resource you created.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/post-v1-gamecenterchallengelocalizations"/>
    public async Task<ResourceResponse<GameCenterChallengeLocalization>> CreateGameCenterChallengeLocalizationAsync(
        GameCenterChallengeLocalizationCreateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<GameCenterChallengeLocalization>>(
                path: "/v1/gameCenterChallengeLocalizations",
                method: HttpMethod.Post,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads the name and description players see for a challenge in one locale.
    /// </summary>
    /// <param name="gameCenterChallengeLocalizationId">The opaque resource ID of the Game Center challenge localization.</param>
    /// <param name="query">Optional query parameters such as fields and includes.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the Game Center Challenge Localizations resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-gamecenterchallengelocalizations-_id_"/>
    public async Task<ResourceResponse<GameCenterChallengeLocalization>> GetGameCenterChallengeLocalizationAsync(
        string gameCenterChallengeLocalizationId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<GameCenterChallengeLocalization>>(
                path: $"/v1/gameCenterChallengeLocalizations/{gameCenterChallengeLocalizationId}",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Changes the name and description players see for a challenge in one locale.
    /// </summary>
    /// <param name="gameCenterChallengeLocalizationId">The opaque resource ID of the Game Center challenge localization.</param>
    /// <param name="request">The changes to apply.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the updated Game Center Challenge Localizations resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/patch-v1-gamecenterchallengelocalizations-_id_"/>
    public async Task<ResourceResponse<GameCenterChallengeLocalization>> UpdateGameCenterChallengeLocalizationAsync(
        string gameCenterChallengeLocalizationId,
        GameCenterChallengeLocalizationUpdateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<GameCenterChallengeLocalization>>(
                path: $"/v1/gameCenterChallengeLocalizations/{gameCenterChallengeLocalizationId}",
                method: HttpMethod.Patch,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Deletes the name and description players see for a challenge in one locale.
    /// </summary>
    /// <param name="gameCenterChallengeLocalizationId">The opaque resource ID of the Game Center challenge localization.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task that completes once the App Store Connect API accepts the deletion.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/delete-v1-gamecenterchallengelocalizations-_id_"/>
    public async Task DeleteGameCenterChallengeLocalizationAsync(
        string gameCenterChallengeLocalizationId,
        CancellationToken cancellationToken = default)
    {
        await MakeRequestAsync<object>(
                path: $"/v1/gameCenterChallengeLocalizations/{gameCenterChallengeLocalizationId}",
                method: HttpMethod.Delete,
                queryParameters: null,
                body: null,
                parseResponse: false,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads the image of a Game Center challenge localization.
    /// </summary>
    /// <param name="gameCenterChallengeLocalizationId">The opaque resource ID of the Game Center challenge localization.</param>
    /// <param name="query">Optional query parameters such as fields.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the Game Center Challenge Images resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-gamecenterchallengelocalizations-_id_-image"/>
    public async Task<ResourceResponse<GameCenterChallengeImage>> GetImageForGameCenterChallengeLocalizationAsync(
        string gameCenterChallengeLocalizationId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<GameCenterChallengeImage>>(
                path: $"/v1/gameCenterChallengeLocalizations/{gameCenterChallengeLocalizationId}/image",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads the ID of the image of a Game Center challenge localization.
    /// </summary>
    /// <param name="gameCenterChallengeLocalizationId">The opaque resource ID of the Game Center challenge localization.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource ID of the image.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-gamecenterchallengelocalizations-_id_-relationships-image"/>
    public async Task<ResourceResponse<ResourceIdentifier>> GetImageIdForGameCenterChallengeLocalizationAsync(
        string gameCenterChallengeLocalizationId,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<ResourceIdentifier>>(
                path: $"/v1/gameCenterChallengeLocalizations/{gameCenterChallengeLocalizationId}/relationships/image",
                method: HttpMethod.Get,
                queryParameters: null,
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reserves the image players see for a challenge in every locale, or in one of them. The
    /// response carries the upload operations that say how to split the file and where to send each
    /// part. Send them with <see cref="UploadAssetAsync"/>, then commit the image with
    /// <see cref="UpdateGameCenterChallengeImageAsync"/>.
    /// </summary>
    /// <param name="request">The image to reserve, with its file name, its size, and the version or the localization it belongs to.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the Game Center Challenge Images resource you created.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/post-v1-gamecenterchallengeimages"/>
    public async Task<ResourceResponse<GameCenterChallengeImage>> CreateGameCenterChallengeImageAsync(
        GameCenterChallengeImageCreateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<GameCenterChallengeImage>>(
                path: "/v1/gameCenterChallengeImages",
                method: HttpMethod.Post,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads one Game Center challenge image, including how far its upload got.
    /// </summary>
    /// <param name="gameCenterChallengeImageId">The opaque resource ID of the Game Center challenge image.</param>
    /// <param name="query">Optional query parameters such as fields.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the Game Center Challenge Images resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-gamecenterchallengeimages-_id_"/>
    public async Task<ResourceResponse<GameCenterChallengeImage>> GetGameCenterChallengeImageAsync(
        string gameCenterChallengeImageId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<GameCenterChallengeImage>>(
                path: $"/v1/gameCenterChallengeImages/{gameCenterChallengeImageId}",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Commits a Game Center challenge image once you send every part of the file with
    /// <see cref="UploadAssetAsync"/>. The commit sets only <c>uploaded</c> and carries no
    /// checksum.
    /// </summary>
    /// <param name="gameCenterChallengeImageId">The opaque resource ID of the Game Center challenge image.</param>
    /// <param name="request">The upload result to record.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the updated Game Center Challenge Images resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/patch-v1-gamecenterchallengeimages-_id_"/>
    public async Task<ResourceResponse<GameCenterChallengeImage>> UpdateGameCenterChallengeImageAsync(
        string gameCenterChallengeImageId,
        GameCenterChallengeImageUpdateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<GameCenterChallengeImage>>(
                path: $"/v1/gameCenterChallengeImages/{gameCenterChallengeImageId}",
                method: HttpMethod.Patch,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Deletes a Game Center challenge image, whether or not you finished uploading it.
    /// </summary>
    /// <param name="gameCenterChallengeImageId">The opaque resource ID of the Game Center challenge image.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task that completes once the App Store Connect API accepts the deletion.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/delete-v1-gamecenterchallengeimages-_id_"/>
    public async Task DeleteGameCenterChallengeImageAsync(
        string gameCenterChallengeImageId,
        CancellationToken cancellationToken = default)
    {
        await MakeRequestAsync<object>(
                path: $"/v1/gameCenterChallengeImages/{gameCenterChallengeImageId}",
                method: HttpMethod.Delete,
                queryParameters: null,
                body: null,
                parseResponse: false,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }
}
