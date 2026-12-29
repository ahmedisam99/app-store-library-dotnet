using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Enjna.AppStoreConnectApi.Models;

namespace Enjna.AppStoreConnectApi;

public partial class AppStoreConnectAPIClient
{
    /// <summary>
    /// Lists the bundle IDs that your team has registered.
    /// </summary>
    /// <remarks>
    /// <para>
    /// <c>filter[identifier]</c> has been seen matching a part of the identifier too, so
    /// <c>com.example.trails</c> also finds <c>com.example.trails.widget</c>. Compare
    /// <see cref="BundleIdAttributes.Identifier"/> yourself before you use a result.
    /// </para>
    /// <para>
    /// Don't ask for <c>app</c> in the <c>include</c> or the <c>fields</c>. Apple's reference has
    /// it, but the API has been seen refusing it with a 400.
    /// </para>
    /// </remarks>
    /// <param name="query">Optional query parameters such as filters, fields, includes, sorting, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a list of Bundle IDs resources.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-bundleids"/>
    public async Task<ResourceListResponse<BundleId>> ListBundleIdsAsync(
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<BundleId>>(
                path: "/v1/bundleIds",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Registers a bundle ID, which an app needs before it can have capabilities or a provisioning
    /// profile.
    /// </summary>
    /// <remarks>
    /// You can't change the identifier later. In-App Purchase is on from the start, unless the
    /// bundle ID is a wildcard.
    /// </remarks>
    /// <param name="request">The bundle ID to register.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the Bundle IDs resource you registered.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/post-v1-bundleids"/>
    public async Task<ResourceResponse<BundleId>> CreateBundleIdAsync(
        BundleIdCreateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<BundleId>>(
                path: "/v1/bundleIds",
                method: HttpMethod.Post,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads a single bundle ID.
    /// </summary>
    /// <remarks>
    /// Don't ask for <c>app</c> in the <c>include</c> or the <c>fields</c>. Apple's reference has
    /// it, but the API has been seen refusing it with a 400.
    /// </remarks>
    /// <param name="bundleIdId">The opaque resource ID of the bundle ID, and not its identifier, such as <c>com.example.trails</c>.</param>
    /// <param name="query">Optional query parameters such as fields, includes, and the limits on included resources.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a single Bundle IDs resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-bundleids-_id_"/>
    public async Task<ResourceResponse<BundleId>> GetBundleIdAsync(
        string bundleIdId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<BundleId>>(
                path: $"/v1/bundleIds/{bundleIdId}",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Renames a bundle ID in your developer account. Its identifier can't change.
    /// </summary>
    /// <param name="bundleIdId">The opaque resource ID of the bundle ID, and not its identifier, such as <c>com.example.trails</c>.</param>
    /// <param name="request">The changes to apply.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the updated Bundle IDs resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/patch-v1-bundleids-_id_"/>
    public async Task<ResourceResponse<BundleId>> UpdateBundleIdAsync(
        string bundleIdId,
        BundleIdUpdateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<BundleId>>(
                path: $"/v1/bundleIds/{bundleIdId}",
                method: HttpMethod.Patch,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Deletes a bundle ID. You can't undo this.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Every provisioning profile that has the bundle ID becomes invalid.
    /// </para>
    /// <para>
    /// You can't delete one that an app in App Store Connect uses. Apple's help says so for an app
    /// that has an uploaded build. It also says that one that is grouped with other apps, for
    /// features like Sign in with Apple, has to leave the group first.
    /// </para>
    /// <para>
    /// Apple doesn't say whether you can register the same identifier again, or what happens to
    /// builds that are already installed.
    /// </para>
    /// </remarks>
    /// <param name="bundleIdId">The opaque resource ID of the bundle ID, and not its identifier, such as <c>com.example.trails</c>.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task that completes once the App Store Connect API accepts the deletion.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/delete-v1-bundleids-_id_"/>
    public async Task DeleteBundleIdAsync(
        string bundleIdId,
        CancellationToken cancellationToken = default)
    {
        await MakeRequestAsync<object>(
                path: $"/v1/bundleIds/{bundleIdId}",
                method: HttpMethod.Delete,
                queryParameters: null,
                body: null,
                parseResponse: false,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads the app that uses a bundle ID.
    /// </summary>
    /// <remarks>
    /// <para>
    /// A 404 doesn't mean that there is no app. Apple's reference has this endpoint, but the API
    /// has been seen answering "The relationship 'app' does not exist", even for the bundle ID of a
    /// published app.
    /// </para>
    /// <para>
    /// To find the app, call <see cref="ListAppsAsync"/> with <c>filter[bundleId]</c>. Compare
    /// <see cref="AppAttributes.BundleId"/> with the whole identifier, since the filter can match
    /// longer ones too.
    /// </para>
    /// </remarks>
    /// <param name="bundleIdId">The opaque resource ID of the bundle ID, and not its identifier, such as <c>com.example.trails</c>.</param>
    /// <param name="query">Optional query parameters such as fields.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a single Apps resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-bundleids-_id_-app"/>
    public async Task<ResourceResponse<App>> GetAppForBundleIdAsync(
        string bundleIdId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<App>>(
                path: $"/v1/bundleIds/{bundleIdId}/app",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads the ID of the app that uses a bundle ID.
    /// </summary>
    /// <remarks>
    /// A 404 doesn't mean that there is no app. See <see cref="GetAppForBundleIdAsync"/> for how to
    /// find it.
    /// </remarks>
    /// <param name="bundleIdId">The opaque resource ID of the bundle ID, and not its identifier, such as <c>com.example.trails</c>.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource ID of the app.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-bundleids-_id_-relationships-app"/>
    public async Task<ResourceResponse<ResourceIdentifier>> GetAppIdForBundleIdAsync(
        string bundleIdId,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<ResourceIdentifier>>(
                path: $"/v1/bundleIds/{bundleIdId}/relationships/app",
                method: HttpMethod.Get,
                queryParameters: null,
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the capabilities that are on for a bundle ID.
    /// </summary>
    /// <remarks>
    /// Don't set a <c>limit</c>. Apple's reference has one, but the endpoint has been seen refusing
    /// it with an error. Follow the pages instead, with
    /// <see cref="EnumerateResourcesAsync{TResource}(ResourceListResponse{TResource}, CancellationToken)"/>.
    /// </remarks>
    /// <param name="bundleIdId">The opaque resource ID of the bundle ID, and not its identifier, such as <c>com.example.trails</c>.</param>
    /// <param name="query">Optional query parameters such as fields.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a list of Bundle ID Capabilities resources.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-bundleids-_id_-bundleidcapabilities"/>
    public async Task<ResourceListResponse<BundleIdCapability>> ListCapabilitiesForBundleIdAsync(
        string bundleIdId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<BundleIdCapability>>(
                path: $"/v1/bundleIds/{bundleIdId}/bundleIdCapabilities",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the IDs of the capabilities that are on for a bundle ID.
    /// </summary>
    /// <param name="bundleIdId">The opaque resource ID of the bundle ID, and not its identifier, such as <c>com.example.trails</c>.</param>
    /// <param name="query">Optional query parameters such as a paging limit.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource IDs of the capabilities.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-bundleids-_id_-relationships-bundleidcapabilities"/>
    public async Task<ResourceListResponse<ResourceIdentifier>> ListCapabilityIdsForBundleIdAsync(
        string bundleIdId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<ResourceIdentifier>>(
                path: $"/v1/bundleIds/{bundleIdId}/relationships/bundleIdCapabilities",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Turns on a capability of a bundle ID.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Every provisioning profile that has the bundle ID becomes invalid, on all its platforms, so
    /// everyone who signs the app with one needs a new one.
    /// </para>
    /// <para>
    /// The app also needs the capability in its Xcode project. The API has no way to choose the app
    /// groups, iCloud containers or merchant IDs that go with one, so do that on Apple's website.
    /// </para>
    /// </remarks>
    /// <param name="request">The capability to turn on, with its settings and the bundle ID.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the Bundle ID Capabilities resource you created.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/post-v1-bundleidcapabilities"/>
    public async Task<ResourceResponse<BundleIdCapability>> CreateBundleIdCapabilityAsync(
        BundleIdCapabilityCreateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<BundleIdCapability>>(
                path: "/v1/bundleIdCapabilities",
                method: HttpMethod.Post,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Changes the settings of a capability.
    /// </summary>
    /// <remarks>
    /// Every provisioning profile that has the bundle ID becomes invalid, on all its platforms, so
    /// everyone who signs the app with one needs a new one. This has been seen even when the
    /// settings stay the same.
    /// </remarks>
    /// <param name="bundleIdCapabilityId">The opaque resource ID of the capability.</param>
    /// <param name="request">The changes to apply.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the updated Bundle ID Capabilities resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/patch-v1-bundleidcapabilities-_id_"/>
    public async Task<ResourceResponse<BundleIdCapability>> UpdateBundleIdCapabilityAsync(
        string bundleIdCapabilityId,
        BundleIdCapabilityUpdateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<BundleIdCapability>>(
                path: $"/v1/bundleIdCapabilities/{bundleIdCapabilityId}",
                method: HttpMethod.Patch,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Turns off a capability of a bundle ID.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Every provisioning profile that has the bundle ID becomes invalid, on all its platforms, so
    /// everyone who signs the app with one needs a new one.
    /// </para>
    /// <para>
    /// You can turn it on again. Apple doesn't say whether what you chose on its website comes
    /// back, such as the app groups, or what happens to builds that are already installed or on the
    /// App Store.
    /// </para>
    /// </remarks>
    /// <param name="bundleIdCapabilityId">The opaque resource ID of the capability.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task that completes once the App Store Connect API accepts the deletion.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/delete-v1-bundleidcapabilities-_id_"/>
    public async Task DeleteBundleIdCapabilityAsync(
        string bundleIdCapabilityId,
        CancellationToken cancellationToken = default)
    {
        await MakeRequestAsync<object>(
                path: $"/v1/bundleIdCapabilities/{bundleIdCapabilityId}",
                method: HttpMethod.Delete,
                queryParameters: null,
                body: null,
                parseResponse: false,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }
}
