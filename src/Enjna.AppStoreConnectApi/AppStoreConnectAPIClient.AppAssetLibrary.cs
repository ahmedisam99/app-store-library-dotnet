using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Enjna.AppStoreConnectApi.Models;

namespace Enjna.AppStoreConnectApi;

public partial class AppStoreConnectAPIClient
{
    /// <summary>
    /// Reads the asset library of an app. Relate every image and video you upload to its ID, which
    /// never changes.
    /// </summary>
    /// <param name="appId">The opaque resource ID of the app.</param>
    /// <param name="query">Optional query parameters such as fields.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the App Asset Libraries resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-apps-_id_-assetlibrary"/>
    public async Task<ResourceResponse<AppAssetLibrary>> GetAppAssetLibraryForAppAsync(
        string appId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<AppAssetLibrary>>(
                path: $"/v1/apps/{appId}/assetLibrary",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads the ID of the asset library of an app.
    /// </summary>
    /// <param name="appId">The opaque resource ID of the app.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource ID of the asset library.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-apps-_id_-relationships-assetlibrary"/>
    public async Task<ResourceResponse<ResourceIdentifier>> GetAppAssetLibraryIdForAppAsync(
        string appId,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<ResourceIdentifier>>(
                path: $"/v1/apps/{appId}/relationships/assetLibrary",
                method: HttpMethod.Get,
                queryParameters: null,
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads one asset library. It only links to its images and videos, which have reads of their
    /// own.
    /// </summary>
    /// <param name="appAssetLibraryId">The opaque resource ID of the asset library.</param>
    /// <param name="query">Optional query parameters such as fields.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the App Asset Libraries resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-appassetlibraries-_id_"/>
    public async Task<ResourceResponse<AppAssetLibrary>> GetAppAssetLibraryAsync(
        string appAssetLibraryId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<AppAssetLibrary>>(
                path: $"/v1/appAssetLibraries/{appAssetLibraryId}",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the images in an asset library. Filter on the <c>state</c> <c>AWAITING_UPLOAD</c> to
    /// find reservations that were never finished.
    /// </summary>
    /// <param name="appAssetLibraryId">The opaque resource ID of the asset library.</param>
    /// <param name="query">Optional query parameters such as filters, sorting, fields, includes, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a list of App Asset Library Images resources.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-appassetlibraries-_id_-images"/>
    public async Task<ResourceListResponse<AppAssetLibraryImage>> ListImagesForAppAssetLibraryAsync(
        string appAssetLibraryId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<AppAssetLibraryImage>>(
                path: $"/v1/appAssetLibraries/{appAssetLibraryId}/images",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the IDs of the images in an asset library.
    /// </summary>
    /// <param name="appAssetLibraryId">The opaque resource ID of the asset library.</param>
    /// <param name="query">Optional query parameters such as a paging limit.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource IDs of the images.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-appassetlibraries-_id_-relationships-images"/>
    public async Task<ResourceListResponse<ResourceIdentifier>> ListImageIdsForAppAssetLibraryAsync(
        string appAssetLibraryId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<ResourceIdentifier>>(
                path: $"/v1/appAssetLibraries/{appAssetLibraryId}/relationships/images",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the videos in an asset library. Filter on the <c>state</c> <c>AWAITING_UPLOAD</c> to
    /// find reservations that were never finished.
    /// </summary>
    /// <param name="appAssetLibraryId">The opaque resource ID of the asset library.</param>
    /// <param name="query">Optional query parameters such as filters, sorting, fields, includes, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a list of App Asset Library Videos resources.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-appassetlibraries-_id_-videos"/>
    public async Task<ResourceListResponse<AppAssetLibraryVideo>> ListVideosForAppAssetLibraryAsync(
        string appAssetLibraryId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<AppAssetLibraryVideo>>(
                path: $"/v1/appAssetLibraries/{appAssetLibraryId}/videos",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the IDs of the videos in an asset library.
    /// </summary>
    /// <param name="appAssetLibraryId">The opaque resource ID of the asset library.</param>
    /// <param name="query">Optional query parameters such as a paging limit.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource IDs of the videos.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-appassetlibraries-_id_-relationships-videos"/>
    public async Task<ResourceListResponse<ResourceIdentifier>> ListVideoIdsForAppAssetLibraryAsync(
        string appAssetLibraryId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<ResourceIdentifier>>(
                path: $"/v1/appAssetLibraries/{appAssetLibraryId}/relationships/videos",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reserves an image in an asset library. Send the file to the upload operations in the
    /// response with <see cref="UploadAssetAsync"/>, then commit it with
    /// <see cref="UpdateAppAssetLibraryImageAsync"/>.
    /// </summary>
    /// <param name="request">The image to reserve, and the library it belongs to.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the App Asset Library Images resource you created, and its upload operations.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/post-v1-appassetlibraryimages"/>
    public async Task<ResourceResponse<AppAssetLibraryImage>> CreateAppAssetLibraryImageAsync(
        AppAssetLibraryImageCreateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<AppAssetLibraryImage>>(
                path: "/v1/appAssetLibraryImages",
                method: HttpMethod.Post,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads an image. After you commit the upload, read it until its state is no longer
    /// <c>UPLOAD_COMPLETE</c>, which takes from a few seconds to a few minutes.
    /// </summary>
    /// <param name="appAssetLibraryImageId">The opaque resource ID of the image.</param>
    /// <param name="query">Optional query parameters such as fields, includes, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the App Asset Library Images resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-appassetlibraryimages-_id_"/>
    public async Task<ResourceResponse<AppAssetLibraryImage>> GetAppAssetLibraryImageAsync(
        string appAssetLibraryImageId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<AppAssetLibraryImage>>(
                path: $"/v1/appAssetLibraryImages/{appAssetLibraryImageId}",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Commits the upload of an image, or changes or archives one.
    /// </summary>
    /// <remarks>
    /// You can't change the file once you commit it: upload another image, and replace the
    /// placements of this one.
    /// </remarks>
    /// <param name="appAssetLibraryImageId">The opaque resource ID of the image.</param>
    /// <param name="request">The attributes to change.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the updated App Asset Library Images resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/patch-v1-appassetlibraryimages-_id_"/>
    public async Task<ResourceResponse<AppAssetLibraryImage>> UpdateAppAssetLibraryImageAsync(
        string appAssetLibraryImageId,
        AppAssetLibraryImageUpdateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<AppAssetLibraryImage>>(
                path: $"/v1/appAssetLibraryImages/{appAssetLibraryImageId}",
                method: HttpMethod.Patch,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Deletes an image. Delete its placements first, since Apple refuses to delete an image that
    /// has any.
    /// </summary>
    /// <param name="appAssetLibraryImageId">The opaque resource ID of the image to delete.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task that completes once the App Store Connect API accepted the deletion.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/delete-v1-appassetlibraryimages-_id_"/>
    public async Task DeleteAppAssetLibraryImageAsync(
        string appAssetLibraryImageId,
        CancellationToken cancellationToken = default)
    {
        await MakeRequestAsync<object>(
                path: $"/v1/appAssetLibraryImages/{appAssetLibraryImageId}",
                method: HttpMethod.Delete,
                queryParameters: null,
                body: null,
                parseResponse: false,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the placements of an image.
    /// </summary>
    /// <param name="appAssetLibraryImageId">The opaque resource ID of the image.</param>
    /// <param name="query">Optional query parameters such as filters, sorting, fields, includes, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a list of App Asset Library Placements resources.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-appassetlibraryimages-_id_-placements"/>
    public async Task<ResourceListResponse<AppAssetLibraryPlacement>> ListPlacementsForAppAssetLibraryImageAsync(
        string appAssetLibraryImageId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<AppAssetLibraryPlacement>>(
                path: $"/v1/appAssetLibraryImages/{appAssetLibraryImageId}/placements",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the IDs of the placements of an image.
    /// </summary>
    /// <param name="appAssetLibraryImageId">The opaque resource ID of the image.</param>
    /// <param name="query">Optional query parameters such as a paging limit.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource IDs of the placements.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-appassetlibraryimages-_id_-relationships-placements"/>
    public async Task<ResourceListResponse<ResourceIdentifier>> ListPlacementIdsForAppAssetLibraryImageAsync(
        string appAssetLibraryImageId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<ResourceIdentifier>>(
                path: $"/v1/appAssetLibraryImages/{appAssetLibraryImageId}/relationships/placements",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reserves a video in an asset library. Send the file to the upload operations in the response
    /// with <see cref="UploadAssetAsync"/>, then commit it with
    /// <see cref="UpdateAppAssetLibraryVideoAsync"/>.
    /// </summary>
    /// <param name="request">The video to reserve, and the library it belongs to.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the App Asset Library Videos resource you created, and its upload operations.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/post-v1-appassetlibraryvideos"/>
    public async Task<ResourceResponse<AppAssetLibraryVideo>> CreateAppAssetLibraryVideoAsync(
        AppAssetLibraryVideoCreateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<AppAssetLibraryVideo>>(
                path: "/v1/appAssetLibraryVideos",
                method: HttpMethod.Post,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads a video. After you commit the upload, read it until its state is no longer
    /// <c>UPLOAD_COMPLETE</c>, which takes from a few seconds to a few minutes.
    /// </summary>
    /// <param name="appAssetLibraryVideoId">The opaque resource ID of the video.</param>
    /// <param name="query">Optional query parameters such as fields, includes, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the App Asset Library Videos resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-appassetlibraryvideos-_id_"/>
    public async Task<ResourceResponse<AppAssetLibraryVideo>> GetAppAssetLibraryVideoAsync(
        string appAssetLibraryVideoId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<AppAssetLibraryVideo>>(
                path: $"/v1/appAssetLibraryVideos/{appAssetLibraryVideoId}",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Commits the upload of a video, or changes or archives one.
    /// </summary>
    /// <remarks>
    /// You can't change the file once you commit it: upload another video, and replace the
    /// placements of this one.
    /// </remarks>
    /// <param name="appAssetLibraryVideoId">The opaque resource ID of the video.</param>
    /// <param name="request">The attributes to change.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the updated App Asset Library Videos resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/patch-v1-appassetlibraryvideos-_id_"/>
    public async Task<ResourceResponse<AppAssetLibraryVideo>> UpdateAppAssetLibraryVideoAsync(
        string appAssetLibraryVideoId,
        AppAssetLibraryVideoUpdateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<AppAssetLibraryVideo>>(
                path: $"/v1/appAssetLibraryVideos/{appAssetLibraryVideoId}",
                method: HttpMethod.Patch,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Deletes a video. Delete its placements first, since Apple refuses to delete a video that has
    /// any.
    /// </summary>
    /// <param name="appAssetLibraryVideoId">The opaque resource ID of the video to delete.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task that completes once the App Store Connect API accepted the deletion.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/delete-v1-appassetlibraryvideos-_id_"/>
    public async Task DeleteAppAssetLibraryVideoAsync(
        string appAssetLibraryVideoId,
        CancellationToken cancellationToken = default)
    {
        await MakeRequestAsync<object>(
                path: $"/v1/appAssetLibraryVideos/{appAssetLibraryVideoId}",
                method: HttpMethod.Delete,
                queryParameters: null,
                body: null,
                parseResponse: false,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the placements of a video.
    /// </summary>
    /// <param name="appAssetLibraryVideoId">The opaque resource ID of the video.</param>
    /// <param name="query">Optional query parameters such as filters, sorting, fields, includes, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a list of App Asset Library Placements resources.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-appassetlibraryvideos-_id_-placements"/>
    public async Task<ResourceListResponse<AppAssetLibraryPlacement>> ListPlacementsForAppAssetLibraryVideoAsync(
        string appAssetLibraryVideoId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<AppAssetLibraryPlacement>>(
                path: $"/v1/appAssetLibraryVideos/{appAssetLibraryVideoId}/placements",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the IDs of the placements of a video.
    /// </summary>
    /// <param name="appAssetLibraryVideoId">The opaque resource ID of the video.</param>
    /// <param name="query">Optional query parameters such as a paging limit.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource IDs of the placements.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-appassetlibraryvideos-_id_-relationships-placements"/>
    public async Task<ResourceListResponse<ResourceIdentifier>> ListPlacementIdsForAppAssetLibraryVideoAsync(
        string appAssetLibraryVideoId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<ResourceIdentifier>>(
                path: $"/v1/appAssetLibraryVideos/{appAssetLibraryVideoId}/relationships/placements",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Shows a library image or video on an App Store surface. The same asset can have many
    /// placements.
    /// </summary>
    /// <param name="request">What to show, and where.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the App Asset Library Placements resource you created.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/post-v1-appassetlibraryplacements"/>
    public async Task<ResourceResponse<AppAssetLibraryPlacement>> CreateAppAssetLibraryPlacementAsync(
        AppAssetLibraryPlacementCreateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<AppAssetLibraryPlacement>>(
                path: "/v1/appAssetLibraryPlacements",
                method: HttpMethod.Post,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads one placement.
    /// </summary>
    /// <param name="appAssetLibraryPlacementId">The opaque resource ID of the placement.</param>
    /// <param name="query">Optional query parameters such as fields and includes.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the App Asset Library Placements resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-appassetlibraryplacements-_id_"/>
    public async Task<ResourceResponse<AppAssetLibraryPlacement>> GetAppAssetLibraryPlacementAsync(
        string appAssetLibraryPlacementId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<AppAssetLibraryPlacement>>(
                path: $"/v1/appAssetLibraryPlacements/{appAssetLibraryPlacementId}",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Deletes a placement. The image or video stays in the library, along with its other
    /// placements.
    /// </summary>
    /// <param name="appAssetLibraryPlacementId">The opaque resource ID of the placement to delete.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task that completes once the App Store Connect API accepted the deletion.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/delete-v1-appassetlibraryplacements-_id_"/>
    public async Task DeleteAppAssetLibraryPlacementAsync(
        string appAssetLibraryPlacementId,
        CancellationToken cancellationToken = default)
    {
        await MakeRequestAsync<object>(
                path: $"/v1/appAssetLibraryPlacements/{appAssetLibraryPlacementId}",
                method: HttpMethod.Delete,
                queryParameters: null,
                body: null,
                parseResponse: false,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Sets the order one localization shows the placements of one group in. To read the order
    /// back, list the placements of the localization, sorted by <c>placementGroupPosition</c>.
    /// </summary>
    /// <param name="request">The placements in their order, and the group and localization they belong to.</param>
    /// <param name="query">Optional query parameters such as fields, the <c>orderedPlacements</c> include, and its limit.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the App Asset Library Placement Ordering Requests resource you created.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/post-v1-appassetlibraryplacementorderingrequests"/>
    public async Task<ResourceResponse<AppAssetLibraryPlacementOrderingRequest>> CreateAppAssetLibraryPlacementOrderingRequestAsync(
        AppAssetLibraryPlacementOrderingRequestCreateRequest request,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<AppAssetLibraryPlacementOrderingRequest>>(
                path: "/v1/appAssetLibraryPlacementOrderingRequests",
                method: HttpMethod.Post,
                queryParameters: query?.ToQueryParameters(),
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads the catalog of the files, placement groups and limits the asset library accepts. It is
    /// large, and Apple returns it as a single resource, so ask for only the <c>fields</c> you
    /// need.
    /// </summary>
    /// <param name="query">Optional query parameters such as filters and fields.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a list with one App Asset Library Reference Data resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-appassetlibraryrefdata"/>
    public async Task<ResourceListResponse<AppAssetLibraryRefDatum>> ListAppAssetLibraryRefDataAsync(
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<AppAssetLibraryRefDatum>>(
                path: "/v1/appAssetLibraryRefData",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads one reference data resource by its ID.
    /// </summary>
    /// <param name="appAssetLibraryRefDatumId">The opaque resource ID of the reference data.</param>
    /// <param name="query">Optional query parameters such as fields.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the App Asset Library Reference Data resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-appassetlibraryrefdata-_id_"/>
    public async Task<ResourceResponse<AppAssetLibraryRefDatum>> GetAppAssetLibraryRefDatumAsync(
        string appAssetLibraryRefDatumId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<AppAssetLibraryRefDatum>>(
                path: $"/v1/appAssetLibraryRefData/{appAssetLibraryRefDatumId}",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the images and videos placed on an App Store version localization. Sort by
    /// <c>placementGroupPosition</c> to get them in the order they appear.
    /// </summary>
    /// <param name="appStoreVersionLocalizationId">The opaque resource ID of the localization.</param>
    /// <param name="query">Optional query parameters such as filters, sorting, fields, includes, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a list of App Asset Library Placements resources.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-appstoreversionlocalizations-_id_-placements"/>
    public async Task<ResourceListResponse<AppAssetLibraryPlacement>> ListPlacementsForAppStoreVersionLocalizationAsync(
        string appStoreVersionLocalizationId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<AppAssetLibraryPlacement>>(
                path: $"/v1/appStoreVersionLocalizations/{appStoreVersionLocalizationId}/placements",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the IDs of the placements on an App Store version localization.
    /// </summary>
    /// <param name="appStoreVersionLocalizationId">The opaque resource ID of the localization.</param>
    /// <param name="query">Optional query parameters such as a paging limit.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource IDs of the placements.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-appstoreversionlocalizations-_id_-relationships-placements"/>
    public async Task<ResourceListResponse<ResourceIdentifier>> ListPlacementIdsForAppStoreVersionLocalizationAsync(
        string appStoreVersionLocalizationId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<ResourceIdentifier>>(
                path: $"/v1/appStoreVersionLocalizations/{appStoreVersionLocalizationId}/relationships/placements",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the images and videos placed on a custom product page localization. Sort by
    /// <c>placementGroupPosition</c> to get them in the order they appear.
    /// </summary>
    /// <param name="appCustomProductPageLocalizationId">The opaque resource ID of the localization.</param>
    /// <param name="query">Optional query parameters such as filters, sorting, fields, includes, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a list of App Asset Library Placements resources.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-appcustomproductpagelocalizations-_id_-placements"/>
    public async Task<ResourceListResponse<AppAssetLibraryPlacement>> ListPlacementsForAppCustomProductPageLocalizationAsync(
        string appCustomProductPageLocalizationId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<AppAssetLibraryPlacement>>(
                path: $"/v1/appCustomProductPageLocalizations/{appCustomProductPageLocalizationId}/placements",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the IDs of the placements on a custom product page localization.
    /// </summary>
    /// <param name="appCustomProductPageLocalizationId">The opaque resource ID of the localization.</param>
    /// <param name="query">Optional query parameters such as a paging limit.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource IDs of the placements.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-appcustomproductpagelocalizations-_id_-relationships-placements"/>
    public async Task<ResourceListResponse<ResourceIdentifier>> ListPlacementIdsForAppCustomProductPageLocalizationAsync(
        string appCustomProductPageLocalizationId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<ResourceIdentifier>>(
                path: $"/v1/appCustomProductPageLocalizations/{appCustomProductPageLocalizationId}/relationships/placements",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the images and videos placed on a product page optimization treatment localization.
    /// Sort by <c>placementGroupPosition</c> to get them in the order they appear.
    /// </summary>
    /// <param name="appStoreVersionExperimentTreatmentLocalizationId">The opaque resource ID of the localization.</param>
    /// <param name="query">Optional query parameters such as filters, sorting, fields, includes, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a list of App Asset Library Placements resources.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-appstoreversionexperimenttreatmentlocalizations-_id_-placements"/>
    public async Task<ResourceListResponse<AppAssetLibraryPlacement>> ListPlacementsForAppStoreVersionExperimentTreatmentLocalizationAsync(
        string appStoreVersionExperimentTreatmentLocalizationId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<AppAssetLibraryPlacement>>(
                path: $"/v1/appStoreVersionExperimentTreatmentLocalizations/{appStoreVersionExperimentTreatmentLocalizationId}/placements",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the IDs of the placements on a product page optimization treatment localization.
    /// </summary>
    /// <param name="appStoreVersionExperimentTreatmentLocalizationId">The opaque resource ID of the localization.</param>
    /// <param name="query">Optional query parameters such as a paging limit.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource IDs of the placements.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-appstoreversionexperimenttreatmentlocalizations-_id_-relationships-placements"/>
    public async Task<ResourceListResponse<ResourceIdentifier>> ListPlacementIdsForAppStoreVersionExperimentTreatmentLocalizationAsync(
        string appStoreVersionExperimentTreatmentLocalizationId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<ResourceIdentifier>>(
                path: $"/v1/appStoreVersionExperimentTreatmentLocalizations/{appStoreVersionExperimentTreatmentLocalizationId}/relationships/placements",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the images and videos placed on an in-app event localization.
    /// </summary>
    /// <param name="appEventLocalizationId">The opaque resource ID of the localization.</param>
    /// <param name="query">Optional query parameters such as filters, sorting, fields, includes, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a list of App Asset Library Placements resources.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-appeventlocalizations-_id_-placements"/>
    public async Task<ResourceListResponse<AppAssetLibraryPlacement>> ListPlacementsForAppEventLocalizationAsync(
        string appEventLocalizationId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<AppAssetLibraryPlacement>>(
                path: $"/v1/appEventLocalizations/{appEventLocalizationId}/placements",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the IDs of the placements on an in-app event localization.
    /// </summary>
    /// <param name="appEventLocalizationId">The opaque resource ID of the localization.</param>
    /// <param name="query">Optional query parameters such as a paging limit.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource IDs of the placements.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-appeventlocalizations-_id_-relationships-placements"/>
    public async Task<ResourceListResponse<ResourceIdentifier>> ListPlacementIdsForAppEventLocalizationAsync(
        string appEventLocalizationId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<ResourceIdentifier>>(
                path: $"/v1/appEventLocalizations/{appEventLocalizationId}/relationships/placements",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }
}
