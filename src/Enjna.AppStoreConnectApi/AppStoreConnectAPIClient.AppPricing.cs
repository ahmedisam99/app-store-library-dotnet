using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Enjna.AppStoreConnectApi.Models;

namespace Enjna.AppStoreConnectApi;

public partial class AppStoreConnectAPIClient
{
    /// <summary>
    /// Lists the price points an app can be sold at. Filter by <c>territory</c>, since every
    /// territory has its own. A price point fixes both an amount and the territory it applies in,
    /// and you refer to one by its resource ID when you set a price schedule.
    /// </summary>
    /// <param name="appId">The opaque resource ID of the app.</param>
    /// <param name="query">Optional query parameters such as filters, fields, includes, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a list of App Price Points resources.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-apps-_id_-apppricepoints"/>
    public async Task<ResourceListResponse<AppPricePointV3>> ListPricePointsForAppAsync(
        string appId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<AppPricePointV3>>(
                path: $"/v1/apps/{appId}/appPricePoints",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the IDs of the price points an app can be sold at.
    /// </summary>
    /// <param name="appId">The opaque resource ID of the app.</param>
    /// <param name="query">Optional query parameters such as a paging limit.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource IDs of the price points.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-apps-_id_-relationships-apppricepoints"/>
    public async Task<ResourceListResponse<ResourceIdentifier>> ListPricePointIdsForAppAsync(
        string appId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<ResourceIdentifier>>(
                path: $"/v1/apps/{appId}/relationships/appPricePoints",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads one app price point.
    /// </summary>
    /// <param name="appPricePointId">The opaque resource ID of the app price point.</param>
    /// <param name="query">Optional query parameters such as fields and includes.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the App Price Points resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v3-apppricepoints-_id_"/>
    public async Task<ResourceResponse<AppPricePointV3>> GetAppPricePointAsync(
        string appPricePointId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<AppPricePointV3>>(
                path: $"/v3/appPricePoints/{appPricePointId}",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the price points in every other territory that match one price point. Use it to see
    /// what the App Store would charge there before you choose a price in the base territory.
    /// </summary>
    /// <param name="appPricePointId">The opaque resource ID of the app price point.</param>
    /// <param name="query">Optional query parameters such as filters, fields, includes, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a list of equivalent App Price Points resources.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v3-apppricepoints-_id_-equalizations"/>
    public async Task<ResourceListResponse<AppPricePointV3>> ListEqualizationsForAppPricePointAsync(
        string appPricePointId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<AppPricePointV3>>(
                path: $"/v3/appPricePoints/{appPricePointId}/equalizations",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the IDs of the price points in every other territory that match one price point.
    /// </summary>
    /// <param name="appPricePointId">The opaque resource ID of the app price point.</param>
    /// <param name="query">Optional query parameters such as a paging limit.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource IDs of the equivalent price points.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v3-apppricepoints-_id_-relationships-equalizations"/>
    public async Task<ResourceListResponse<ResourceIdentifier>> ListEqualizationIdsForAppPricePointAsync(
        string appPricePointId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<ResourceIdentifier>>(
                path: $"/v3/appPricePoints/{appPricePointId}/relationships/equalizations",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads the price schedule of an app: its base territory, the prices you set by hand, and the
    /// prices the App Store works out from them.
    /// </summary>
    /// <param name="appId">The opaque resource ID of the app.</param>
    /// <param name="query">Optional query parameters such as fields, includes, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the App Price Schedules resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-apps-_id_-apppriceschedule"/>
    public async Task<ResourceResponse<AppPriceSchedule>> GetPriceScheduleForAppAsync(
        string appId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<AppPriceSchedule>>(
                path: $"/v1/apps/{appId}/appPriceSchedule",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads the ID of the price schedule of an app.
    /// </summary>
    /// <param name="appId">The opaque resource ID of the app.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource ID of the price schedule.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-apps-_id_-relationships-apppriceschedule"/>
    public async Task<ResourceResponse<ResourceIdentifier>> GetPriceScheduleIdForAppAsync(
        string appId,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<ResourceIdentifier>>(
                path: $"/v1/apps/{appId}/relationships/appPriceSchedule",
                method: HttpMethod.Get,
                queryParameters: null,
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Sets the prices of an app over time. An app needs a price before you submit it to App
    /// Review, even when it is free.
    /// </summary>
    /// <remarks>
    /// <para>
    /// The request replaces the whole schedule, planned changes included. For an app that has
    /// prices, read every page of <see cref="ListManualPricesForAppPriceScheduleAsync"/>, and send
    /// the ones you want to keep again. Send the base territory the app has too, which
    /// <see cref="GetBaseTerritoryForAppPriceScheduleAsync"/> reads. Another one changes the
    /// automatic prices immediately, and in-app purchases that follow the app change with it.
    /// </para>
    /// <para>
    /// Whenever a territory has no manual price, the App Store works one out from the price in the
    /// base territory, and adjusts it when exchange rates or taxes change. It never adjusts a
    /// manual price.
    /// </para>
    /// <para>
    /// A price without a start date takes effect immediately. To plan a change, end the current
    /// price on the date the next one starts. Apple allows this once you have accepted the Paid
    /// Apps Agreement and submitted the app for review. Any price above zero needs that agreement.
    /// </para>
    /// </remarks>
    /// <param name="request">The price schedule to set, with the prices in its included array.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the new App Price Schedules resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/post-v1-apppriceschedules"/>
    public async Task<ResourceResponse<AppPriceSchedule>> CreateAppPriceScheduleAsync(
        AppPriceScheduleCreateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<AppPriceSchedule>>(
                path: "/v1/appPriceSchedules",
                method: HttpMethod.Post,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads one app price schedule.
    /// </summary>
    /// <param name="appPriceScheduleId">The opaque resource ID of the price schedule, which is the same as the ID of the app it belongs to.</param>
    /// <param name="query">Optional query parameters such as fields, includes, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the App Price Schedules resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-apppriceschedules-_id_"/>
    public async Task<ResourceResponse<AppPriceSchedule>> GetAppPriceScheduleAsync(
        string appPriceScheduleId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<AppPriceSchedule>>(
                path: $"/v1/appPriceSchedules/{appPriceScheduleId}",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the prices of a schedule that you set yourself, now and in the future. Include
    /// <c>appPricePoint</c> and <c>territory</c> to see the amounts and where they apply. Follow
    /// the pages before you set another schedule, or it drops the prices you didn't read.
    /// </summary>
    /// <param name="appPriceScheduleId">The opaque resource ID of the price schedule, which is the same as the ID of the app it belongs to.</param>
    /// <param name="query">Optional query parameters such as filters, fields, includes, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a list of App Prices resources.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-apppriceschedules-_id_-manualprices"/>
    public async Task<ResourceListResponse<AppPriceV2>> ListManualPricesForAppPriceScheduleAsync(
        string appPriceScheduleId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<AppPriceV2>>(
                path: $"/v1/appPriceSchedules/{appPriceScheduleId}/manualPrices",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the IDs of the prices of a schedule that you set yourself.
    /// </summary>
    /// <param name="appPriceScheduleId">The opaque resource ID of the price schedule, which is the same as the ID of the app it belongs to.</param>
    /// <param name="query">Optional query parameters such as a paging limit.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource IDs of the prices.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-apppriceschedules-_id_-relationships-manualprices"/>
    public async Task<ResourceListResponse<ResourceIdentifier>> ListManualPriceIdsForAppPriceScheduleAsync(
        string appPriceScheduleId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<ResourceIdentifier>>(
                path: $"/v1/appPriceSchedules/{appPriceScheduleId}/relationships/manualPrices",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the prices of a schedule that the App Store works out from the base territory, for
    /// whenever a territory has no price of your own.
    /// </summary>
    /// <param name="appPriceScheduleId">The opaque resource ID of the price schedule, which is the same as the ID of the app it belongs to.</param>
    /// <param name="query">Optional query parameters such as filters, fields, includes, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a list of App Prices resources.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-apppriceschedules-_id_-automaticprices"/>
    public async Task<ResourceListResponse<AppPriceV2>> ListAutomaticPricesForAppPriceScheduleAsync(
        string appPriceScheduleId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<AppPriceV2>>(
                path: $"/v1/appPriceSchedules/{appPriceScheduleId}/automaticPrices",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the IDs of the prices of a schedule that the App Store works out from the base
    /// territory.
    /// </summary>
    /// <param name="appPriceScheduleId">The opaque resource ID of the price schedule, which is the same as the ID of the app it belongs to.</param>
    /// <param name="query">Optional query parameters such as a paging limit.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource IDs of the prices.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-apppriceschedules-_id_-relationships-automaticprices"/>
    public async Task<ResourceListResponse<ResourceIdentifier>> ListAutomaticPriceIdsForAppPriceScheduleAsync(
        string appPriceScheduleId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<ResourceIdentifier>>(
                path: $"/v1/appPriceSchedules/{appPriceScheduleId}/relationships/automaticPrices",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads the territory whose price a schedule converts into the price of every territory you
    /// leave out.
    /// </summary>
    /// <param name="appPriceScheduleId">The opaque resource ID of the price schedule, which is the same as the ID of the app it belongs to.</param>
    /// <param name="query">Optional query parameters such as fields.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the Territories resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-apppriceschedules-_id_-baseterritory"/>
    public async Task<ResourceResponse<Territory>> GetBaseTerritoryForAppPriceScheduleAsync(
        string appPriceScheduleId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<Territory>>(
                path: $"/v1/appPriceSchedules/{appPriceScheduleId}/baseTerritory",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads the ID of the base territory of a price schedule.
    /// </summary>
    /// <param name="appPriceScheduleId">The opaque resource ID of the price schedule, which is the same as the ID of the app it belongs to.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource ID of the territory.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-apppriceschedules-_id_-relationships-baseterritory"/>
    public async Task<ResourceResponse<ResourceIdentifier>> GetBaseTerritoryIdForAppPriceScheduleAsync(
        string appPriceScheduleId,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<ResourceIdentifier>>(
                path: $"/v1/appPriceSchedules/{appPriceScheduleId}/relationships/baseTerritory",
                method: HttpMethod.Get,
                queryParameters: null,
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }
}
