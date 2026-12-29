using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Enjna.AppStoreConnectApi.Models;

namespace Enjna.AppStoreConnectApi;

public partial class AppStoreConnectAPIClient
{
    /// <summary>
    /// Lists the accessibility declarations of an app, for every kind of device: the published
    /// ones, the drafts and the ones that were replaced.
    /// </summary>
    /// <param name="appId">The opaque resource ID of the app.</param>
    /// <param name="query">Optional query parameters such as filters, fields, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a list of Accessibility Declarations resources.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-apps-_id_-accessibilitydeclarations"/>
    public async Task<ResourceListResponse<AccessibilityDeclaration>> ListAccessibilityDeclarationsForAppAsync(
        string appId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<AccessibilityDeclaration>>(
                path: $"/v1/apps/{appId}/accessibilityDeclarations",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the IDs of the accessibility declarations of an app.
    /// </summary>
    /// <param name="appId">The opaque resource ID of the app.</param>
    /// <param name="query">Optional query parameters such as a paging limit.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource IDs of the declarations.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-apps-_id_-relationships-accessibilitydeclarations"/>
    public async Task<ResourceListResponse<ResourceIdentifier>> ListAccessibilityDeclarationIdsForAppAsync(
        string appId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<ResourceIdentifier>>(
                path: $"/v1/apps/{appId}/relationships/accessibilityDeclarations",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Creates a draft of an accessibility declaration, for one kind of device. People don't see it
    /// until you publish it with <see cref="UpdateAccessibilityDeclarationAsync"/>.
    /// </summary>
    /// <param name="request">The features the app supports, with the app and the kind of device.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the Accessibility Declarations resource you created.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/post-v1-accessibilitydeclarations"/>
    public async Task<ResourceResponse<AccessibilityDeclaration>> CreateAccessibilityDeclarationAsync(
        AccessibilityDeclarationCreateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<AccessibilityDeclaration>>(
                path: "/v1/accessibilityDeclarations",
                method: HttpMethod.Post,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads a single accessibility declaration.
    /// </summary>
    /// <param name="accessibilityDeclarationId">The opaque resource ID of the declaration.</param>
    /// <param name="query">Optional query parameters such as fields.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a single Accessibility Declarations resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-accessibilitydeclarations-_id_"/>
    public async Task<ResourceResponse<AccessibilityDeclaration>> GetAccessibilityDeclarationAsync(
        string accessibilityDeclarationId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<AccessibilityDeclaration>>(
                path: $"/v1/accessibilityDeclarations/{accessibilityDeclarationId}",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Changes a draft of an accessibility declaration, or publishes it to everyone on the App
    /// Store.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Publishing takes effect immediately, and can take 24 hours to reach everyone. App Store
    /// Connect Help says the app needs a version on the App Store for that kind of device.
    /// </para>
    /// <para>
    /// You can't change or delete a published declaration. To correct one, create another for the
    /// same kind of device and publish that.
    /// </para>
    /// </remarks>
    /// <param name="accessibilityDeclarationId">The opaque resource ID of the declaration.</param>
    /// <param name="request">The changes to apply.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the updated Accessibility Declarations resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/patch-v1-accessibilitydeclarations-_id_"/>
    public async Task<ResourceResponse<AccessibilityDeclaration>> UpdateAccessibilityDeclarationAsync(
        string accessibilityDeclarationId,
        AccessibilityDeclarationUpdateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<AccessibilityDeclaration>>(
                path: $"/v1/accessibilityDeclarations/{accessibilityDeclarationId}",
                method: HttpMethod.Patch,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Deletes a draft of an accessibility declaration. Apple doesn't allow it for one that was
    /// published.
    /// </summary>
    /// <param name="accessibilityDeclarationId">The opaque resource ID of the declaration.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task that completes once the App Store Connect API accepts the deletion.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/delete-v1-accessibilitydeclarations-_id_"/>
    public async Task DeleteAccessibilityDeclarationAsync(
        string accessibilityDeclarationId,
        CancellationToken cancellationToken = default)
    {
        await MakeRequestAsync<object>(
                path: $"/v1/accessibilityDeclarations/{accessibilityDeclarationId}",
                method: HttpMethod.Delete,
                queryParameters: null,
                body: null,
                parseResponse: false,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }
}
