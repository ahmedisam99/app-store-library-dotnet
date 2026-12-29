using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Enjna.AppStoreConnectApi.Models;

namespace Enjna.AppStoreConnectApi;

public partial class AppStoreConnectAPIClient
{
    /// <summary>
    /// Lists the provisioning profiles of your team, with their content.
    /// </summary>
    /// <param name="query">Optional query parameters such as filters, fields, includes, sorting, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a list of Profiles resources.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-profiles"/>
    public async Task<ResourceListResponse<Profile>> ListProfilesAsync(
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<Profile>>(
                path: "/v1/profiles",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Creates a provisioning profile, which ties a bundle ID to the certificates that can sign the
    /// app and the devices it can run on.
    /// </summary>
    /// <remarks>
    /// You can't change a profile. When one is invalid or misses a device, create another one.
    /// </remarks>
    /// <param name="request">The profile to create, with its bundle ID, certificates and devices.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the Profiles resource you created, with its content.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/post-v1-profiles"/>
    public async Task<ResourceResponse<Profile>> CreateProfileAsync(
        ProfileCreateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<Profile>>(
                path: "/v1/profiles",
                method: HttpMethod.Post,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads a single provisioning profile, with its content.
    /// </summary>
    /// <param name="profileId">The opaque resource ID of the profile, and not its UUID.</param>
    /// <param name="query">Optional query parameters such as fields, includes, and the limits on included resources.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a single Profiles resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-profiles-_id_"/>
    public async Task<ResourceResponse<Profile>> GetProfileAsync(
        string profileId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<Profile>>(
                path: $"/v1/profiles/{profileId}",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Deletes a provisioning profile. You can't undo this, but you can create another one.
    /// </summary>
    /// <remarks>
    /// <para>
    /// This doesn't take the profile off the devices and build machines that have it. Apple's help
    /// says to remove it from a device in Xcode.
    /// </para>
    /// <para>
    /// Apple recommends this for a profile that is expiring or no longer needed. It doesn't say
    /// whether it affects apps that are already signed with the profile.
    /// </para>
    /// </remarks>
    /// <param name="profileId">The opaque resource ID of the profile, and not its UUID.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task that completes once the App Store Connect API accepts the deletion.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/delete-v1-profiles-_id_"/>
    public async Task DeleteProfileAsync(
        string profileId,
        CancellationToken cancellationToken = default)
    {
        await MakeRequestAsync<object>(
                path: $"/v1/profiles/{profileId}",
                method: HttpMethod.Delete,
                queryParameters: null,
                body: null,
                parseResponse: false,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads the bundle ID that a provisioning profile is for.
    /// </summary>
    /// <param name="profileId">The opaque resource ID of the profile, and not its UUID.</param>
    /// <param name="query">Optional query parameters such as fields.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a single Bundle IDs resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-profiles-_id_-bundleid"/>
    public async Task<ResourceResponse<BundleId>> GetBundleIdForProfileAsync(
        string profileId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<BundleId>>(
                path: $"/v1/profiles/{profileId}/bundleId",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads only the resource ID of the bundle ID that a provisioning profile is for.
    /// </summary>
    /// <param name="profileId">The opaque resource ID of the profile, and not its UUID.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource ID of the bundle ID.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-profiles-_id_-relationships-bundleid"/>
    public async Task<ResourceResponse<ResourceIdentifier>> GetBundleIdIdForProfileAsync(
        string profileId,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<ResourceIdentifier>>(
                path: $"/v1/profiles/{profileId}/relationships/bundleId",
                method: HttpMethod.Get,
                queryParameters: null,
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the certificates that can sign with a provisioning profile, with their content.
    /// </summary>
    /// <param name="profileId">The opaque resource ID of the profile, and not its UUID.</param>
    /// <param name="query">Optional query parameters such as fields and a paging limit.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a list of Certificates resources.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-profiles-_id_-certificates"/>
    public async Task<ResourceListResponse<Certificate>> ListCertificatesForProfileAsync(
        string profileId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<Certificate>>(
                path: $"/v1/profiles/{profileId}/certificates",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the IDs of the certificates that can sign with a provisioning profile.
    /// </summary>
    /// <param name="profileId">The opaque resource ID of the profile, and not its UUID.</param>
    /// <param name="query">Optional query parameters such as a paging limit.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource IDs of the certificates.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-profiles-_id_-relationships-certificates"/>
    public async Task<ResourceListResponse<ResourceIdentifier>> ListCertificateIdsForProfileAsync(
        string profileId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<ResourceIdentifier>>(
                path: $"/v1/profiles/{profileId}/relationships/certificates",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the devices that a provisioning profile lets the app run on.
    /// </summary>
    /// <remarks>
    /// The name and the identifier of a device can lead to a person, so treat them as personal
    /// data.
    /// </remarks>
    /// <param name="profileId">The opaque resource ID of the profile, and not its UUID.</param>
    /// <param name="query">Optional query parameters such as fields and a paging limit.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a list of Devices resources.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-profiles-_id_-devices"/>
    public async Task<ResourceListResponse<Device>> ListDevicesForProfileAsync(
        string profileId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<Device>>(
                path: $"/v1/profiles/{profileId}/devices",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the IDs of the devices that a provisioning profile lets the app run on.
    /// </summary>
    /// <param name="profileId">The opaque resource ID of the profile, and not its UUID.</param>
    /// <param name="query">Optional query parameters such as a paging limit.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource IDs of the devices.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-profiles-_id_-relationships-devices"/>
    public async Task<ResourceListResponse<ResourceIdentifier>> ListDeviceIdsForProfileAsync(
        string profileId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<ResourceIdentifier>>(
                path: $"/v1/profiles/{profileId}/relationships/devices",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the provisioning profiles of a bundle ID, with their content.
    /// </summary>
    /// <param name="bundleIdId">The opaque resource ID of the bundle ID, and not its identifier, such as <c>com.example.trails</c>.</param>
    /// <param name="query">Optional query parameters such as fields and a paging limit.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a list of Profiles resources.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-bundleids-_id_-profiles"/>
    public async Task<ResourceListResponse<Profile>> ListProfilesForBundleIdAsync(
        string bundleIdId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<Profile>>(
                path: $"/v1/bundleIds/{bundleIdId}/profiles",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the IDs of the provisioning profiles of a bundle ID.
    /// </summary>
    /// <param name="bundleIdId">The opaque resource ID of the bundle ID, and not its identifier, such as <c>com.example.trails</c>.</param>
    /// <param name="query">Optional query parameters such as a paging limit.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource IDs of the profiles.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-bundleids-_id_-relationships-profiles"/>
    public async Task<ResourceListResponse<ResourceIdentifier>> ListProfileIdsForBundleIdAsync(
        string bundleIdId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<ResourceIdentifier>>(
                path: $"/v1/bundleIds/{bundleIdId}/relationships/profiles",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }
}
