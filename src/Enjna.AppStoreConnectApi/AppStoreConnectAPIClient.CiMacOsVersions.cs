using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Enjna.AppStoreConnectApi.Models;

namespace Enjna.AppStoreConnectApi;

public partial class AppStoreConnectAPIClient
{
    /// <summary>
    /// Lists the macOS versions that Xcode Cloud can build on.
    /// </summary>
    /// <param name="query">Optional query parameters such as fields, includes, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a list of macOS Versions resources.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-cimacosversions"/>
    public async Task<ResourceListResponse<CiMacOsVersion>> ListCiMacOsVersionsAsync(
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<CiMacOsVersion>>(
                path: "/v1/ciMacOsVersions",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads one macOS version.
    /// </summary>
    /// <param name="ciMacOsVersionId">The opaque resource ID of the macOS version, such as <c>20G95</c>.</param>
    /// <param name="query">Optional query parameters such as fields, includes, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the macOS Versions resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-cimacosversions-_id_"/>
    public async Task<ResourceResponse<CiMacOsVersion>> GetCiMacOsVersionAsync(
        string ciMacOsVersionId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<CiMacOsVersion>>(
                path: $"/v1/ciMacOsVersions/{ciMacOsVersionId}",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the Xcode versions that a macOS version has.
    /// </summary>
    /// <param name="ciMacOsVersionId">The opaque resource ID of the macOS version, such as <c>20G95</c>.</param>
    /// <param name="query">Optional query parameters such as fields, includes, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a list of Xcode Versions resources.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-cimacosversions-_id_-xcodeversions"/>
    public async Task<ResourceListResponse<CiXcodeVersion>> ListXcodeVersionsForCiMacOsVersionAsync(
        string ciMacOsVersionId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<CiXcodeVersion>>(
                path: $"/v1/ciMacOsVersions/{ciMacOsVersionId}/xcodeVersions",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the IDs of the Xcode versions that a macOS version has.
    /// </summary>
    /// <param name="ciMacOsVersionId">The opaque resource ID of the macOS version, such as <c>20G95</c>.</param>
    /// <param name="query">Optional query parameters such as a paging limit.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource IDs of the Xcode versions.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-cimacosversions-_id_-relationships-xcodeversions"/>
    public async Task<ResourceListResponse<ResourceIdentifier>> ListXcodeVersionIdsForCiMacOsVersionAsync(
        string ciMacOsVersionId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<ResourceIdentifier>>(
                path: $"/v1/ciMacOsVersions/{ciMacOsVersionId}/relationships/xcodeVersions",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }
}
