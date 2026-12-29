using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Enjna.AppStoreConnectApi.Models;

namespace Enjna.AppStoreConnectApi;

public partial class AppStoreConnectAPIClient
{
    /// <summary>
    /// Lists the App Clips of an app.
    /// </summary>
    /// <remarks>
    /// An App Clip is there once you upload a build that has it.
    /// </remarks>
    /// <param name="appId">The opaque resource ID of the app.</param>
    /// <param name="query">Optional query parameters such as filters, fields, includes, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a list of App Clips resources.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-apps-_id_-appclips"/>
    public async Task<ResourceListResponse<AppClip>> ListAppClipsForAppAsync(
        string appId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<AppClip>>(
                path: $"/v1/apps/{appId}/appClips",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the IDs of the App Clips of an app.
    /// </summary>
    /// <param name="appId">The opaque resource ID of the app.</param>
    /// <param name="query">Optional query parameters such as a paging limit.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource IDs of the App Clips.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-apps-_id_-relationships-appclips"/>
    public async Task<ResourceListResponse<ResourceIdentifier>> ListAppClipIdsForAppAsync(
        string appId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<ResourceIdentifier>>(
                path: $"/v1/apps/{appId}/relationships/appClips",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads one App Clip.
    /// </summary>
    /// <param name="appClipId">The opaque resource ID of the App Clip.</param>
    /// <param name="query">Optional query parameters such as fields, includes, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the App Clips resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-appclips-_id_"/>
    public async Task<ResourceResponse<AppClip>> GetAppClipAsync(
        string appClipId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<AppClip>>(
                path: $"/v1/appClips/{appClipId}",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads whether the domains of an App Clip are verified, as the devices of people see it.
    /// </summary>
    /// <remarks>
    /// <para>
    /// This result is cached, so a fix on your server takes a while to show.
    /// <see cref="GetAppClipDomainDebugStatusForBuildBundleAsync"/> checks now.
    /// </para>
    /// <para>
    /// To find the ID, see <see cref="ListBetaAppClipInvocationsForBuildBundleAsync"/>.
    /// </para>
    /// </remarks>
    /// <param name="buildBundleId">The opaque resource ID of the App Clip in the build.</param>
    /// <param name="query">Optional query parameters such as fields.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the App Clip Domain Statuses resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-buildbundles-_id_-appclipdomaincachestatus"/>
    /// <seealso href="https://developer.apple.com/help/app-store-connect/offer-app-clip-experiences/view-domain-url-status"/>
    public async Task<ResourceResponse<AppClipDomainStatus>> GetAppClipDomainCacheStatusForBuildBundleAsync(
        string buildBundleId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<AppClipDomainStatus>>(
                path: $"/v1/buildBundles/{buildBundleId}/appClipDomainCacheStatus",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads the ID of the cached domain status of an App Clip.
    /// </summary>
    /// <param name="buildBundleId">The opaque resource ID of the App Clip in the build.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource ID of the domain status.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-buildbundles-_id_-relationships-appclipdomaincachestatus"/>
    public async Task<ResourceResponse<ResourceIdentifier>> GetAppClipDomainCacheStatusIdForBuildBundleAsync(
        string buildBundleId,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<ResourceIdentifier>>(
                path: $"/v1/buildBundles/{buildBundleId}/relationships/appClipDomainCacheStatus",
                method: HttpMethod.Get,
                queryParameters: null,
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads whether the domains of an App Clip can be verified right now, and what is wrong if
    /// not.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Use it while you work on the <c>apple-app-site-association</c> file. What people get follows
    /// the cached result, which <see cref="GetAppClipDomainCacheStatusForBuildBundleAsync"/> reads.
    /// </para>
    /// <para>
    /// To find the ID, see <see cref="ListBetaAppClipInvocationsForBuildBundleAsync"/>.
    /// </para>
    /// </remarks>
    /// <param name="buildBundleId">The opaque resource ID of the App Clip in the build.</param>
    /// <param name="query">Optional query parameters such as fields.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the App Clip Domain Statuses resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-buildbundles-_id_-appclipdomaindebugstatus"/>
    /// <seealso href="https://developer.apple.com/help/app-store-connect/offer-app-clip-experiences/view-domain-url-status"/>
    public async Task<ResourceResponse<AppClipDomainStatus>> GetAppClipDomainDebugStatusForBuildBundleAsync(
        string buildBundleId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<AppClipDomainStatus>>(
                path: $"/v1/buildBundles/{buildBundleId}/appClipDomainDebugStatus",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads the ID of the debug domain status of an App Clip.
    /// </summary>
    /// <param name="buildBundleId">The opaque resource ID of the App Clip in the build.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource ID of the domain status.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-buildbundles-_id_-relationships-appclipdomaindebugstatus"/>
    public async Task<ResourceResponse<ResourceIdentifier>> GetAppClipDomainDebugStatusIdForBuildBundleAsync(
        string buildBundleId,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<ResourceIdentifier>>(
                path: $"/v1/buildBundles/{buildBundleId}/relationships/appClipDomainDebugStatus",
                method: HttpMethod.Get,
                queryParameters: null,
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }
}
