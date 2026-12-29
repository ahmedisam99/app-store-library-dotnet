using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Enjna.AppStoreConnectApi.Models;

namespace Enjna.AppStoreConnectApi;

public partial class AppStoreConnectAPIClient
{
    /// <summary>
    /// Creates an auto-renewable subscription in one of your app's subscription groups. Its localized
    /// names, descriptions and images go on a version of the subscription rather than on the
    /// subscription itself. Create the version with <see cref="CreateSubscriptionVersionAsync"/>, then
    /// add each localization to it with <see cref="CreateSubscriptionLocalizationV2Async"/>.
    /// </summary>
    /// <param name="request">The subscription to create, including the subscription group it belongs to.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the new Subscriptions resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/post-v1-subscriptions"/>
    public async Task<ResourceResponse<Subscription>> CreateSubscriptionAsync(
        SubscriptionCreateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<Subscription>>(
                path: "/v1/subscriptions",
                method: HttpMethod.Post,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads the information of a single auto-renewable subscription.
    /// </summary>
    /// <param name="subscriptionId">The opaque resource ID of the subscription.</param>
    /// <param name="query">Optional query parameters such as fields, includes, and per-relationship paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the Subscriptions resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-subscriptions-_id_"/>
    public async Task<ResourceResponse<Subscription>> GetSubscriptionAsync(
        string subscriptionId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<Subscription>>(
                path: $"/v1/subscriptions/{subscriptionId}",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Changes the metadata of an auto-renewable subscription, and optionally replaces its prices
    /// and its introductory or promotional offers.
    /// </summary>
    /// <param name="subscriptionId">The opaque resource ID of the subscription to update.</param>
    /// <param name="request">The attributes and relationships to change.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the updated Subscriptions resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/patch-v1-subscriptions-_id_"/>
    public async Task<ResourceResponse<Subscription>> UpdateSubscriptionAsync(
        string subscriptionId,
        SubscriptionUpdateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<Subscription>>(
                path: $"/v1/subscriptions/{subscriptionId}",
                method: HttpMethod.Patch,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Deletes an auto-renewable subscription that you haven't yet made available for purchase.
    /// </summary>
    /// <param name="subscriptionId">The opaque resource ID of the subscription to delete.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task that completes once App Store Connect deleted the subscription.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/delete-v1-subscriptions-_id_"/>
    public async Task DeleteSubscriptionAsync(
        string subscriptionId,
        CancellationToken cancellationToken = default)
    {
        await MakeRequestAsync<object>(
                path: $"/v1/subscriptions/{subscriptionId}",
                method: HttpMethod.Delete,
                queryParameters: null,
                body: null,
                parseResponse: false,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the localized metadata of an auto-renewable subscription, one entry per locale. Apple
    /// replaced it with <see cref="ListLocalizationsForSubscriptionVersionAsync"/>, which lists the
    /// localizations of one subscription version.
    /// </summary>
    /// <param name="subscriptionId">The opaque resource ID of the subscription.</param>
    /// <param name="query">Optional query parameters such as fields, includes, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a list of Subscription Localizations resources.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-subscriptions-_id_-subscriptionlocalizations"/>
    [Obsolete("Apple deprecated this endpoint in App Store Connect API 4.4.1. Use ListLocalizationsForSubscriptionVersionAsync instead.")]
    public async Task<ResourceListResponse<SubscriptionLocalization>> ListLocalizationsForSubscriptionAsync(
        string subscriptionId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<SubscriptionLocalization>>(
                path: $"/v1/subscriptions/{subscriptionId}/subscriptionLocalizations",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the prices of an auto-renewable subscription, across territories and billing plans.
    /// </summary>
    /// <param name="subscriptionId">The opaque resource ID of the subscription.</param>
    /// <param name="query">Optional query parameters such as the <c>planType</c>, <c>subscriptionPricePoint</c>, and <c>territory</c> filters, fields, includes, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a list of Subscription Prices resources.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-subscriptions-_id_-prices"/>
    public async Task<ResourceListResponse<SubscriptionPrice>> ListPricesForSubscriptionAsync(
        string subscriptionId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<SubscriptionPrice>>(
                path: $"/v1/subscriptions/{subscriptionId}/prices",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the IDs of the prices of an auto-renewable subscription, across territories and
    /// billing plans.
    /// </summary>
    /// <param name="subscriptionId">The opaque resource ID of the subscription.</param>
    /// <param name="query">Optional query parameters such as a paging limit.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource IDs of the prices.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-subscriptions-_id_-relationships-prices"/>
    public async Task<ResourceListResponse<ResourceIdentifier>> ListPriceIdsForSubscriptionAsync(
        string subscriptionId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<ResourceIdentifier>>(
                path: $"/v1/subscriptions/{subscriptionId}/relationships/prices",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Cancels scheduled price changes of an auto-renewable subscription, by deleting their prices.
    /// </summary>
    /// <remarks>
    /// This works only for a price that hasn't taken effect yet, so one with a
    /// <see cref="SubscriptionPriceAttributes.StartDate"/> in the future. The subscription goes back
    /// to how it was before you scheduled the price. Apple doesn't say what it tells the people it
    /// already notified about an increase, or asked to agree to one.
    /// <para>
    /// Apple doesn't let you delete a price that is in effect. To change the current price, schedule
    /// another one with <see cref="CreateSubscriptionPriceAsync"/>. Each billing plan can have only
    /// one scheduled price at a time in a territory, so delete that one first. Apple doesn't say
    /// whether it deletes the other prices of a request when it refuses one of them.
    /// </para>
    /// <para>
    /// A new price doesn't change what people pay whose price you preserved. Only the App Store
    /// Connect website can stop preserving a price, and that can't be undone.
    /// </para>
    /// </remarks>
    /// <param name="subscriptionId">The opaque resource ID of the subscription.</param>
    /// <param name="subscriptionPriceIds">The opaque resource IDs of the scheduled prices to delete.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task that completes once the App Store Connect API accepts the deletion.</returns>
    /// <exception cref="ArgumentNullException">Thrown when the subscription price IDs are <c>null</c>.</exception>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/delete-v1-subscriptions-_id_-relationships-prices"/>
    public async Task RemovePricesFromSubscriptionAsync(
        string subscriptionId,
        string[] subscriptionPriceIds,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(subscriptionPriceIds);

        await MakeRequestAsync<object>(
                path: $"/v1/subscriptions/{subscriptionId}/relationships/prices",
                method: HttpMethod.Delete,
                queryParameters: null,
                body: RelationshipDeclarationList.To("subscriptionPrices", subscriptionPriceIds),
                parseResponse: false,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the price points available to an auto-renewable subscription. You set a subscription price
    /// by pointing at one of these price points rather than by naming an amount.
    /// </summary>
    /// <param name="subscriptionId">The opaque resource ID of the subscription.</param>
    /// <param name="query">Optional query parameters such as the <c>territory</c>, <c>upfrontPricePointId</c>, and <c>planType</c> filters, fields, includes, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a list of Subscription Price Points resources.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-subscriptions-_id_-pricepoints"/>
    public async Task<ResourceListResponse<SubscriptionPricePoint>> ListPricePointsForSubscriptionAsync(
        string subscriptionId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<SubscriptionPricePoint>>(
                path: $"/v1/subscriptions/{subscriptionId}/pricePoints",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the IDs of the price points available to an auto-renewable subscription.
    /// </summary>
    /// <param name="subscriptionId">The opaque resource ID of the subscription.</param>
    /// <param name="query">Optional query parameters such as a paging limit.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource IDs of the price points.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-subscriptions-_id_-relationships-pricepoints"/>
    public async Task<ResourceListResponse<ResourceIdentifier>> ListPricePointIdsForSubscriptionAsync(
        string subscriptionId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<ResourceIdentifier>>(
                path: $"/v1/subscriptions/{subscriptionId}/relationships/pricePoints",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the introductory offers of an auto-renewable subscription.
    /// </summary>
    /// <param name="subscriptionId">The opaque resource ID of the subscription.</param>
    /// <param name="query">Optional query parameters such as the <c>territory</c> filter, fields, includes, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a list of Subscription Introductory Offers resources.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-subscriptions-_id_-introductoryoffers"/>
    public async Task<ResourceListResponse<SubscriptionIntroductoryOffer>> ListIntroductoryOffersForSubscriptionAsync(
        string subscriptionId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<SubscriptionIntroductoryOffer>>(
                path: $"/v1/subscriptions/{subscriptionId}/introductoryOffers",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the IDs of the introductory offers of an auto-renewable subscription.
    /// </summary>
    /// <param name="subscriptionId">The opaque resource ID of the subscription.</param>
    /// <param name="query">Optional query parameters such as a paging limit.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource IDs of the introductory offers.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-subscriptions-_id_-relationships-introductoryoffers"/>
    public async Task<ResourceListResponse<ResourceIdentifier>> ListIntroductoryOfferIdsForSubscriptionAsync(
        string subscriptionId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<ResourceIdentifier>>(
                path: $"/v1/subscriptions/{subscriptionId}/relationships/introductoryOffers",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Deletes introductory offers of an auto-renewable subscription.
    /// </summary>
    /// <remarks>
    /// Apple doesn't say whether it deletes an offer that has already started, or what people who
    /// are using the offer pay after that. To end an offer on a day you choose instead, set its end
    /// date with <see cref="UpdateSubscriptionIntroductoryOfferAsync"/>.
    /// </remarks>
    /// <param name="subscriptionId">The opaque resource ID of the subscription.</param>
    /// <param name="subscriptionIntroductoryOfferIds">The opaque resource IDs of the introductory offers to delete.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task that completes once the App Store Connect API accepts the deletion.</returns>
    /// <exception cref="ArgumentNullException">Thrown when the introductory offer IDs are <c>null</c>.</exception>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/delete-v1-subscriptions-_id_-relationships-introductoryoffers"/>
    public async Task RemoveIntroductoryOffersFromSubscriptionAsync(
        string subscriptionId,
        string[] subscriptionIntroductoryOfferIds,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(subscriptionIntroductoryOfferIds);

        await MakeRequestAsync<object>(
                path: $"/v1/subscriptions/{subscriptionId}/relationships/introductoryOffers",
                method: HttpMethod.Delete,
                queryParameters: null,
                body: RelationshipDeclarationList.To("subscriptionIntroductoryOffers", subscriptionIntroductoryOfferIds),
                parseResponse: false,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the promotional offers of an auto-renewable subscription.
    /// </summary>
    /// <param name="subscriptionId">The opaque resource ID of the subscription.</param>
    /// <param name="query">Optional query parameters such as the <c>territory</c> filter, fields, includes, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a list of Subscription Promotional Offers resources.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-subscriptions-_id_-promotionaloffers"/>
    public async Task<ResourceListResponse<SubscriptionPromotionalOffer>> ListPromotionalOffersForSubscriptionAsync(
        string subscriptionId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<SubscriptionPromotionalOffer>>(
                path: $"/v1/subscriptions/{subscriptionId}/promotionalOffers",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the IDs of the promotional offers of an auto-renewable subscription.
    /// </summary>
    /// <param name="subscriptionId">The opaque resource ID of the subscription.</param>
    /// <param name="query">Optional query parameters such as a paging limit.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource IDs of the promotional offers.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-subscriptions-_id_-relationships-promotionaloffers"/>
    public async Task<ResourceListResponse<ResourceIdentifier>> ListPromotionalOfferIdsForSubscriptionAsync(
        string subscriptionId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<ResourceIdentifier>>(
                path: $"/v1/subscriptions/{subscriptionId}/relationships/promotionalOffers",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the offer codes of an auto-renewable subscription.
    /// </summary>
    /// <param name="subscriptionId">The opaque resource ID of the subscription.</param>
    /// <param name="query">Optional query parameters such as the <c>territory</c> filter, fields, includes, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a list of Subscription Offer Codes resources.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-subscriptions-_id_-offercodes"/>
    public async Task<ResourceListResponse<SubscriptionOfferCode>> ListOfferCodesForSubscriptionAsync(
        string subscriptionId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<SubscriptionOfferCode>>(
                path: $"/v1/subscriptions/{subscriptionId}/offerCodes",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the IDs of the offer codes of an auto-renewable subscription.
    /// </summary>
    /// <param name="subscriptionId">The opaque resource ID of the subscription.</param>
    /// <param name="query">Optional query parameters such as a paging limit.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource IDs of the offer codes.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-subscriptions-_id_-relationships-offercodes"/>
    public async Task<ResourceListResponse<ResourceIdentifier>> ListOfferCodeIdsForSubscriptionAsync(
        string subscriptionId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<ResourceIdentifier>>(
                path: $"/v1/subscriptions/{subscriptionId}/relationships/offerCodes",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the win-back offers of an auto-renewable subscription, which win back customers who
    /// previously let the subscription lapse.
    /// </summary>
    /// <param name="subscriptionId">The opaque resource ID of the subscription.</param>
    /// <param name="query">Optional query parameters such as fields, includes, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a list of Win-Back Offers resources.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-subscriptions-_id_-winbackoffers"/>
    public async Task<ResourceListResponse<WinBackOffer>> ListWinBackOffersForSubscriptionAsync(
        string subscriptionId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<WinBackOffer>>(
                path: $"/v1/subscriptions/{subscriptionId}/winBackOffers",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the IDs of the win-back offers of an auto-renewable subscription.
    /// </summary>
    /// <param name="subscriptionId">The opaque resource ID of the subscription.</param>
    /// <param name="query">Optional query parameters such as a paging limit.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource IDs of the win-back offers.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-subscriptions-_id_-relationships-winbackoffers"/>
    public async Task<ResourceListResponse<ResourceIdentifier>> ListWinBackOfferIdsForSubscriptionAsync(
        string subscriptionId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<ResourceIdentifier>>(
                path: $"/v1/subscriptions/{subscriptionId}/relationships/winBackOffers",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads the territory availability of an auto-renewable subscription.
    /// </summary>
    /// <remarks>
    /// Apple deprecated this endpoint. Use
    /// <see cref="ListPlanAvailabilitiesForSubscriptionAsync(string, AppStoreConnectQuery, CancellationToken)"/>
    /// instead, which reports availability separately for each of the subscription's billing plans.
    /// </remarks>
    /// <param name="subscriptionId">The opaque resource ID of the subscription.</param>
    /// <param name="query">Optional query parameters such as fields, includes, and the limit on the available territories.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the Subscription Availabilities resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-subscriptions-_id_-subscriptionavailability"/>
    /// <seealso cref="ListPlanAvailabilitiesForSubscriptionAsync(string, AppStoreConnectQuery, CancellationToken)"/>
    [Obsolete("Apple deprecated this endpoint. Use ListPlanAvailabilitiesForSubscriptionAsync instead.")]
    public async Task<ResourceResponse<SubscriptionAvailability>> GetAvailabilityForSubscriptionAsync(
        string subscriptionId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<SubscriptionAvailability>>(
                path: $"/v1/subscriptions/{subscriptionId}/subscriptionAvailability",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the territory availability of each billing plan of an auto-renewable subscription.
    /// </summary>
    /// <param name="subscriptionId">The opaque resource ID of the subscription.</param>
    /// <param name="query">Optional query parameters such as fields, includes, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a list of Subscription Plan Availabilities resources.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-subscriptions-_id_-planavailabilities"/>
    public async Task<ResourceListResponse<SubscriptionPlanAvailability>> ListPlanAvailabilitiesForSubscriptionAsync(
        string subscriptionId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<SubscriptionPlanAvailability>>(
                path: $"/v1/subscriptions/{subscriptionId}/planAvailabilities",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the IDs of the plan availabilities of an auto-renewable subscription, one for each
    /// billing plan.
    /// </summary>
    /// <param name="subscriptionId">The opaque resource ID of the subscription.</param>
    /// <param name="query">Optional query parameters such as a paging limit.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource IDs of the plan availabilities.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-subscriptions-_id_-relationships-planavailabilities"/>
    public async Task<ResourceListResponse<ResourceIdentifier>> ListPlanAvailabilityIdsForSubscriptionAsync(
        string subscriptionId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<ResourceIdentifier>>(
                path: $"/v1/subscriptions/{subscriptionId}/relationships/planAvailabilities",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads the App Review screenshot of an auto-renewable subscription.
    /// </summary>
    /// <param name="subscriptionId">The opaque resource ID of the subscription.</param>
    /// <param name="query">Optional query parameters such as fields and includes.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the Subscription App Store Review Screenshots resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-subscriptions-_id_-appstorereviewscreenshot"/>
    public async Task<ResourceResponse<SubscriptionAppStoreReviewScreenshot>> GetAppStoreReviewScreenshotForSubscriptionAsync(
        string subscriptionId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<SubscriptionAppStoreReviewScreenshot>>(
                path: $"/v1/subscriptions/{subscriptionId}/appStoreReviewScreenshot",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads the ID of the App Review screenshot of an auto-renewable subscription.
    /// </summary>
    /// <param name="subscriptionId">The opaque resource ID of the subscription.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource ID of the screenshot.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-subscriptions-_id_-relationships-appstorereviewscreenshot"/>
    public async Task<ResourceResponse<ResourceIdentifier>> GetAppStoreReviewScreenshotIdForSubscriptionAsync(
        string subscriptionId,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<ResourceIdentifier>>(
                path: $"/v1/subscriptions/{subscriptionId}/relationships/appStoreReviewScreenshot",
                method: HttpMethod.Get,
                queryParameters: null,
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the promotional images of an auto-renewable subscription. Apple replaced this endpoint
    /// with <see cref="ListImagesForSubscriptionVersionAsync"/>, which lists the images of one
    /// subscription version.
    /// </summary>
    /// <param name="subscriptionId">The opaque resource ID of the subscription.</param>
    /// <param name="query">Optional query parameters such as fields, includes, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a list of Subscription Images resources.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-subscriptions-_id_-images"/>
    [Obsolete("Apple deprecated this endpoint in App Store Connect API 4.4.1. Use ListImagesForSubscriptionVersionAsync instead.")]
    public async Task<ResourceListResponse<SubscriptionImage>> ListImagesForSubscriptionAsync(
        string subscriptionId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<SubscriptionImage>>(
                path: $"/v1/subscriptions/{subscriptionId}/images",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the versions of an auto-renewable subscription, with the state of each, so you can find
    /// the current draft, the most recently approved version, and any version in review.
    /// </summary>
    /// <remarks>
    /// Apple says each subscription has a version. Before you call
    /// <see cref="CreateSubscriptionVersionAsync"/>, filter this list on the
    /// <c>PREPARE_FOR_SUBMISSION</c> state and reuse the draft it returns, if any. Add
    /// <c>include=localizations</c> or <c>include=images</c> to read each version's metadata in the
    /// same call.
    /// </remarks>
    /// <param name="subscriptionId">The opaque resource ID of the subscription.</param>
    /// <param name="query">Optional query parameters such as the <c>state</c> filter, fields, includes, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a list of Subscription Versions resources.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-subscriptions-_id_-versions"/>
    public async Task<ResourceListResponse<SubscriptionVersion>> ListVersionsForSubscriptionAsync(
        string subscriptionId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<SubscriptionVersion>>(
                path: $"/v1/subscriptions/{subscriptionId}/versions",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the IDs of the versions of an auto-renewable subscription.
    /// </summary>
    /// <param name="subscriptionId">The opaque resource ID of the subscription.</param>
    /// <param name="query">Optional query parameters such as a paging limit.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource IDs of the versions.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-subscriptions-_id_-relationships-versions"/>
    public async Task<ResourceListResponse<ResourceIdentifier>> ListVersionIdsForSubscriptionAsync(
        string subscriptionId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<ResourceIdentifier>>(
                path: $"/v1/subscriptions/{subscriptionId}/relationships/versions",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads the promotion of an auto-renewable subscription, which is how the subscription appears
    /// as a promoted in-app purchase on your App Store product page.
    /// </summary>
    /// <param name="subscriptionId">The opaque resource ID of the subscription.</param>
    /// <param name="query">Optional query parameters such as fields and includes.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the Promoted Purchases resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-subscriptions-_id_-promotedpurchase"/>
    public async Task<ResourceResponse<PromotedPurchase>> GetPromotedPurchaseForSubscriptionAsync(
        string subscriptionId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<PromotedPurchase>>(
                path: $"/v1/subscriptions/{subscriptionId}/promotedPurchase",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads the ID of the promotion of an auto-renewable subscription.
    /// </summary>
    /// <param name="subscriptionId">The opaque resource ID of the subscription.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource ID of the promoted purchase.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-subscriptions-_id_-relationships-promotedpurchase"/>
    public async Task<ResourceResponse<ResourceIdentifier>> GetPromotedPurchaseIdForSubscriptionAsync(
        string subscriptionId,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<ResourceIdentifier>>(
                path: $"/v1/subscriptions/{subscriptionId}/relationships/promotedPurchase",
                method: HttpMethod.Get,
                queryParameters: null,
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Adds localized metadata for one locale to an auto-renewable subscription. Apple replaced it
    /// with <see cref="CreateSubscriptionLocalizationV2Async"/>, which adds the localization to a
    /// subscription version.
    /// </summary>
    /// <param name="request">The localization to create, including the subscription it belongs to.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the new Subscription Localizations resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/post-v1-subscriptionlocalizations"/>
    [Obsolete("Apple deprecated this endpoint in App Store Connect API 4.4.1. Use CreateSubscriptionLocalizationV2Async instead.")]
    public async Task<ResourceResponse<SubscriptionLocalization>> CreateSubscriptionLocalizationAsync(
        SubscriptionLocalizationCreateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<SubscriptionLocalization>>(
                path: "/v1/subscriptionLocalizations",
                method: HttpMethod.Post,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads the localized metadata of an auto-renewable subscription for one locale. Apple replaced
    /// it with <see cref="GetSubscriptionLocalizationV2Async"/>.
    /// </summary>
    /// <param name="subscriptionLocalizationId">The opaque resource ID of the localization.</param>
    /// <param name="query">Optional query parameters such as fields and includes.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the Subscription Localizations resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-subscriptionlocalizations-_id_"/>
    [Obsolete("Apple deprecated this endpoint in App Store Connect API 4.4.1. Use GetSubscriptionLocalizationV2Async instead.")]
    public async Task<ResourceResponse<SubscriptionLocalization>> GetSubscriptionLocalizationAsync(
        string subscriptionLocalizationId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<SubscriptionLocalization>>(
                path: $"/v1/subscriptionLocalizations/{subscriptionLocalizationId}",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Changes the localized name or description of an auto-renewable subscription for one locale.
    /// Apple replaced this endpoint with <see cref="UpdateSubscriptionLocalizationV2Async"/>.
    /// </summary>
    /// <param name="subscriptionLocalizationId">The opaque resource ID of the localization to update.</param>
    /// <param name="request">The attributes to change.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the updated Subscription Localizations resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/patch-v1-subscriptionlocalizations-_id_"/>
    [Obsolete("Apple deprecated this endpoint in App Store Connect API 4.4.1. Use UpdateSubscriptionLocalizationV2Async instead.")]
    public async Task<ResourceResponse<SubscriptionLocalization>> UpdateSubscriptionLocalizationAsync(
        string subscriptionLocalizationId,
        SubscriptionLocalizationUpdateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<SubscriptionLocalization>>(
                path: $"/v1/subscriptionLocalizations/{subscriptionLocalizationId}",
                method: HttpMethod.Patch,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Removes the localized metadata of an auto-renewable subscription for one locale. Apple replaced
    /// it with <see cref="DeleteSubscriptionLocalizationV2Async"/>.
    /// </summary>
    /// <param name="subscriptionLocalizationId">The opaque resource ID of the localization to delete.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task that completes once App Store Connect deleted the localization.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/delete-v1-subscriptionlocalizations-_id_"/>
    [Obsolete("Apple deprecated this endpoint in App Store Connect API 4.4.1. Use DeleteSubscriptionLocalizationV2Async instead.")]
    public async Task DeleteSubscriptionLocalizationAsync(
        string subscriptionLocalizationId,
        CancellationToken cancellationToken = default)
    {
        await MakeRequestAsync<object>(
                path: $"/v1/subscriptionLocalizations/{subscriptionLocalizationId}",
                method: HttpMethod.Delete,
                queryParameters: null,
                body: null,
                parseResponse: false,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Submits an auto-renewable subscription and its metadata to App Review. Apple replaced this
    /// endpoint with the review submission workflow, which submits a subscription version through
    /// <see cref="CreateReviewSubmissionAsync"/>, <see cref="CreateReviewSubmissionItemAsync"/>,
    /// and <see cref="UpdateReviewSubmissionAsync"/>.
    /// </summary>
    /// <param name="request">The submission to create, which names the subscription to submit.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the new Subscription Submissions resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/post-v1-subscriptionsubmissions"/>
    [Obsolete("Apple deprecated this endpoint in App Store Connect API 4.4.1. Submit through a review submission instead, with CreateReviewSubmissionAsync, CreateReviewSubmissionItemAsync and UpdateReviewSubmissionAsync.")]
    public async Task<ResourceResponse<SubscriptionSubmission>> CreateSubscriptionSubmissionAsync(
        SubscriptionSubmissionCreateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<SubscriptionSubmission>>(
                path: "/v1/subscriptionSubmissions",
                method: HttpMethod.Post,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reserves an App Review screenshot for an auto-renewable subscription. Upload the file's
    /// bytes with the upload operations of the response, then commit it with
    /// <see cref="UpdateSubscriptionAppStoreReviewScreenshotAsync"/>.
    /// </summary>
    /// <param name="request">The screenshot to reserve, including its file name and size.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the reserved Subscription App Store Review Screenshots resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/post-v1-subscriptionappstorereviewscreenshots"/>
    public async Task<ResourceResponse<SubscriptionAppStoreReviewScreenshot>> CreateSubscriptionAppStoreReviewScreenshotAsync(
        SubscriptionAppStoreReviewScreenshotCreateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<SubscriptionAppStoreReviewScreenshot>>(
                path: "/v1/subscriptionAppStoreReviewScreenshots",
                method: HttpMethod.Post,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads the information of a single subscription App Review screenshot, including the state of
    /// its asset delivery.
    /// </summary>
    /// <param name="subscriptionAppStoreReviewScreenshotId">The opaque resource ID of the screenshot.</param>
    /// <param name="query">Optional query parameters such as fields and includes.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the Subscription App Store Review Screenshots resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-subscriptionappstorereviewscreenshots-_id_"/>
    public async Task<ResourceResponse<SubscriptionAppStoreReviewScreenshot>> GetSubscriptionAppStoreReviewScreenshotAsync(
        string subscriptionAppStoreReviewScreenshotId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<SubscriptionAppStoreReviewScreenshot>>(
                path: $"/v1/subscriptionAppStoreReviewScreenshots/{subscriptionAppStoreReviewScreenshotId}",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Commits a subscription App Review screenshot once every upload operation finished, by
    /// sending the checksum of the file you uploaded.
    /// </summary>
    /// <param name="subscriptionAppStoreReviewScreenshotId">The opaque resource ID of the reserved screenshot.</param>
    /// <param name="request">The checksum of the uploaded file, and the flag that marks the upload complete.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the updated Subscription App Store Review Screenshots resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/patch-v1-subscriptionappstorereviewscreenshots-_id_"/>
    public async Task<ResourceResponse<SubscriptionAppStoreReviewScreenshot>> UpdateSubscriptionAppStoreReviewScreenshotAsync(
        string subscriptionAppStoreReviewScreenshotId,
        SubscriptionAppStoreReviewScreenshotUpdateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<SubscriptionAppStoreReviewScreenshot>>(
                path: $"/v1/subscriptionAppStoreReviewScreenshots/{subscriptionAppStoreReviewScreenshotId}",
                method: HttpMethod.Patch,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Deletes a subscription App Review screenshot.
    /// </summary>
    /// <param name="subscriptionAppStoreReviewScreenshotId">The opaque resource ID of the screenshot to delete.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task that completes once App Store Connect deleted the screenshot.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/delete-v1-subscriptionappstorereviewscreenshots-_id_"/>
    public async Task DeleteSubscriptionAppStoreReviewScreenshotAsync(
        string subscriptionAppStoreReviewScreenshotId,
        CancellationToken cancellationToken = default)
    {
        await MakeRequestAsync<object>(
                path: $"/v1/subscriptionAppStoreReviewScreenshots/{subscriptionAppStoreReviewScreenshotId}",
                method: HttpMethod.Delete,
                queryParameters: null,
                body: null,
                parseResponse: false,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reserves a promotional image for an auto-renewable subscription. Upload the file's bytes
    /// with the upload operations of the response, then commit it with
    /// <see cref="UpdateSubscriptionImageAsync"/>. Apple replaced this endpoint with
    /// <see cref="CreateSubscriptionImageV2Async"/>, which reserves the image on a subscription
    /// version.
    /// </summary>
    /// <param name="request">The image to reserve, including its file name and size.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the reserved Subscription Images resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/post-v1-subscriptionimages"/>
    [Obsolete("Apple deprecated this endpoint in App Store Connect API 4.4.1. Use CreateSubscriptionImageV2Async instead.")]
    public async Task<ResourceResponse<SubscriptionImage>> CreateSubscriptionImageAsync(
        SubscriptionImageCreateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<SubscriptionImage>>(
                path: "/v1/subscriptionImages",
                method: HttpMethod.Post,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads the information of a single subscription promotional image, including its upload and
    /// review state. Apple replaced this endpoint with <see cref="GetSubscriptionImageV2Async"/>.
    /// </summary>
    /// <param name="subscriptionImageId">The opaque resource ID of the image.</param>
    /// <param name="query">Optional query parameters such as fields and includes.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the Subscription Images resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-subscriptionimages-_id_"/>
    [Obsolete("Apple deprecated this endpoint in App Store Connect API 4.4.1. Use GetSubscriptionImageV2Async instead.")]
    public async Task<ResourceResponse<SubscriptionImage>> GetSubscriptionImageAsync(
        string subscriptionImageId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<SubscriptionImage>>(
                path: $"/v1/subscriptionImages/{subscriptionImageId}",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Commits a subscription promotional image once every upload operation finished, by sending
    /// the checksum of the file you uploaded. Apple replaced this endpoint with
    /// <see cref="UpdateSubscriptionImageV2Async"/>.
    /// </summary>
    /// <param name="subscriptionImageId">The opaque resource ID of the reserved image.</param>
    /// <param name="request">The checksum of the uploaded file, and the flag that marks the upload complete.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the updated Subscription Images resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/patch-v1-subscriptionimages-_id_"/>
    [Obsolete("Apple deprecated this endpoint in App Store Connect API 4.4.1. Use UpdateSubscriptionImageV2Async instead.")]
    public async Task<ResourceResponse<SubscriptionImage>> UpdateSubscriptionImageAsync(
        string subscriptionImageId,
        SubscriptionImageUpdateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<SubscriptionImage>>(
                path: $"/v1/subscriptionImages/{subscriptionImageId}",
                method: HttpMethod.Patch,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Deletes a promotional image of an auto-renewable subscription. Apple replaced this endpoint with
    /// <see cref="DeleteSubscriptionImageV2Async"/>.
    /// </summary>
    /// <param name="subscriptionImageId">The opaque resource ID of the image to delete.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task that completes once App Store Connect deleted the image.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/delete-v1-subscriptionimages-_id_"/>
    [Obsolete("Apple deprecated this endpoint in App Store Connect API 4.4.1. Use DeleteSubscriptionImageV2Async instead.")]
    public async Task DeleteSubscriptionImageAsync(
        string subscriptionImageId,
        CancellationToken cancellationToken = default)
    {
        await MakeRequestAsync<object>(
                path: $"/v1/subscriptionImages/{subscriptionImageId}",
                method: HttpMethod.Delete,
                queryParameters: null,
                body: null,
                parseResponse: false,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Creates a draft version of an auto-renewable subscription, which holds the localized metadata
    /// and promotional images that go through App Review together. Attach localizations with
    /// <see cref="CreateSubscriptionLocalizationV2Async"/> and images with
    /// <see cref="CreateSubscriptionImageV2Async"/>, then submit the version through a review
    /// submission.
    /// </summary>
    /// <remarks>
    /// <para>
    /// The new version starts in <c>PREPARE_FOR_SUBMISSION</c>, the only state in which you can add,
    /// change, or remove its localizations and images. Once it moves on, create a new version to
    /// change the metadata.
    /// </para>
    /// <para>
    /// Apple says each subscription has a version, so list the subscription's versions with
    /// <see cref="ListVersionsForSubscriptionAsync"/>, filtered on the <c>PREPARE_FOR_SUBMISSION</c>
    /// state, and reuse a draft before you create one. Apple describes a new version as capturing
    /// the subscription's current localized metadata and images.
    /// </para>
    /// </remarks>
    /// <param name="request">The version to create, which names the subscription it belongs to.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the new Subscription Versions resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/post-v1-subscriptionversions"/>
    public async Task<ResourceResponse<SubscriptionVersion>> CreateSubscriptionVersionAsync(
        SubscriptionVersionCreateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<SubscriptionVersion>>(
                path: "/v1/subscriptionVersions",
                method: HttpMethod.Post,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads a subscription version, including its state. Poll it after you submit the version to
    /// follow it through App Review.
    /// </summary>
    /// <param name="subscriptionVersionId">The opaque resource ID of the subscription version.</param>
    /// <param name="query">Optional query parameters such as fields, includes, and per-relationship paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the Subscription Versions resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-subscriptionversions-_id_"/>
    public async Task<ResourceResponse<SubscriptionVersion>> GetSubscriptionVersionAsync(
        string subscriptionVersionId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<SubscriptionVersion>>(
                path: $"/v1/subscriptionVersions/{subscriptionVersionId}",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the localized display names and descriptions of a subscription version, one entry per
    /// locale.
    /// </summary>
    /// <param name="subscriptionVersionId">The opaque resource ID of the subscription version.</param>
    /// <param name="query">Optional query parameters such as fields, includes, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a list of Subscription Localizations resources.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-subscriptionversions-_id_-localizations"/>
    public async Task<ResourceListResponse<SubscriptionLocalizationV2>> ListLocalizationsForSubscriptionVersionAsync(
        string subscriptionVersionId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<SubscriptionLocalizationV2>>(
                path: $"/v1/subscriptionVersions/{subscriptionVersionId}/localizations",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the IDs of the localizations of a subscription version.
    /// </summary>
    /// <param name="subscriptionVersionId">The opaque resource ID of the subscription version.</param>
    /// <param name="query">Optional query parameters such as a paging limit.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource IDs of the localizations.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-subscriptionversions-_id_-relationships-localizations"/>
    public async Task<ResourceListResponse<ResourceIdentifier>> ListLocalizationIdsForSubscriptionVersionAsync(
        string subscriptionVersionId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<ResourceIdentifier>>(
                path: $"/v1/subscriptionVersions/{subscriptionVersionId}/relationships/localizations",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the promotional images of a subscription version.
    /// </summary>
    /// <param name="subscriptionVersionId">The opaque resource ID of the subscription version.</param>
    /// <param name="query">Optional query parameters such as fields and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a list of Subscription Images resources.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-subscriptionversions-_id_-images"/>
    public async Task<ResourceListResponse<SubscriptionImageV2>> ListImagesForSubscriptionVersionAsync(
        string subscriptionVersionId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<SubscriptionImageV2>>(
                path: $"/v1/subscriptionVersions/{subscriptionVersionId}/images",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the IDs of the promotional images of a subscription version.
    /// </summary>
    /// <param name="subscriptionVersionId">The opaque resource ID of the subscription version.</param>
    /// <param name="query">Optional query parameters such as a paging limit.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource IDs of the images.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-subscriptionversions-_id_-relationships-images"/>
    public async Task<ResourceListResponse<ResourceIdentifier>> ListImageIdsForSubscriptionVersionAsync(
        string subscriptionVersionId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<ResourceIdentifier>>(
                path: $"/v1/subscriptionVersions/{subscriptionVersionId}/relationships/images",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads the promotional image attached to a subscription version.
    /// </summary>
    /// <param name="subscriptionVersionId">The opaque resource ID of the subscription version.</param>
    /// <param name="query">Optional query parameters such as fields.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the Subscription Images resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-subscriptionversions-_id_-image"/>
    public async Task<ResourceResponse<SubscriptionImageV2>> GetImageForSubscriptionVersionAsync(
        string subscriptionVersionId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<SubscriptionImageV2>>(
                path: $"/v1/subscriptionVersions/{subscriptionVersionId}/image",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads the ID of the promotional image attached to a subscription version.
    /// </summary>
    /// <param name="subscriptionVersionId">The opaque resource ID of the subscription version.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource ID of the image.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-subscriptionversions-_id_-relationships-image"/>
    public async Task<ResourceResponse<ResourceIdentifier>> GetImageIdForSubscriptionVersionAsync(
        string subscriptionVersionId,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<ResourceIdentifier>>(
                path: $"/v1/subscriptionVersions/{subscriptionVersionId}/relationships/image",
                method: HttpMethod.Get,
                queryParameters: null,
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Adds a localized display name and description for one locale to a subscription version. You
    /// can add localizations only while the version is in <c>PREPARE_FOR_SUBMISSION</c>.
    /// </summary>
    /// <param name="request">The localization to create, including the subscription version it belongs to.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the new Subscription Localizations resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/post-v2-subscriptionlocalizations"/>
    public async Task<ResourceResponse<SubscriptionLocalizationV2>> CreateSubscriptionLocalizationV2Async(
        SubscriptionLocalizationV2CreateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<SubscriptionLocalizationV2>>(
                path: "/v2/subscriptionLocalizations",
                method: HttpMethod.Post,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads the localized display name and description of a subscription version for one locale.
    /// </summary>
    /// <param name="subscriptionLocalizationId">The opaque resource ID of the localization.</param>
    /// <param name="query">Optional query parameters such as fields and includes.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the Subscription Localizations resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v2-subscriptionlocalizations-_id_"/>
    public async Task<ResourceResponse<SubscriptionLocalizationV2>> GetSubscriptionLocalizationV2Async(
        string subscriptionLocalizationId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<SubscriptionLocalizationV2>>(
                path: $"/v2/subscriptionLocalizations/{subscriptionLocalizationId}",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Changes the localized display name or description of a subscription version for one locale.
    /// You can change localizations only while the version is in <c>PREPARE_FOR_SUBMISSION</c>.
    /// </summary>
    /// <param name="subscriptionLocalizationId">The opaque resource ID of the localization to update.</param>
    /// <param name="request">The attributes to change.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the updated Subscription Localizations resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/patch-v2-subscriptionlocalizations-_id_"/>
    public async Task<ResourceResponse<SubscriptionLocalizationV2>> UpdateSubscriptionLocalizationV2Async(
        string subscriptionLocalizationId,
        SubscriptionLocalizationV2UpdateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<SubscriptionLocalizationV2>>(
                path: $"/v2/subscriptionLocalizations/{subscriptionLocalizationId}",
                method: HttpMethod.Patch,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Removes the localized display name and description of one locale from a subscription
    /// version. You can remove localizations only while the version is in
    /// <c>PREPARE_FOR_SUBMISSION</c>.
    /// </summary>
    /// <param name="subscriptionLocalizationId">The opaque resource ID of the localization to delete.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task that completes once App Store Connect deleted the localization.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/delete-v2-subscriptionlocalizations-_id_"/>
    public async Task DeleteSubscriptionLocalizationV2Async(
        string subscriptionLocalizationId,
        CancellationToken cancellationToken = default)
    {
        await MakeRequestAsync<object>(
                path: $"/v2/subscriptionLocalizations/{subscriptionLocalizationId}",
                method: HttpMethod.Delete,
                queryParameters: null,
                body: null,
                parseResponse: false,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reserves a promotional image for a subscription version. Upload the file's bytes to the upload
    /// operations of the response with
    /// <see cref="UploadAssetAsync(System.Collections.Generic.IEnumerable{UploadOperation}, byte[], CancellationToken)"/>,
    /// then commit it with <see cref="UpdateSubscriptionImageV2Async"/>.
    /// </summary>
    /// <param name="request">The image to reserve, including its file name, its size, and the subscription version it belongs to.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the reserved Subscription Images resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/post-v2-subscriptionimages"/>
    public async Task<ResourceResponse<SubscriptionImageV2>> CreateSubscriptionImageV2Async(
        SubscriptionImageV2CreateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<SubscriptionImageV2>>(
                path: "/v2/subscriptionImages",
                method: HttpMethod.Post,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads a promotional image of a subscription version, including the delivery state of its
    /// asset.
    /// </summary>
    /// <param name="subscriptionImageId">The opaque resource ID of the image.</param>
    /// <param name="query">Optional query parameters such as fields.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the Subscription Images resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v2-subscriptionimages-_id_"/>
    public async Task<ResourceResponse<SubscriptionImageV2>> GetSubscriptionImageV2Async(
        string subscriptionImageId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<SubscriptionImageV2>>(
                path: $"/v2/subscriptionImages/{subscriptionImageId}",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Commits a promotional image of a subscription version once every upload operation finished.
    /// The request carries only the <c>uploaded</c> flag, with no checksum.
    /// </summary>
    /// <param name="subscriptionImageId">The opaque resource ID of the reserved image.</param>
    /// <param name="request">The flag that marks the upload complete.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the updated Subscription Images resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/patch-v2-subscriptionimages-_id_"/>
    public async Task<ResourceResponse<SubscriptionImageV2>> UpdateSubscriptionImageV2Async(
        string subscriptionImageId,
        SubscriptionImageV2UpdateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<SubscriptionImageV2>>(
                path: $"/v2/subscriptionImages/{subscriptionImageId}",
                method: HttpMethod.Patch,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Deletes a promotional image from a subscription version. You can remove images only while
    /// the version is in <c>PREPARE_FOR_SUBMISSION</c>.
    /// </summary>
    /// <param name="subscriptionImageId">The opaque resource ID of the image to delete.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task that completes once App Store Connect deleted the image.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/delete-v2-subscriptionimages-_id_"/>
    public async Task DeleteSubscriptionImageV2Async(
        string subscriptionImageId,
        CancellationToken cancellationToken = default)
    {
        await MakeRequestAsync<object>(
                path: $"/v2/subscriptionImages/{subscriptionImageId}",
                method: HttpMethod.Delete,
                queryParameters: null,
                body: null,
                parseResponse: false,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }
}
