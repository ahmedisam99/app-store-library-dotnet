using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Enjna.AppStoreConnectApi.Models;
using Enjna.AppStoreConnectApi.Models.Enums;

namespace Enjna.AppStoreConnectApi;

public partial class AppStoreConnectAPIClient
{
    /// <summary>
    /// Reads the routing app coverage of an App Store version, including how far its upload got.
    /// </summary>
    /// <param name="appStoreVersionId">The opaque resource ID of the App Store version.</param>
    /// <param name="query">Optional query parameters such as fields and includes.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the Routing App Coverages resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-appstoreversions-_id_-routingappcoverage"/>
    public async Task<ResourceResponse<RoutingAppCoverage>> GetRoutingAppCoverageForAppStoreVersionAsync(
        string appStoreVersionId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<RoutingAppCoverage>>(
                path: $"/v1/appStoreVersions/{appStoreVersionId}/routingAppCoverage",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads the ID of the routing app coverage of an App Store version.
    /// </summary>
    /// <param name="appStoreVersionId">The opaque resource ID of the App Store version.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource ID of the routing app coverage.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-appstoreversions-_id_-relationships-routingappcoverage"/>
    public async Task<ResourceResponse<ResourceIdentifier>> GetRoutingAppCoverageIdForAppStoreVersionAsync(
        string appStoreVersionId,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<ResourceIdentifier>>(
                path: $"/v1/appStoreVersions/{appStoreVersionId}/relationships/routingAppCoverage",
                method: HttpMethod.Get,
                queryParameters: null,
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reserves the file that says where an app gives directions. Send the file with
    /// <see cref="UploadAssetAsync"/>, then commit it with
    /// <see cref="UpdateRoutingAppCoverageAsync"/>.
    /// </summary>
    /// <remarks>
    /// An app that gives directions needs this file before you submit a version of it to App
    /// Review. The file is GeoJSON, but not every valid GeoJSON file will do. It has to hold a
    /// single <c>MultiPolygon</c> of 20 polygons or fewer, each one closed and without holes, with
    /// the longitude before the latitude in every coordinate, and no comments. See
    /// <see href="https://developer.apple.com/library/archive/documentation/UserExperience/Conceptual/LocationAwarenessPG/ProvidingDirections/ProvidingDirections.html">Apple's
    /// guide</see>.
    /// </remarks>
    /// <param name="request">The routing app coverage to reserve, with its file name and size.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the Routing App Coverages resource you created.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/post-v1-routingappcoverages"/>
    public async Task<ResourceResponse<RoutingAppCoverage>> CreateRoutingAppCoverageAsync(
        RoutingAppCoverageCreateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<RoutingAppCoverage>>(
                path: "/v1/routingAppCoverages",
                method: HttpMethod.Post,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads one routing app coverage, including how far its upload got.
    /// </summary>
    /// <param name="routingAppCoverageId">The opaque resource ID of the routing app coverage.</param>
    /// <param name="query">Optional query parameters such as fields and includes.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the Routing App Coverages resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-routingappcoverages-_id_"/>
    public async Task<ResourceResponse<RoutingAppCoverage>> GetRoutingAppCoverageAsync(
        string routingAppCoverageId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<RoutingAppCoverage>>(
                path: $"/v1/routingAppCoverages/{routingAppCoverageId}",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Commits a routing app coverage once every part of the file is uploaded, and hands App Store
    /// Connect the checksum to verify what it received.
    /// </summary>
    /// <remarks>
    /// App Store Connect then processes the file, which can take a few minutes. Read it again to
    /// see whether its state became <see cref="AppMediaAssetStateState.Complete"/> or
    /// <see cref="AppMediaAssetStateState.Failed"/>. A committed file can't change and a failed one
    /// can't be retried, so to replace either, delete it and start again.
    /// </remarks>
    /// <param name="routingAppCoverageId">The opaque resource ID of the routing app coverage.</param>
    /// <param name="request">The upload result to record.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the updated Routing App Coverages resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/patch-v1-routingappcoverages-_id_"/>
    public async Task<ResourceResponse<RoutingAppCoverage>> UpdateRoutingAppCoverageAsync(
        string routingAppCoverageId,
        RoutingAppCoverageUpdateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<RoutingAppCoverage>>(
                path: $"/v1/routingAppCoverages/{routingAppCoverageId}",
                method: HttpMethod.Patch,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Deletes a routing app coverage, whether or not you finished uploading it.
    /// </summary>
    /// <param name="routingAppCoverageId">The opaque resource ID of the routing app coverage.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task that completes once the App Store Connect API accepts the deletion.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/delete-v1-routingappcoverages-_id_"/>
    public async Task DeleteRoutingAppCoverageAsync(
        string routingAppCoverageId,
        CancellationToken cancellationToken = default)
    {
        await MakeRequestAsync<object>(
                path: $"/v1/routingAppCoverages/{routingAppCoverageId}",
                method: HttpMethod.Delete,
                queryParameters: null,
                body: null,
                parseResponse: false,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }
}
