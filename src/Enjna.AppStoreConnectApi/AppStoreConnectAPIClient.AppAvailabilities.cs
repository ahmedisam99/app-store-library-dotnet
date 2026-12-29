using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Enjna.AppStoreConnectApi.Models;

namespace Enjna.AppStoreConnectApi;

public partial class AppStoreConnectAPIClient
{
    /// <summary>
    /// Reads the availability of an app. Read the territories with
    /// <see cref="ListTerritoryAvailabilitiesForAppAvailabilityAsync"/>, since this includes only
    /// some of them.
    /// </summary>
    /// <param name="appId">The opaque resource ID of the app.</param>
    /// <param name="query">Optional query parameters such as fields, includes, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the App Availabilities resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-apps-_id_-appavailabilityv2"/>
    public async Task<ResourceResponse<AppAvailabilityV2>> GetAvailabilityForAppAsync(
        string appId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<AppAvailabilityV2>>(
                path: $"/v1/apps/{appId}/appAvailabilityV2",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads the ID of the availability of an app.
    /// </summary>
    /// <param name="appId">The opaque resource ID of the app.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource ID of the app availability.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-apps-_id_-relationships-appavailabilityv2"/>
    public async Task<ResourceResponse<ResourceIdentifier>> GetAvailabilityIdForAppAsync(
        string appId,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<ResourceIdentifier>>(
                path: $"/v1/apps/{appId}/relationships/appAvailabilityV2",
                method: HttpMethod.Get,
                queryParameters: null,
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Sets where an app is available, or where people can pre-order it, for the first time. An app
    /// needs this before you submit it to App Review.
    /// </summary>
    /// <remarks>
    /// Name every territory that <see cref="ListTerritoriesAsync"/> lists, and set
    /// <see cref="TerritoryAvailabilityInlineCreateAttributes.Available"/> to <c>false</c> where
    /// the app isn't for sale. Apple doesn't document it, but has been seen refusing a request that
    /// leaves one out, and a second availability for the same app. So change an existing one with
    /// <see cref="UpdateTerritoryAvailabilityAsync"/>.
    /// </remarks>
    /// <param name="request">The availability to create, with every territory in its included array.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the App Availabilities resource you created.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/post-v2-appavailabilities"/>
    public async Task<ResourceResponse<AppAvailabilityV2>> CreateAppAvailabilityAsync(
        AppAvailabilityV2CreateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<AppAvailabilityV2>>(
                path: "/v2/appAvailabilities",
                method: HttpMethod.Post,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads one app availability.
    /// </summary>
    /// <param name="appAvailabilityId">The opaque resource ID of the app availability.</param>
    /// <param name="query">Optional query parameters such as fields, includes, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the App Availabilities resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v2-appavailabilities-_id_"/>
    public async Task<ResourceResponse<AppAvailabilityV2>> GetAppAvailabilityAsync(
        string appAvailabilityId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<AppAvailabilityV2>>(
                path: $"/v2/appAvailabilities/{appAvailabilityId}",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the availability of an app in each territory. Include <c>territory</c> to see which
    /// one each is for, and set a limit of 200, or follow the pages, to get them all.
    /// </summary>
    /// <param name="appAvailabilityId">The opaque resource ID of the app availability.</param>
    /// <param name="query">Optional query parameters such as fields, includes, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a list of Territory Availabilities resources.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v2-appavailabilities-_id_-territoryavailabilities"/>
    public async Task<ResourceListResponse<TerritoryAvailability>> ListTerritoryAvailabilitiesForAppAvailabilityAsync(
        string appAvailabilityId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<TerritoryAvailability>>(
                path: $"/v2/appAvailabilities/{appAvailabilityId}/territoryAvailabilities",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the IDs of the territory availabilities of an app.
    /// </summary>
    /// <param name="appAvailabilityId">The opaque resource ID of the app availability.</param>
    /// <param name="query">Optional query parameters such as a paging limit.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource IDs of the territory availabilities.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v2-appavailabilities-_id_-relationships-territoryavailabilities"/>
    public async Task<ResourceListResponse<ResourceIdentifier>> ListTerritoryAvailabilityIdsForAppAvailabilityAsync(
        string appAvailabilityId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<ResourceIdentifier>>(
                path: $"/v2/appAvailabilities/{appAvailabilityId}/relationships/territoryAvailabilities",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Puts an app on sale in one territory, takes it off sale there, or changes its pre-order.
    /// </summary>
    /// <remarks>
    /// <para>
    /// You can do this at any time, without a new version, and it can take up to 24 hours to show.
    /// People who already have the app keep it when you take it off sale, and still get its
    /// updates.
    /// </para>
    /// <para>
    /// Withdrawing a pre-order means the people who ordered don't get the app, and aren't charged,
    /// unless you offer it again before the release date. Apple describes this for its website, and
    /// doesn't say which attribute does it here. So expect it both when you set
    /// <see cref="TerritoryAvailabilityUpdateRequestDataAttributes.Available"/> to <c>false</c> and
    /// when you set <see cref="TerritoryAvailabilityUpdateRequestDataAttributes.PreOrderEnabled"/>
    /// to <c>false</c>. To release the app early instead, use
    /// <see cref="CreateEndAppAvailabilityPreOrderAsync"/>.
    /// </para>
    /// </remarks>
    /// <param name="territoryAvailabilityId">The opaque resource ID of the territory availability.</param>
    /// <param name="request">The attributes to change.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the updated Territory Availabilities resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/patch-v1-territoryavailabilities-_id_"/>
    public async Task<ResourceResponse<TerritoryAvailability>> UpdateTerritoryAvailabilityAsync(
        string territoryAvailabilityId,
        TerritoryAvailabilityUpdateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<TerritoryAvailability>>(
                path: $"/v1/territoryAvailabilities/{territoryAvailabilityId}",
                method: HttpMethod.Patch,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Ends a pre-order early, and releases the app immediately in the territories you name.
    /// </summary>
    /// <remarks>
    /// Without this, a pre-order ends by itself on its release date. Either way, everyone who
    /// ordered the app gets it, and pays for it if it isn't free. If its price changed in the
    /// meantime, they pay the lower one. The app can't go back to pre-order in those territories.
    /// </remarks>
    /// <param name="request">The territory availabilities to release the app in.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the End App Availability Pre-Orders resource you created.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/post-v1-endappavailabilitypreorders"/>
    public async Task<ResourceResponse<EndAppAvailabilityPreOrder>> CreateEndAppAvailabilityPreOrderAsync(
        EndAppAvailabilityPreOrderCreateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<EndAppAvailabilityPreOrder>>(
                path: "/v1/endAppAvailabilityPreOrders",
                method: HttpMethod.Post,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }
}
