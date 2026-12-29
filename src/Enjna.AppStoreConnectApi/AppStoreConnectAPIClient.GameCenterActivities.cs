using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Enjna.AppStoreConnectApi.Models;

namespace Enjna.AppStoreConnectApi;

public partial class AppStoreConnectAPIClient
{
    /// <summary>
    /// Lists the activities of a game.
    /// </summary>
    /// <param name="gameCenterDetailId">The opaque resource ID of the Game Center detail.</param>
    /// <param name="query">Optional query parameters such as fields, includes, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a list of Game Center Activities resources.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-gamecenterdetails-_id_-gamecenteractivities"/>
    public async Task<ResourceListResponse<GameCenterActivity>> ListActivitiesForGameCenterDetailAsync(
        string gameCenterDetailId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<GameCenterActivity>>(
                path: $"/v1/gameCenterDetails/{gameCenterDetailId}/gameCenterActivities",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the IDs of the activities of a game.
    /// </summary>
    /// <param name="gameCenterDetailId">The opaque resource ID of the Game Center detail.</param>
    /// <param name="query">Optional query parameters such as a paging limit.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource IDs of the activities.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-gamecenterdetails-_id_-relationships-gamecenteractivities"/>
    public async Task<ResourceListResponse<ResourceIdentifier>> ListActivityIdsForGameCenterDetailAsync(
        string gameCenterDetailId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<ResourceIdentifier>>(
                path: $"/v1/gameCenterDetails/{gameCenterDetailId}/relationships/gameCenterActivities",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the activities that a group of games shares.
    /// </summary>
    /// <param name="gameCenterGroupId">The opaque resource ID of the Game Center group.</param>
    /// <param name="query">Optional query parameters such as fields, includes, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a list of Game Center Activities resources.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-gamecentergroups-_id_-gamecenteractivities"/>
    public async Task<ResourceListResponse<GameCenterActivity>> ListActivitiesForGameCenterGroupAsync(
        string gameCenterGroupId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<GameCenterActivity>>(
                path: $"/v1/gameCenterGroups/{gameCenterGroupId}/gameCenterActivities",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the IDs of the activities that a group of games shares.
    /// </summary>
    /// <param name="gameCenterGroupId">The opaque resource ID of the Game Center group.</param>
    /// <param name="query">Optional query parameters such as a paging limit.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource IDs of the activities.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-gamecentergroups-_id_-relationships-gamecenteractivities"/>
    public async Task<ResourceListResponse<ResourceIdentifier>> ListActivityIdsForGameCenterGroupAsync(
        string gameCenterGroupId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<ResourceIdentifier>>(
                path: $"/v1/gameCenterGroups/{gameCenterGroupId}/relationships/gameCenterActivities",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Creates a Game Center activity for a game or a group of games. Create its first version in
    /// the same request, or later with <see cref="CreateGameCenterActivityVersionAsync"/>.
    /// </summary>
    /// <remarks>
    /// Unless it is a multiplayer activity, link it to a leaderboard, with
    /// <see cref="AddLeaderboardsToGameCenterActivityAsync"/> or
    /// <see cref="ReplaceActivityForGameCenterLeaderboardAsync"/>. App Review needs its version to
    /// have a default image and at least one localization.
    /// </remarks>
    /// <param name="request">The activity to create, and the game or group it belongs to.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the Game Center Activities resource you created.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/post-v1-gamecenteractivities"/>
    public async Task<ResourceResponse<GameCenterActivity>> CreateGameCenterActivityAsync(
        GameCenterActivityCreateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<GameCenterActivity>>(
                path: "/v1/gameCenterActivities",
                method: HttpMethod.Post,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads one Game Center activity.
    /// </summary>
    /// <param name="gameCenterActivityId">The opaque resource ID of the Game Center activity.</param>
    /// <param name="query">Optional query parameters such as fields, includes, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the Game Center Activities resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-gamecenteractivities-_id_"/>
    public async Task<ResourceResponse<GameCenterActivity>> GetGameCenterActivityAsync(
        string gameCenterActivityId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<GameCenterActivity>>(
                path: $"/v1/gameCenterActivities/{gameCenterActivityId}",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Changes a Game Center activity. The name and images that players see are in its versions.
    /// </summary>
    /// <param name="gameCenterActivityId">The opaque resource ID of the Game Center activity.</param>
    /// <param name="request">The attributes to change.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the updated Game Center Activities resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/patch-v1-gamecenteractivities-_id_"/>
    public async Task<ResourceResponse<GameCenterActivity>> UpdateGameCenterActivityAsync(
        string gameCenterActivityId,
        GameCenterActivityUpdateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<GameCenterActivity>>(
                path: $"/v1/gameCenterActivities/{gameCenterActivityId}",
                method: HttpMethod.Patch,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Deletes a Game Center activity.
    /// </summary>
    /// <param name="gameCenterActivityId">The opaque resource ID of the Game Center activity.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task that completes once the App Store Connect API accepts the deletion.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/delete-v1-gamecenteractivities-_id_"/>
    public async Task DeleteGameCenterActivityAsync(
        string gameCenterActivityId,
        CancellationToken cancellationToken = default)
    {
        await MakeRequestAsync<object>(
                path: $"/v1/gameCenterActivities/{gameCenterActivityId}",
                method: HttpMethod.Delete,
                queryParameters: null,
                body: null,
                parseResponse: false,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Links achievements to a Game Center activity.
    /// </summary>
    /// <param name="gameCenterActivityId">The opaque resource ID of the Game Center activity.</param>
    /// <param name="gameCenterAchievementIds">The opaque resource IDs of the achievements to add.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task that completes once the App Store Connect API accepts the change.</returns>
    /// <exception cref="ArgumentNullException">Thrown when the achievement IDs are <c>null</c>.</exception>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/post-v1-gamecenteractivities-_id_-relationships-achievementsv2"/>
    public async Task AddAchievementsToGameCenterActivityAsync(
        string gameCenterActivityId,
        string[] gameCenterAchievementIds,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(gameCenterAchievementIds);

        await MakeRequestAsync<object>(
                path: $"/v1/gameCenterActivities/{gameCenterActivityId}/relationships/achievementsV2",
                method: HttpMethod.Post,
                queryParameters: null,
                body: RelationshipDeclarationList.To("gameCenterAchievements", gameCenterAchievementIds),
                parseResponse: false,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Unlinks achievements from a Game Center activity. It doesn't delete the achievements.
    /// </summary>
    /// <param name="gameCenterActivityId">The opaque resource ID of the Game Center activity.</param>
    /// <param name="gameCenterAchievementIds">The opaque resource IDs of the achievements to remove.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task that completes once the App Store Connect API accepts the change.</returns>
    /// <exception cref="ArgumentNullException">Thrown when the achievement IDs are <c>null</c>.</exception>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/delete-v1-gamecenteractivities-_id_-relationships-achievementsv2"/>
    public async Task RemoveAchievementsFromGameCenterActivityAsync(
        string gameCenterActivityId,
        string[] gameCenterAchievementIds,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(gameCenterAchievementIds);

        await MakeRequestAsync<object>(
                path: $"/v1/gameCenterActivities/{gameCenterActivityId}/relationships/achievementsV2",
                method: HttpMethod.Delete,
                queryParameters: null,
                body: RelationshipDeclarationList.To("gameCenterAchievements", gameCenterAchievementIds),
                parseResponse: false,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Links leaderboards to a Game Center activity.
    /// </summary>
    /// <param name="gameCenterActivityId">The opaque resource ID of the Game Center activity.</param>
    /// <param name="gameCenterLeaderboardIds">The opaque resource IDs of the leaderboards to add.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task that completes once the App Store Connect API accepts the change.</returns>
    /// <exception cref="ArgumentNullException">Thrown when the leaderboard IDs are <c>null</c>.</exception>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/post-v1-gamecenteractivities-_id_-relationships-leaderboardsv2"/>
    public async Task AddLeaderboardsToGameCenterActivityAsync(
        string gameCenterActivityId,
        string[] gameCenterLeaderboardIds,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(gameCenterLeaderboardIds);

        await MakeRequestAsync<object>(
                path: $"/v1/gameCenterActivities/{gameCenterActivityId}/relationships/leaderboardsV2",
                method: HttpMethod.Post,
                queryParameters: null,
                body: RelationshipDeclarationList.To("gameCenterLeaderboards", gameCenterLeaderboardIds),
                parseResponse: false,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Unlinks leaderboards from a Game Center activity. It doesn't delete the leaderboards.
    /// </summary>
    /// <param name="gameCenterActivityId">The opaque resource ID of the Game Center activity.</param>
    /// <param name="gameCenterLeaderboardIds">The opaque resource IDs of the leaderboards to remove.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task that completes once the App Store Connect API accepts the change.</returns>
    /// <exception cref="ArgumentNullException">Thrown when the leaderboard IDs are <c>null</c>.</exception>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/delete-v1-gamecenteractivities-_id_-relationships-leaderboardsv2"/>
    public async Task RemoveLeaderboardsFromGameCenterActivityAsync(
        string gameCenterActivityId,
        string[] gameCenterLeaderboardIds,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(gameCenterLeaderboardIds);

        await MakeRequestAsync<object>(
                path: $"/v1/gameCenterActivities/{gameCenterActivityId}/relationships/leaderboardsV2",
                method: HttpMethod.Delete,
                queryParameters: null,
                body: RelationshipDeclarationList.To("gameCenterLeaderboards", gameCenterLeaderboardIds),
                parseResponse: false,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the versions of a Game Center activity.
    /// </summary>
    /// <param name="gameCenterActivityId">The opaque resource ID of the Game Center activity.</param>
    /// <param name="query">Optional query parameters such as fields, includes, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a list of Game Center Activity Versions resources.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-gamecenteractivities-_id_-versions"/>
    public async Task<ResourceListResponse<GameCenterActivityVersion>> ListVersionsForGameCenterActivityAsync(
        string gameCenterActivityId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<GameCenterActivityVersion>>(
                path: $"/v1/gameCenterActivities/{gameCenterActivityId}/versions",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the IDs of the versions of a Game Center activity.
    /// </summary>
    /// <param name="gameCenterActivityId">The opaque resource ID of the Game Center activity.</param>
    /// <param name="query">Optional query parameters such as a paging limit.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource IDs of the versions.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-gamecenteractivities-_id_-relationships-versions"/>
    public async Task<ResourceListResponse<ResourceIdentifier>> ListVersionIdsForGameCenterActivityAsync(
        string gameCenterActivityId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<ResourceIdentifier>>(
                path: $"/v1/gameCenterActivities/{gameCenterActivityId}/relationships/versions",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Creates a version of a Game Center activity, to change what players see of it. Add
    /// localizations with <see cref="CreateGameCenterActivityLocalizationAsync"/> and images with
    /// <see cref="CreateGameCenterActivityImageAsync"/>, then have App Review look at the version
    /// by adding it to a review submission with <see cref="CreateReviewSubmissionItemAsync"/>.
    /// </summary>
    /// <remarks>
    /// The new version starts with the default image of the one before it.
    /// </remarks>
    /// <param name="request">The version to create, and the activity it belongs to.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the Game Center Activity Versions resource you created.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/post-v1-gamecenteractivityversions"/>
    public async Task<ResourceResponse<GameCenterActivityVersion>> CreateGameCenterActivityVersionAsync(
        GameCenterActivityVersionCreateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<GameCenterActivityVersion>>(
                path: "/v1/gameCenterActivityVersions",
                method: HttpMethod.Post,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads one version of a Game Center activity, including where it sits in review.
    /// </summary>
    /// <param name="gameCenterActivityVersionId">The opaque resource ID of the Game Center activity version.</param>
    /// <param name="query">Optional query parameters such as fields, includes, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the Game Center Activity Versions resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-gamecenteractivityversions-_id_"/>
    public async Task<ResourceResponse<GameCenterActivityVersion>> GetGameCenterActivityVersionAsync(
        string gameCenterActivityVersionId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<GameCenterActivityVersion>>(
                path: $"/v1/gameCenterActivityVersions/{gameCenterActivityVersionId}",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Changes the web page a Game Center activity version falls back to on older systems.
    /// </summary>
    /// <param name="gameCenterActivityVersionId">The opaque resource ID of the Game Center activity version.</param>
    /// <param name="request">The new fallback URL.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the updated Game Center Activity Versions resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/patch-v1-gamecenteractivityversions-_id_"/>
    public async Task<ResourceResponse<GameCenterActivityVersion>> UpdateGameCenterActivityVersionAsync(
        string gameCenterActivityVersionId,
        GameCenterActivityVersionUpdateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<GameCenterActivityVersion>>(
                path: $"/v1/gameCenterActivityVersions/{gameCenterActivityVersionId}",
                method: HttpMethod.Patch,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads the image that a Game Center activity version shows in every locale without one of its
    /// own.
    /// </summary>
    /// <param name="gameCenterActivityVersionId">The opaque resource ID of the Game Center activity version.</param>
    /// <param name="query">Optional query parameters such as fields.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the Game Center Activity Images resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-gamecenteractivityversions-_id_-defaultimage"/>
    public async Task<ResourceResponse<GameCenterActivityImage>> GetDefaultImageForGameCenterActivityVersionAsync(
        string gameCenterActivityVersionId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<GameCenterActivityImage>>(
                path: $"/v1/gameCenterActivityVersions/{gameCenterActivityVersionId}/defaultImage",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads the ID of the default image of a Game Center activity version.
    /// </summary>
    /// <param name="gameCenterActivityVersionId">The opaque resource ID of the Game Center activity version.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource ID of the image.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-gamecenteractivityversions-_id_-relationships-defaultimage"/>
    public async Task<ResourceResponse<ResourceIdentifier>> GetDefaultImageIdForGameCenterActivityVersionAsync(
        string gameCenterActivityVersionId,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<ResourceIdentifier>>(
                path: $"/v1/gameCenterActivityVersions/{gameCenterActivityVersionId}/relationships/defaultImage",
                method: HttpMethod.Get,
                queryParameters: null,
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the localizations of a Game Center activity version, one for each locale.
    /// </summary>
    /// <param name="gameCenterActivityVersionId">The opaque resource ID of the Game Center activity version.</param>
    /// <param name="query">Optional query parameters such as fields, includes, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a list of Game Center Activity Localizations resources.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-gamecenteractivityversions-_id_-localizations"/>
    public async Task<ResourceListResponse<GameCenterActivityLocalization>> ListLocalizationsForGameCenterActivityVersionAsync(
        string gameCenterActivityVersionId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<GameCenterActivityLocalization>>(
                path: $"/v1/gameCenterActivityVersions/{gameCenterActivityVersionId}/localizations",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the IDs of the localizations of a Game Center activity version.
    /// </summary>
    /// <param name="gameCenterActivityVersionId">The opaque resource ID of the Game Center activity version.</param>
    /// <param name="query">Optional query parameters such as a paging limit.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource IDs of the localizations.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-gamecenteractivityversions-_id_-relationships-localizations"/>
    public async Task<ResourceListResponse<ResourceIdentifier>> ListLocalizationIdsForGameCenterActivityVersionAsync(
        string gameCenterActivityVersionId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<ResourceIdentifier>>(
                path: $"/v1/gameCenterActivityVersions/{gameCenterActivityVersionId}/relationships/localizations",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Adds the name and description players see for an activity in one locale to a version of it.
    /// </summary>
    /// <param name="request">The localization to create, and the version it belongs to.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the Game Center Activity Localizations resource you created.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/post-v1-gamecenteractivitylocalizations"/>
    public async Task<ResourceResponse<GameCenterActivityLocalization>> CreateGameCenterActivityLocalizationAsync(
        GameCenterActivityLocalizationCreateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<GameCenterActivityLocalization>>(
                path: "/v1/gameCenterActivityLocalizations",
                method: HttpMethod.Post,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads the name and description players see for an activity in one locale.
    /// </summary>
    /// <param name="gameCenterActivityLocalizationId">The opaque resource ID of the Game Center activity localization.</param>
    /// <param name="query">Optional query parameters such as fields and includes.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the Game Center Activity Localizations resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-gamecenteractivitylocalizations-_id_"/>
    public async Task<ResourceResponse<GameCenterActivityLocalization>> GetGameCenterActivityLocalizationAsync(
        string gameCenterActivityLocalizationId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<GameCenterActivityLocalization>>(
                path: $"/v1/gameCenterActivityLocalizations/{gameCenterActivityLocalizationId}",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Changes the name and description players see for an activity in one locale.
    /// </summary>
    /// <param name="gameCenterActivityLocalizationId">The opaque resource ID of the Game Center activity localization.</param>
    /// <param name="request">The changes to apply.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the updated Game Center Activity Localizations resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/patch-v1-gamecenteractivitylocalizations-_id_"/>
    public async Task<ResourceResponse<GameCenterActivityLocalization>> UpdateGameCenterActivityLocalizationAsync(
        string gameCenterActivityLocalizationId,
        GameCenterActivityLocalizationUpdateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<GameCenterActivityLocalization>>(
                path: $"/v1/gameCenterActivityLocalizations/{gameCenterActivityLocalizationId}",
                method: HttpMethod.Patch,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Deletes the name and description players see for an activity in one locale.
    /// </summary>
    /// <param name="gameCenterActivityLocalizationId">The opaque resource ID of the Game Center activity localization.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task that completes once the App Store Connect API accepts the deletion.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/delete-v1-gamecenteractivitylocalizations-_id_"/>
    public async Task DeleteGameCenterActivityLocalizationAsync(
        string gameCenterActivityLocalizationId,
        CancellationToken cancellationToken = default)
    {
        await MakeRequestAsync<object>(
                path: $"/v1/gameCenterActivityLocalizations/{gameCenterActivityLocalizationId}",
                method: HttpMethod.Delete,
                queryParameters: null,
                body: null,
                parseResponse: false,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads the image of a Game Center activity localization.
    /// </summary>
    /// <param name="gameCenterActivityLocalizationId">The opaque resource ID of the Game Center activity localization.</param>
    /// <param name="query">Optional query parameters such as fields.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the Game Center Activity Images resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-gamecenteractivitylocalizations-_id_-image"/>
    public async Task<ResourceResponse<GameCenterActivityImage>> GetImageForGameCenterActivityLocalizationAsync(
        string gameCenterActivityLocalizationId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<GameCenterActivityImage>>(
                path: $"/v1/gameCenterActivityLocalizations/{gameCenterActivityLocalizationId}/image",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads the ID of the image of a Game Center activity localization.
    /// </summary>
    /// <param name="gameCenterActivityLocalizationId">The opaque resource ID of the Game Center activity localization.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource ID of the image.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-gamecenteractivitylocalizations-_id_-relationships-image"/>
    public async Task<ResourceResponse<ResourceIdentifier>> GetImageIdForGameCenterActivityLocalizationAsync(
        string gameCenterActivityLocalizationId,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<ResourceIdentifier>>(
                path: $"/v1/gameCenterActivityLocalizations/{gameCenterActivityLocalizationId}/relationships/image",
                method: HttpMethod.Get,
                queryParameters: null,
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reserves the image players see for an activity in every locale, or in one of them. The
    /// response carries the upload operations that say how to split the file and where to send each
    /// part. Send them with <see cref="UploadAssetAsync"/>, then commit the image with
    /// <see cref="UpdateGameCenterActivityImageAsync"/>.
    /// </summary>
    /// <param name="request">The image to reserve, with its file name, its size, and the version or the localization it belongs to.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the Game Center Activity Images resource you created.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/post-v1-gamecenteractivityimages"/>
    public async Task<ResourceResponse<GameCenterActivityImage>> CreateGameCenterActivityImageAsync(
        GameCenterActivityImageCreateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<GameCenterActivityImage>>(
                path: "/v1/gameCenterActivityImages",
                method: HttpMethod.Post,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads one Game Center activity image, including how far its upload got.
    /// </summary>
    /// <param name="gameCenterActivityImageId">The opaque resource ID of the Game Center activity image.</param>
    /// <param name="query">Optional query parameters such as fields.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the Game Center Activity Images resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-gamecenteractivityimages-_id_"/>
    public async Task<ResourceResponse<GameCenterActivityImage>> GetGameCenterActivityImageAsync(
        string gameCenterActivityImageId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<GameCenterActivityImage>>(
                path: $"/v1/gameCenterActivityImages/{gameCenterActivityImageId}",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Commits a Game Center activity image once you send every part of the file with
    /// <see cref="UploadAssetAsync"/>. The commit sets only <c>uploaded</c> and carries no
    /// checksum.
    /// </summary>
    /// <param name="gameCenterActivityImageId">The opaque resource ID of the Game Center activity image.</param>
    /// <param name="request">The upload result to record.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the updated Game Center Activity Images resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/patch-v1-gamecenteractivityimages-_id_"/>
    public async Task<ResourceResponse<GameCenterActivityImage>> UpdateGameCenterActivityImageAsync(
        string gameCenterActivityImageId,
        GameCenterActivityImageUpdateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<GameCenterActivityImage>>(
                path: $"/v1/gameCenterActivityImages/{gameCenterActivityImageId}",
                method: HttpMethod.Patch,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Deletes a Game Center activity image, whether or not you finished uploading it.
    /// </summary>
    /// <param name="gameCenterActivityImageId">The opaque resource ID of the Game Center activity image.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task that completes once the App Store Connect API accepts the deletion.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/delete-v1-gamecenteractivityimages-_id_"/>
    public async Task DeleteGameCenterActivityImageAsync(
        string gameCenterActivityImageId,
        CancellationToken cancellationToken = default)
    {
        await MakeRequestAsync<object>(
                path: $"/v1/gameCenterActivityImages/{gameCenterActivityImageId}",
                method: HttpMethod.Delete,
                queryParameters: null,
                body: null,
                parseResponse: false,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }
}
