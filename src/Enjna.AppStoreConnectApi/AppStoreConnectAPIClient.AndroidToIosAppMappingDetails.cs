using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Enjna.AppStoreConnectApi.Models;

namespace Enjna.AppStoreConnectApi;

public partial class AppStoreConnectAPIClient
{
    /// <summary>
    /// Lists the Android apps that map to an iOS app.
    /// </summary>
    /// <param name="appId">The opaque resource ID of the app.</param>
    /// <param name="query">Optional query parameters such as fields and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a list of Android to iOS App Mapping Details resources.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-apps-_id_-androidtoiosappmappingdetails"/>
    public async Task<ResourceListResponse<AndroidToIosAppMappingDetail>> ListAndroidToIosAppMappingDetailsForAppAsync(
        string appId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<AndroidToIosAppMappingDetail>>(
                path: $"/v1/apps/{appId}/androidToIosAppMappingDetails",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the IDs of the Android apps that map to an iOS app.
    /// </summary>
    /// <param name="appId">The opaque resource ID of the app.</param>
    /// <param name="query">Optional query parameters such as a paging limit.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource IDs of the mappings.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-apps-_id_-relationships-androidtoiosappmappingdetails"/>
    public async Task<ResourceListResponse<ResourceIdentifier>> ListAndroidToIosAppMappingDetailIdsForAppAsync(
        string appId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<ResourceIdentifier>>(
                path: $"/v1/apps/{appId}/relationships/androidToIosAppMappingDetails",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Maps an Android app to an iOS app, so that a person who moves from Android to an iPhone gets
    /// the iOS app and their data.
    /// </summary>
    /// <remarks>
    /// The iOS app has to use AppMigrationKit, and you have to set up the transfer with Google too.
    /// App Store Connect Help says an app can have five of these, and only one for an app on Google
    /// Play.
    /// </remarks>
    /// <param name="request">The Android app, with the iOS app it maps to.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the Android to iOS App Mapping Details resource you created.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/post-v1-androidtoiosappmappingdetails"/>
    public async Task<ResourceResponse<AndroidToIosAppMappingDetail>> CreateAndroidToIosAppMappingDetailAsync(
        AndroidToIosAppMappingDetailCreateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<AndroidToIosAppMappingDetail>>(
                path: "/v1/androidToIosAppMappingDetails",
                method: HttpMethod.Post,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads a single mapping of an Android app to an iOS app.
    /// </summary>
    /// <param name="androidToIosAppMappingDetailId">The opaque resource ID of the mapping.</param>
    /// <param name="query">Optional query parameters such as fields.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a single Android to iOS App Mapping Details resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-androidtoiosappmappingdetails-_id_"/>
    public async Task<ResourceResponse<AndroidToIosAppMappingDetail>> GetAndroidToIosAppMappingDetailAsync(
        string androidToIosAppMappingDetailId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<AndroidToIosAppMappingDetail>>(
                path: $"/v1/androidToIosAppMappingDetails/{androidToIosAppMappingDetailId}",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Changes the mapping of an Android app to an iOS app, such as after you change the key that
    /// signs the Android app.
    /// </summary>
    /// <param name="androidToIosAppMappingDetailId">The opaque resource ID of the mapping.</param>
    /// <param name="request">The changes to apply.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the updated Android to iOS App Mapping Details resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/patch-v1-androidtoiosappmappingdetails-_id_"/>
    public async Task<ResourceResponse<AndroidToIosAppMappingDetail>> UpdateAndroidToIosAppMappingDetailAsync(
        string androidToIosAppMappingDetailId,
        AndroidToIosAppMappingDetailUpdateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<AndroidToIosAppMappingDetail>>(
                path: $"/v1/androidToIosAppMappingDetails/{androidToIosAppMappingDetailId}",
                method: HttpMethod.Patch,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Deletes the mapping of an Android app to an iOS app, so people who move to an iPhone don't
    /// get the iOS app through it anymore.
    /// </summary>
    /// <remarks>
    /// Apple doesn't say when this takes effect.
    /// </remarks>
    /// <param name="androidToIosAppMappingDetailId">The opaque resource ID of the mapping.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task that completes once the App Store Connect API accepts the deletion.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/delete-v1-androidtoiosappmappingdetails-_id_"/>
    public async Task DeleteAndroidToIosAppMappingDetailAsync(
        string androidToIosAppMappingDetailId,
        CancellationToken cancellationToken = default)
    {
        await MakeRequestAsync<object>(
                path: $"/v1/androidToIosAppMappingDetails/{androidToIosAppMappingDetailId}",
                method: HttpMethod.Delete,
                queryParameters: null,
                body: null,
                parseResponse: false,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }
}
