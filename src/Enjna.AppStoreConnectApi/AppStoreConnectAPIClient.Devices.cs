using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Enjna.AppStoreConnectApi.Models;

namespace Enjna.AppStoreConnectApi;

public partial class AppStoreConnectAPIClient
{
    /// <summary>
    /// Lists the devices that your team has registered.
    /// </summary>
    /// <remarks>
    /// The name and the identifier of a device can lead to a person, so treat them as personal
    /// data.
    /// </remarks>
    /// <param name="query">Optional query parameters such as filters, fields, sorting, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a list of Devices resources.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-devices"/>
    public async Task<ResourceListResponse<Device>> ListDevicesAsync(
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<Device>>(
                path: "/v1/devices",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Registers a device, so a development or ad hoc provisioning profile can have it.
    /// </summary>
    /// <remarks>
    /// <para>
    /// A team can register up to 100 devices of each kind in a membership year. Each one counts
    /// until the year ends, also when you disable it, and the API can't remove one. When a new year
    /// starts, the Account Holder, an Admin or an App Manager can remove devices on Apple's
    /// website.
    /// </para>
    /// <para>
    /// A profile that already exists doesn't get the new device. Create another one.
    /// </para>
    /// <para>
    /// The name and the identifier of a device can lead to a person, so treat them as personal
    /// data.
    /// </para>
    /// </remarks>
    /// <param name="request">The device to register.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the Devices resource you registered.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/post-v1-devices"/>
    public async Task<ResourceResponse<Device>> CreateDeviceAsync(
        DeviceCreateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<Device>>(
                path: "/v1/devices",
                method: HttpMethod.Post,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads a single registered device.
    /// </summary>
    /// <remarks>
    /// The name and the identifier of a device can lead to a person, so treat them as personal
    /// data.
    /// </remarks>
    /// <param name="deviceId">The opaque resource ID of the device, and not its UDID.</param>
    /// <param name="query">Optional query parameters such as fields.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a single Devices resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-devices-_id_"/>
    public async Task<ResourceResponse<Device>> GetDeviceAsync(
        string deviceId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<Device>>(
                path: $"/v1/devices/{deviceId}",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Renames, disables or enables a registered device.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Disabling a device makes every provisioning profile that has it invalid, so everyone who
    /// signs an app with one needs a new one. It doesn't make room for another device in this
    /// membership year. The app still runs on the device if an older version of a profile is
    /// installed there.
    /// </para>
    /// <para>
    /// You can enable the device again. Apple doesn't say that this makes the profiles valid again,
    /// so expect to need new ones.
    /// </para>
    /// </remarks>
    /// <param name="deviceId">The opaque resource ID of the device, and not its UDID.</param>
    /// <param name="request">The changes to apply.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the updated Devices resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/patch-v1-devices-_id_"/>
    public async Task<ResourceResponse<Device>> UpdateDeviceAsync(
        string deviceId,
        DeviceUpdateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<Device>>(
                path: $"/v1/devices/{deviceId}",
                method: HttpMethod.Patch,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }
}
