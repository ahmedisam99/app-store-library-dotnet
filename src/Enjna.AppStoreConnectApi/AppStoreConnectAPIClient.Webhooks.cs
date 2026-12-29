using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Enjna.AppStoreConnectApi.Models;

namespace Enjna.AppStoreConnectApi;

public partial class AppStoreConnectAPIClient
{
    /// <summary>
    /// Lists the webhooks of an app.
    /// </summary>
    /// <param name="appId">The opaque resource ID of the app.</param>
    /// <param name="query">Optional query parameters such as fields, includes, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a list of Webhooks resources.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-apps-_id_-webhooks"/>
    public async Task<ResourceListResponse<Webhook>> ListWebhooksForAppAsync(
        string appId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<Webhook>>(
                path: $"/v1/apps/{appId}/webhooks",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the IDs of the webhooks of an app.
    /// </summary>
    /// <param name="appId">The opaque resource ID of the app.</param>
    /// <param name="query">Optional query parameters such as a paging limit.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource IDs of the webhooks.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-apps-_id_-relationships-webhooks"/>
    public async Task<ResourceListResponse<ResourceIdentifier>> ListWebhookIdsForAppAsync(
        string appId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<ResourceIdentifier>>(
                path: $"/v1/apps/{appId}/relationships/webhooks",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Creates a webhook, so App Store Connect calls your server when something happens to an app.
    /// </summary>
    /// <remarks>
    /// Test it with <see cref="CreateWebhookPingAsync"/>. An app can have ten webhooks.
    /// </remarks>
    /// <param name="request">The webhook to create, with its app.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the Webhooks resource you created.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/post-v1-webhooks"/>
    public async Task<ResourceResponse<Webhook>> CreateWebhookAsync(
        WebhookCreateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<Webhook>>(
                path: "/v1/webhooks",
                method: HttpMethod.Post,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads a single webhook. The response doesn't have its secret.
    /// </summary>
    /// <param name="webhookId">The opaque resource ID of the webhook.</param>
    /// <param name="query">Optional query parameters such as fields and includes.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a single Webhooks resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-webhooks-_id_"/>
    public async Task<ResourceResponse<Webhook>> GetWebhookAsync(
        string webhookId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<Webhook>>(
                path: $"/v1/webhooks/{webhookId}",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Changes a webhook, or turns it off and on. The changes take effect immediately.
    /// </summary>
    /// <remarks>
    /// Apple doesn't say whether you get the events that happen while a webhook is off.
    /// </remarks>
    /// <param name="webhookId">The opaque resource ID of the webhook.</param>
    /// <param name="request">The changes to apply.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the updated Webhooks resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/patch-v1-webhooks-_id_"/>
    public async Task<ResourceResponse<Webhook>> UpdateWebhookAsync(
        string webhookId,
        WebhookUpdateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<Webhook>>(
                path: $"/v1/webhooks/{webhookId}",
                method: HttpMethod.Patch,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Deletes a webhook, so App Store Connect stops calling your server. You can't undo this.
    /// </summary>
    /// <remarks>
    /// To stop the calls for a while, set <see cref="WebhookUpdateRequestDataAttributes.Enabled"/>
    /// to <c>false</c> instead.
    /// </remarks>
    /// <param name="webhookId">The opaque resource ID of the webhook.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task that completes once the App Store Connect API accepts the deletion.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/delete-v1-webhooks-_id_"/>
    public async Task DeleteWebhookAsync(
        string webhookId,
        CancellationToken cancellationToken = default)
    {
        await MakeRequestAsync<object>(
                path: $"/v1/webhooks/{webhookId}",
                method: HttpMethod.Delete,
                queryParameters: null,
                body: null,
                parseResponse: false,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the calls of a webhook, and how your server answered. Add <c>event</c> to the
    /// <c>include</c> to read what each one sent.
    /// </summary>
    /// <param name="webhookId">The opaque resource ID of the webhook.</param>
    /// <param name="query">Optional query parameters such as filters, fields, includes, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a list of Webhook Deliveries resources.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-webhooks-_id_-deliveries"/>
    public async Task<ResourceListResponse<WebhookDelivery>> ListDeliveriesForWebhookAsync(
        string webhookId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<WebhookDelivery>>(
                path: $"/v1/webhooks/{webhookId}/deliveries",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the IDs of the calls of a webhook.
    /// </summary>
    /// <param name="webhookId">The opaque resource ID of the webhook.</param>
    /// <param name="query">Optional query parameters such as a paging limit.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource IDs of the deliveries.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-webhooks-_id_-relationships-deliveries"/>
    public async Task<ResourceListResponse<ResourceIdentifier>> ListDeliveryIdsForWebhookAsync(
        string webhookId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<ResourceIdentifier>>(
                path: $"/v1/webhooks/{webhookId}/relationships/deliveries",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Sends a delivery of a webhook to your server again. It has the same event ID as the first
    /// one.
    /// </summary>
    /// <remarks>
    /// App Store Connect Help says you can send a delivery again once, whether it failed or not.
    /// After that, send the one this creates. It says you can't send a test again.
    /// </remarks>
    /// <param name="request">The delivery to send again.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the Webhook Deliveries resource you created.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/post-v1-webhookdeliveries"/>
    public async Task<ResourceResponse<WebhookDelivery>> CreateWebhookDeliveryAsync(
        WebhookDeliveryCreateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<WebhookDelivery>>(
                path: "/v1/webhookDeliveries",
                method: HttpMethod.Post,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Sends a test to a webhook, so you can check that your server receives it. The test shows up
    /// in the deliveries of the webhook.
    /// </summary>
    /// <param name="request">The webhook to test.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the Webhook Pings resource you created.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/post-v1-webhookpings"/>
    public async Task<ResourceResponse<WebhookPing>> CreateWebhookPingAsync(
        WebhookPingCreateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<WebhookPing>>(
                path: "/v1/webhookPings",
                method: HttpMethod.Post,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }
}
