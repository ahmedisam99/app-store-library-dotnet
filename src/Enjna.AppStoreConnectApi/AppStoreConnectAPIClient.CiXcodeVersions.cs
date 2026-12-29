using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Enjna.AppStoreConnectApi.Models;

namespace Enjna.AppStoreConnectApi;

public partial class AppStoreConnectAPIClient
{
    /// <summary>
    /// Lists the Xcode versions that Xcode Cloud can build with, and the devices that each can test
    /// on.
    /// </summary>
    /// <remarks>
    /// Apple changes this list over time, and asks you to update a workflow whose version is gone.
    /// </remarks>
    /// <param name="query">Optional query parameters such as fields, includes, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a list of Xcode Versions resources.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-cixcodeversions"/>
    public async Task<ResourceListResponse<CiXcodeVersion>> ListCiXcodeVersionsAsync(
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<CiXcodeVersion>>(
                path: "/v1/ciXcodeVersions",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads one Xcode version, and the devices it can test on.
    /// </summary>
    /// <param name="ciXcodeVersionId">The opaque resource ID of the Xcode version, such as <c>Xcode12E507:stable</c>.</param>
    /// <param name="query">Optional query parameters such as fields, includes, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the Xcode Versions resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-cixcodeversions-_id_"/>
    public async Task<ResourceResponse<CiXcodeVersion>> GetCiXcodeVersionAsync(
        string ciXcodeVersionId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<CiXcodeVersion>>(
                path: $"/v1/ciXcodeVersions/{ciXcodeVersionId}",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the macOS versions that have an Xcode version. A workflow needs one of them.
    /// </summary>
    /// <param name="ciXcodeVersionId">The opaque resource ID of the Xcode version, such as <c>Xcode12E507:stable</c>.</param>
    /// <param name="query">Optional query parameters such as fields, includes, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a list of macOS Versions resources.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-cixcodeversions-_id_-macosversions"/>
    public async Task<ResourceListResponse<CiMacOsVersion>> ListMacOsVersionsForCiXcodeVersionAsync(
        string ciXcodeVersionId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<CiMacOsVersion>>(
                path: $"/v1/ciXcodeVersions/{ciXcodeVersionId}/macOsVersions",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the IDs of the macOS versions that have an Xcode version.
    /// </summary>
    /// <param name="ciXcodeVersionId">The opaque resource ID of the Xcode version, such as <c>Xcode12E507:stable</c>.</param>
    /// <param name="query">Optional query parameters such as a paging limit.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource IDs of the macOS versions.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-cixcodeversions-_id_-relationships-macosversions"/>
    public async Task<ResourceListResponse<ResourceIdentifier>> ListMacOsVersionIdsForCiXcodeVersionAsync(
        string ciXcodeVersionId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<ResourceIdentifier>>(
                path: $"/v1/ciXcodeVersions/{ciXcodeVersionId}/relationships/macOsVersions",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }
}
