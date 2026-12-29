using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Enjna.AppStoreConnectApi.Models;
using Enjna.AppStoreConnectApi.Models.Enums;

namespace Enjna.AppStoreConnectApi;

public partial class AppStoreConnectAPIClient
{
    /// <summary>
    /// Lists the links that testers can open the App Clip of a build with. Include
    /// <c>betaAppClipInvocationLocalizations</c> to read their titles.
    /// </summary>
    /// <remarks>
    /// To find the ID, read the build with <c>buildBundles</c> in its <c>include</c>, and look for
    /// the <see cref="BuildBundle"/> whose type is <see cref="BuildBundleType.AppClip"/>.
    /// </remarks>
    /// <param name="buildBundleId">The opaque resource ID of the App Clip in the build.</param>
    /// <param name="query">Optional query parameters such as fields, includes, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a list of Beta App Clip Invocations resources.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-buildbundles-_id_-betaappclipinvocations"/>
    public async Task<ResourceListResponse<BetaAppClipInvocation>> ListBetaAppClipInvocationsForBuildBundleAsync(
        string buildBundleId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<BetaAppClipInvocation>>(
                path: $"/v1/buildBundles/{buildBundleId}/betaAppClipInvocations",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the IDs of the links that testers can open the App Clip of a build with.
    /// </summary>
    /// <param name="buildBundleId">The opaque resource ID of the App Clip in the build.</param>
    /// <param name="query">Optional query parameters such as a paging limit.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource IDs of the invocations.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-buildbundles-_id_-relationships-betaappclipinvocations"/>
    public async Task<ResourceListResponse<ResourceIdentifier>> ListBetaAppClipInvocationIdsForBuildBundleAsync(
        string buildBundleId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<ResourceIdentifier>>(
                path: $"/v1/buildBundles/{buildBundleId}/relationships/betaAppClipInvocations",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Gives the testers of a build a link that opens its App Clip from the TestFlight app.
    /// </summary>
    /// <remarks>
    /// Only testers see it, under App Clips in the build. It opens the App Clip without its App
    /// Clip card. Apple's help allows up to three for each build, and doesn't say how soon testers
    /// see a new one.
    /// </remarks>
    /// <param name="request">The link to create, with its titles in the included array.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the Beta App Clip Invocations resource you created.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/post-v1-betaappclipinvocations"/>
    /// <seealso href="https://developer.apple.com/help/app-store-connect/test-a-beta-version/test-an-app-clip-experience"/>
    public async Task<ResourceResponse<BetaAppClipInvocation>> CreateBetaAppClipInvocationAsync(
        BetaAppClipInvocationCreateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<BetaAppClipInvocation>>(
                path: "/v1/betaAppClipInvocations",
                method: HttpMethod.Post,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads one link that testers open an App Clip with. Include
    /// <c>betaAppClipInvocationLocalizations</c> to read its titles.
    /// </summary>
    /// <param name="betaAppClipInvocationId">The opaque resource ID of the invocation.</param>
    /// <param name="query">Optional query parameters such as fields, includes, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the Beta App Clip Invocations resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-betaappclipinvocations-_id_"/>
    public async Task<ResourceResponse<BetaAppClipInvocation>> GetBetaAppClipInvocationAsync(
        string betaAppClipInvocationId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<BetaAppClipInvocation>>(
                path: $"/v1/betaAppClipInvocations/{betaAppClipInvocationId}",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Changes the link that testers open an App Clip with. Its titles stay as they are.
    /// </summary>
    /// <param name="betaAppClipInvocationId">The opaque resource ID of the invocation.</param>
    /// <param name="request">The attributes to change.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the updated Beta App Clip Invocations resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/patch-v1-betaappclipinvocations-_id_"/>
    public async Task<ResourceResponse<BetaAppClipInvocation>> UpdateBetaAppClipInvocationAsync(
        string betaAppClipInvocationId,
        BetaAppClipInvocationUpdateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<BetaAppClipInvocation>>(
                path: $"/v1/betaAppClipInvocations/{betaAppClipInvocationId}",
                method: HttpMethod.Patch,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Takes a link that opens an App Clip away from testers. The API can't bring it back, but you
    /// can create it again.
    /// </summary>
    /// <param name="betaAppClipInvocationId">The opaque resource ID of the invocation.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task that completes once the App Store Connect API accepts the deletion.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/delete-v1-betaappclipinvocations-_id_"/>
    public async Task DeleteBetaAppClipInvocationAsync(
        string betaAppClipInvocationId,
        CancellationToken cancellationToken = default)
    {
        await MakeRequestAsync<object>(
                path: $"/v1/betaAppClipInvocations/{betaAppClipInvocationId}",
                method: HttpMethod.Delete,
                queryParameters: null,
                body: null,
                parseResponse: false,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Adds a language to a link that testers open an App Clip with.
    /// </summary>
    /// <param name="request">The language to add, with its title.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the Beta App Clip Invocation Localizations resource you created.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/post-v1-betaappclipinvocationlocalizations"/>
    public async Task<ResourceResponse<BetaAppClipInvocationLocalization>> CreateBetaAppClipInvocationLocalizationAsync(
        BetaAppClipInvocationLocalizationCreateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<BetaAppClipInvocationLocalization>>(
                path: "/v1/betaAppClipInvocationLocalizations",
                method: HttpMethod.Post,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Changes the title of a link that testers open an App Clip with, in one language.
    /// </summary>
    /// <param name="betaAppClipInvocationLocalizationId">The opaque resource ID of the localization.</param>
    /// <param name="request">The attributes to change.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the updated Beta App Clip Invocation Localizations resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/patch-v1-betaappclipinvocationlocalizations-_id_"/>
    public async Task<ResourceResponse<BetaAppClipInvocationLocalization>> UpdateBetaAppClipInvocationLocalizationAsync(
        string betaAppClipInvocationLocalizationId,
        BetaAppClipInvocationLocalizationUpdateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<BetaAppClipInvocationLocalization>>(
                path: $"/v1/betaAppClipInvocationLocalizations/{betaAppClipInvocationLocalizationId}",
                method: HttpMethod.Patch,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Removes a language from a link that testers open an App Clip with.
    /// </summary>
    /// <param name="betaAppClipInvocationLocalizationId">The opaque resource ID of the localization.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task that completes once the App Store Connect API accepts the deletion.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/delete-v1-betaappclipinvocationlocalizations-_id_"/>
    public async Task DeleteBetaAppClipInvocationLocalizationAsync(
        string betaAppClipInvocationLocalizationId,
        CancellationToken cancellationToken = default)
    {
        await MakeRequestAsync<object>(
                path: $"/v1/betaAppClipInvocationLocalizations/{betaAppClipInvocationLocalizationId}",
                method: HttpMethod.Delete,
                queryParameters: null,
                body: null,
                parseResponse: false,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }
}
