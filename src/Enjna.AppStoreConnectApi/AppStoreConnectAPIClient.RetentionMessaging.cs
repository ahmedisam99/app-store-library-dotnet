using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Enjna.AppStoreConnectApi.Models;

namespace Enjna.AppStoreConnectApi;

public partial class AppStoreConnectAPIClient
{
    /// <summary>
    /// Lists the retention messages of an app.
    /// </summary>
    /// <param name="appId">The opaque resource ID of the app.</param>
    /// <param name="query">Optional query parameters such as fields, includes, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a list of Retention Messages resources.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-apps-_id_-retentionmessages"/>
    public async Task<ResourceListResponse<RetentionMessage>> ListRetentionMessagesForAppAsync(
        string appId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<RetentionMessage>>(
                path: $"/v1/apps/{appId}/retentionMessages",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the IDs of the retention messages of an app.
    /// </summary>
    /// <param name="appId">The opaque resource ID of the app.</param>
    /// <param name="query">Optional query parameters such as a paging limit.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource IDs of the retention messages.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-apps-_id_-relationships-retentionmessages"/>
    public async Task<ResourceListResponse<ResourceIdentifier>> ListRetentionMessageIdsForAppAsync(
        string appId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<ResourceIdentifier>>(
                path: $"/v1/apps/{appId}/relationships/retentionMessages",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Creates a retention message, which people see when they start to cancel an auto-renewable
    /// subscription. Add its content with a version and localizations.
    /// </summary>
    /// <param name="request">The message to create, and the app it belongs to.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the Retention Messages resource you created.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/post-v1-retentionmessages"/>
    public async Task<ResourceResponse<RetentionMessage>> CreateRetentionMessageAsync(
        RetentionMessageCreateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<RetentionMessage>>(
                path: "/v1/retentionMessages",
                method: HttpMethod.Post,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads one retention message.
    /// </summary>
    /// <param name="retentionMessageId">The opaque resource ID of the retention message.</param>
    /// <param name="query">Optional query parameters such as fields, includes, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the Retention Messages resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-retentionmessages-_id_"/>
    public async Task<ResourceResponse<RetentionMessage>> GetRetentionMessageAsync(
        string retentionMessageId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<RetentionMessage>>(
                path: $"/v1/retentionMessages/{retentionMessageId}",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Deletes a retention message.
    /// </summary>
    /// <param name="retentionMessageId">The opaque resource ID of the retention message to delete.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task that completes once the App Store Connect API accepted the deletion.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/delete-v1-retentionmessages-_id_"/>
    public async Task DeleteRetentionMessageAsync(
        string retentionMessageId,
        CancellationToken cancellationToken = default)
    {
        await MakeRequestAsync<object>(
                path: $"/v1/retentionMessages/{retentionMessageId}",
                method: HttpMethod.Delete,
                queryParameters: null,
                body: null,
                parseResponse: false,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the auto-renewable subscriptions that use a retention message.
    /// </summary>
    /// <param name="retentionMessageId">The opaque resource ID of the retention message.</param>
    /// <param name="query">Optional query parameters such as filters, sorting, fields, includes, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a list of Subscriptions resources.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-retentionmessages-_id_-subscriptions"/>
    public async Task<ResourceListResponse<Subscription>> ListSubscriptionsForRetentionMessageAsync(
        string retentionMessageId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<Subscription>>(
                path: $"/v1/retentionMessages/{retentionMessageId}/subscriptions",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the IDs of the auto-renewable subscriptions that use a retention message.
    /// </summary>
    /// <param name="retentionMessageId">The opaque resource ID of the retention message.</param>
    /// <param name="query">Optional query parameters such as a paging limit.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource IDs of the subscriptions.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-retentionmessages-_id_-relationships-subscriptions"/>
    public async Task<ResourceListResponse<ResourceIdentifier>> ListSubscriptionIdsForRetentionMessageAsync(
        string retentionMessageId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<ResourceIdentifier>>(
                path: $"/v1/retentionMessages/{retentionMessageId}/relationships/subscriptions",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the versions of a retention message.
    /// </summary>
    /// <param name="retentionMessageId">The opaque resource ID of the retention message.</param>
    /// <param name="query">Optional query parameters such as fields, includes, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a list of Retention Message Versions resources.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-retentionmessages-_id_-versions"/>
    public async Task<ResourceListResponse<RetentionMessageVersion>> ListVersionsForRetentionMessageAsync(
        string retentionMessageId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<RetentionMessageVersion>>(
                path: $"/v1/retentionMessages/{retentionMessageId}/versions",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the IDs of the versions of a retention message.
    /// </summary>
    /// <param name="retentionMessageId">The opaque resource ID of the retention message.</param>
    /// <param name="query">Optional query parameters such as a paging limit.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource IDs of the versions.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-retentionmessages-_id_-relationships-versions"/>
    public async Task<ResourceListResponse<ResourceIdentifier>> ListVersionIdsForRetentionMessageAsync(
        string retentionMessageId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<ResourceIdentifier>>(
                path: $"/v1/retentionMessages/{retentionMessageId}/relationships/versions",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Creates a version of a retention message. To have App Review look at it, add it to a review
    /// submission.
    /// </summary>
    /// <remarks>
    /// You can't change or delete a version after you create it. To change approved content, create
    /// a new version.
    /// </remarks>
    /// <param name="request">The message the version belongs to, and the image to show with it.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the Retention Message Versions resource you created.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/post-v1-retentionmessageversions"/>
    public async Task<ResourceResponse<RetentionMessageVersion>> CreateRetentionMessageVersionAsync(
        RetentionMessageVersionCreateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<RetentionMessageVersion>>(
                path: "/v1/retentionMessageVersions",
                method: HttpMethod.Post,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads one version of a retention message, including its review state.
    /// </summary>
    /// <param name="retentionMessageVersionId">The opaque resource ID of the retention message version.</param>
    /// <param name="query">Optional query parameters such as fields, includes, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the Retention Message Versions resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-retentionmessageversions-_id_"/>
    public async Task<ResourceResponse<RetentionMessageVersion>> GetRetentionMessageVersionAsync(
        string retentionMessageVersionId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<RetentionMessageVersion>>(
                path: $"/v1/retentionMessageVersions/{retentionMessageVersionId}",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the localizations of a retention message version.
    /// </summary>
    /// <param name="retentionMessageVersionId">The opaque resource ID of the retention message version.</param>
    /// <param name="query">Optional query parameters such as fields, includes, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a list of Retention Message Localizations resources.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-retentionmessageversions-_id_-localizations"/>
    public async Task<ResourceListResponse<RetentionMessageLocalization>> ListLocalizationsForRetentionMessageVersionAsync(
        string retentionMessageVersionId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<RetentionMessageLocalization>>(
                path: $"/v1/retentionMessageVersions/{retentionMessageVersionId}/localizations",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the IDs of the localizations of a retention message version.
    /// </summary>
    /// <param name="retentionMessageVersionId">The opaque resource ID of the retention message version.</param>
    /// <param name="query">Optional query parameters such as a paging limit.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource IDs of the localizations.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-retentionmessageversions-_id_-relationships-localizations"/>
    public async Task<ResourceListResponse<ResourceIdentifier>> ListLocalizationIdsForRetentionMessageVersionAsync(
        string retentionMessageVersionId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<ResourceIdentifier>>(
                path: $"/v1/retentionMessageVersions/{retentionMessageVersionId}/relationships/localizations",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads the asset library placement of the image that a retention message version shows.
    /// </summary>
    /// <param name="retentionMessageVersionId">The opaque resource ID of the retention message version.</param>
    /// <param name="query">Optional query parameters such as fields and includes.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the App Asset Library Placements resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-retentionmessageversions-_id_-placement"/>
    public async Task<ResourceResponse<AppAssetLibraryPlacement>> GetPlacementForRetentionMessageVersionAsync(
        string retentionMessageVersionId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<AppAssetLibraryPlacement>>(
                path: $"/v1/retentionMessageVersions/{retentionMessageVersionId}/placement",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads the ID of the asset library placement of the image that a retention message version
    /// shows.
    /// </summary>
    /// <param name="retentionMessageVersionId">The opaque resource ID of the retention message version.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource ID of the placement.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-retentionmessageversions-_id_-relationships-placement"/>
    public async Task<ResourceResponse<ResourceIdentifier>> GetPlacementIdForRetentionMessageVersionAsync(
        string retentionMessageVersionId,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<ResourceIdentifier>>(
                path: $"/v1/retentionMessageVersions/{retentionMessageVersionId}/relationships/placement",
                method: HttpMethod.Get,
                queryParameters: null,
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Adds the text of a retention message version in one locale.
    /// </summary>
    /// <param name="request">The text to add, and the version it belongs to.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the Retention Message Localizations resource you created.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/post-v1-retentionmessagelocalizations"/>
    public async Task<ResourceResponse<RetentionMessageLocalization>> CreateRetentionMessageLocalizationAsync(
        RetentionMessageLocalizationCreateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<RetentionMessageLocalization>>(
                path: "/v1/retentionMessageLocalizations",
                method: HttpMethod.Post,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads the text of a retention message version in one locale.
    /// </summary>
    /// <param name="retentionMessageLocalizationId">The opaque resource ID of the localization.</param>
    /// <param name="query">Optional query parameters such as fields and includes.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the Retention Message Localizations resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-retentionmessagelocalizations-_id_"/>
    public async Task<ResourceResponse<RetentionMessageLocalization>> GetRetentionMessageLocalizationAsync(
        string retentionMessageLocalizationId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<RetentionMessageLocalization>>(
                path: $"/v1/retentionMessageLocalizations/{retentionMessageLocalizationId}",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Changes the text of a retention message version in one locale.
    /// </summary>
    /// <param name="retentionMessageLocalizationId">The opaque resource ID of the localization.</param>
    /// <param name="request">The text to change.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the updated Retention Message Localizations resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/patch-v1-retentionmessagelocalizations-_id_"/>
    public async Task<ResourceResponse<RetentionMessageLocalization>> UpdateRetentionMessageLocalizationAsync(
        string retentionMessageLocalizationId,
        RetentionMessageLocalizationUpdateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<RetentionMessageLocalization>>(
                path: $"/v1/retentionMessageLocalizations/{retentionMessageLocalizationId}",
                method: HttpMethod.Patch,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Deletes the text of a retention message version in one locale.
    /// </summary>
    /// <param name="retentionMessageLocalizationId">The opaque resource ID of the localization to delete.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task that completes once the App Store Connect API accepted the deletion.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/delete-v1-retentionmessagelocalizations-_id_"/>
    public async Task DeleteRetentionMessageLocalizationAsync(
        string retentionMessageLocalizationId,
        CancellationToken cancellationToken = default)
    {
        await MakeRequestAsync<object>(
                path: $"/v1/retentionMessageLocalizations/{retentionMessageLocalizationId}",
                method: HttpMethod.Delete,
                queryParameters: null,
                body: null,
                parseResponse: false,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads the retention message of an auto-renewable subscription.
    /// </summary>
    /// <param name="subscriptionId">The opaque resource ID of the subscription.</param>
    /// <param name="query">Optional query parameters such as fields, includes, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the Retention Messages resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-subscriptions-_id_-retentionmessage"/>
    public async Task<ResourceResponse<RetentionMessage>> GetRetentionMessageForSubscriptionAsync(
        string subscriptionId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<RetentionMessage>>(
                path: $"/v1/subscriptions/{subscriptionId}/retentionMessage",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads the ID of the retention message of an auto-renewable subscription.
    /// </summary>
    /// <param name="subscriptionId">The opaque resource ID of the subscription.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource ID of the retention message.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-subscriptions-_id_-relationships-retentionmessage"/>
    public async Task<ResourceResponse<ResourceIdentifier>> GetRetentionMessageIdForSubscriptionAsync(
        string subscriptionId,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<ResourceIdentifier>>(
                path: $"/v1/subscriptions/{subscriptionId}/relationships/retentionMessage",
                method: HttpMethod.Get,
                queryParameters: null,
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Assigns a retention message to an auto-renewable subscription, in place of the one it has.
    /// </summary>
    /// <param name="subscriptionId">The opaque resource ID of the subscription.</param>
    /// <param name="retentionMessageId">The opaque resource ID of the retention message to assign.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task that completes once the App Store Connect API accepts the change.</returns>
    /// <exception cref="ArgumentNullException">Thrown when the retention message ID is <c>null</c>.</exception>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/patch-v1-subscriptions-_id_-relationships-retentionmessage"/>
    public async Task ReplaceRetentionMessageForSubscriptionAsync(
        string subscriptionId,
        string retentionMessageId,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(retentionMessageId);

        await MakeRequestAsync<object>(
                path: $"/v1/subscriptions/{subscriptionId}/relationships/retentionMessage",
                method: HttpMethod.Patch,
                queryParameters: null,
                body: RelationshipDeclaration.To("retentionMessages", retentionMessageId),
                parseResponse: false,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the retention offers that appear with the retention message of an auto-renewable
    /// subscription.
    /// </summary>
    /// <param name="subscriptionId">The opaque resource ID of the subscription.</param>
    /// <param name="query">Optional query parameters such as fields, includes, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a list of Retention Offers resources.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-subscriptions-_id_-retentionmessageoffers"/>
    public async Task<ResourceListResponse<RetentionOffer>> ListRetentionMessageOffersForSubscriptionAsync(
        string subscriptionId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<RetentionOffer>>(
                path: $"/v1/subscriptions/{subscriptionId}/retentionMessageOffers",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the IDs of the retention offers that appear with the retention message of an
    /// auto-renewable subscription.
    /// </summary>
    /// <param name="subscriptionId">The opaque resource ID of the subscription.</param>
    /// <param name="query">Optional query parameters such as a paging limit.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource IDs of the retention offers.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-subscriptions-_id_-relationships-retentionmessageoffers"/>
    public async Task<ResourceListResponse<ResourceIdentifier>> ListRetentionMessageOfferIdsForSubscriptionAsync(
        string subscriptionId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<ResourceIdentifier>>(
                path: $"/v1/subscriptions/{subscriptionId}/relationships/retentionMessageOffers",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Adds retention offers to the retention message of an auto-renewable subscription.
    /// </summary>
    /// <param name="subscriptionId">The opaque resource ID of the subscription.</param>
    /// <param name="retentionOfferIds">The opaque resource IDs of the retention offers to add.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task that completes once the App Store Connect API accepts the change.</returns>
    /// <exception cref="ArgumentNullException">Thrown when the retention offer IDs are <c>null</c>.</exception>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/post-v1-subscriptions-_id_-relationships-retentionmessageoffers"/>
    public async Task AddRetentionMessageOffersToSubscriptionAsync(
        string subscriptionId,
        string[] retentionOfferIds,
        CancellationToken cancellationToken = default)
    {
        if (retentionOfferIds is null)
        {
            throw new ArgumentNullException(nameof(retentionOfferIds));
        }

        await MakeRequestAsync<object>(
                path: $"/v1/subscriptions/{subscriptionId}/relationships/retentionMessageOffers",
                method: HttpMethod.Post,
                queryParameters: null,
                body: RelationshipDeclarationList.To("retentionOffers", retentionOfferIds),
                parseResponse: false,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Removes retention offers from the retention message of an auto-renewable subscription. It
    /// doesn't delete the offers.
    /// </summary>
    /// <param name="subscriptionId">The opaque resource ID of the subscription.</param>
    /// <param name="retentionOfferIds">The opaque resource IDs of the retention offers to remove.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task that completes once the App Store Connect API accepts the change.</returns>
    /// <exception cref="ArgumentNullException">Thrown when the retention offer IDs are <c>null</c>.</exception>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/delete-v1-subscriptions-_id_-relationships-retentionmessageoffers"/>
    public async Task RemoveRetentionMessageOffersFromSubscriptionAsync(
        string subscriptionId,
        string[] retentionOfferIds,
        CancellationToken cancellationToken = default)
    {
        if (retentionOfferIds is null)
        {
            throw new ArgumentNullException(nameof(retentionOfferIds));
        }

        await MakeRequestAsync<object>(
                path: $"/v1/subscriptions/{subscriptionId}/relationships/retentionMessageOffers",
                method: HttpMethod.Delete,
                queryParameters: null,
                body: RelationshipDeclarationList.To("retentionOffers", retentionOfferIds),
                parseResponse: false,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists all the retention offers of an auto-renewable subscription, including the ones that
    /// don't appear with its retention message.
    /// </summary>
    /// <param name="subscriptionId">The opaque resource ID of the subscription.</param>
    /// <param name="query">Optional query parameters such as fields, includes, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a list of Retention Offers resources.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-subscriptions-_id_-retentionoffers"/>
    public async Task<ResourceListResponse<RetentionOffer>> ListRetentionOffersForSubscriptionAsync(
        string subscriptionId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<RetentionOffer>>(
                path: $"/v1/subscriptions/{subscriptionId}/retentionOffers",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the IDs of all the retention offers of an auto-renewable subscription.
    /// </summary>
    /// <param name="subscriptionId">The opaque resource ID of the subscription.</param>
    /// <param name="query">Optional query parameters such as a paging limit.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource IDs of the retention offers.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-subscriptions-_id_-relationships-retentionoffers"/>
    public async Task<ResourceListResponse<ResourceIdentifier>> ListRetentionOfferIdsForSubscriptionAsync(
        string subscriptionId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<ResourceIdentifier>>(
                path: $"/v1/subscriptions/{subscriptionId}/relationships/retentionOffers",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Creates a retention offer for a subscription. Creating it doesn't present it to anyone: add
    /// it to the subscription with <see cref="AddRetentionMessageOffersToSubscriptionAsync"/>.
    /// </summary>
    /// <param name="request">The offer to create, together with the prices it charges in each territory.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the Retention Offers resource you created.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/post-v1-retentionoffers"/>
    public async Task<ResourceResponse<RetentionOffer>> CreateRetentionOfferAsync(
        RetentionOfferCreateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<RetentionOffer>>(
                path: "/v1/retentionOffers",
                method: HttpMethod.Post,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads one retention offer.
    /// </summary>
    /// <param name="retentionOfferId">The opaque resource ID of the retention offer.</param>
    /// <param name="query">Optional query parameters such as fields, includes, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the Retention Offers resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-retentionoffers-_id_"/>
    public async Task<ResourceResponse<RetentionOffer>> GetRetentionOfferAsync(
        string retentionOfferId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<RetentionOffer>>(
                path: $"/v1/retentionOffers/{retentionOfferId}",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Changes the rules that decide who qualifies for a retention offer.
    /// </summary>
    /// <param name="retentionOfferId">The opaque resource ID of the retention offer.</param>
    /// <param name="request">The attributes to change.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the updated Retention Offers resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/patch-v1-retentionoffers-_id_"/>
    public async Task<ResourceResponse<RetentionOffer>> UpdateRetentionOfferAsync(
        string retentionOfferId,
        RetentionOfferUpdateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<RetentionOffer>>(
                path: $"/v1/retentionOffers/{retentionOfferId}",
                method: HttpMethod.Patch,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Deletes a retention offer.
    /// </summary>
    /// <param name="retentionOfferId">The opaque resource ID of the retention offer to delete.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task that completes once the App Store Connect API accepted the deletion.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/delete-v1-retentionoffers-_id_"/>
    public async Task DeleteRetentionOfferAsync(
        string retentionOfferId,
        CancellationToken cancellationToken = default)
    {
        await MakeRequestAsync<object>(
                path: $"/v1/retentionOffers/{retentionOfferId}",
                method: HttpMethod.Delete,
                queryParameters: null,
                body: null,
                parseResponse: false,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists what a retention offer costs in each territory.
    /// </summary>
    /// <param name="retentionOfferId">The opaque resource ID of the retention offer.</param>
    /// <param name="query">Optional query parameters such as filters, fields, includes, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a list of Retention Offer Prices resources.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-retentionoffers-_id_-prices"/>
    public async Task<ResourceListResponse<RetentionOfferPrice>> ListPricesForRetentionOfferAsync(
        string retentionOfferId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<RetentionOfferPrice>>(
                path: $"/v1/retentionOffers/{retentionOfferId}/prices",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the IDs of the prices of a retention offer.
    /// </summary>
    /// <param name="retentionOfferId">The opaque resource ID of the retention offer.</param>
    /// <param name="query">Optional query parameters such as a paging limit.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource IDs of the prices.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-retentionoffers-_id_-relationships-prices"/>
    public async Task<ResourceListResponse<ResourceIdentifier>> ListPriceIdsForRetentionOfferAsync(
        string retentionOfferId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<ResourceIdentifier>>(
                path: $"/v1/retentionOffers/{retentionOfferId}/relationships/prices",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }
}
