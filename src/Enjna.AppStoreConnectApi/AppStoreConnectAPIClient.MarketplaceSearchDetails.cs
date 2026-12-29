using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Enjna.AppStoreConnectApi.Models;

namespace Enjna.AppStoreConnectApi;

public partial class AppStoreConnectAPIClient
{
    /// <summary>
    /// Reads where Apple finds the apps of your alternative app marketplace, to show them in
    /// Spotlight.
    /// </summary>
    /// <remarks>
    /// Apple doesn't say what it answers for an app without them, so expect either <c>Data</c> to
    /// be <c>null</c> or an <see cref="APIException"/> with status 404.
    /// </remarks>
    /// <param name="appId">The opaque resource ID of your marketplace app.</param>
    /// <param name="query">Optional query parameters such as fields.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the Marketplace Search Details resource, or no data when the app has none.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-apps-_id_-marketplacesearchdetail"/>
    public async Task<ResourceResponse<MarketplaceSearchDetail>> GetMarketplaceSearchDetailForAppAsync(
        string appId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<MarketplaceSearchDetail>>(
                path: $"/v1/apps/{appId}/marketplaceSearchDetail",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads the ID of the search details of an alternative app marketplace.
    /// </summary>
    /// <remarks>
    /// There may be none. Expect what <see cref="GetMarketplaceSearchDetailForAppAsync"/> says
    /// about that here too.
    /// </remarks>
    /// <param name="appId">The opaque resource ID of your marketplace app.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource ID of the search details, or no data when the app has none.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-apps-_id_-relationships-marketplacesearchdetail"/>
    public async Task<ResourceResponse<ResourceIdentifier>> GetMarketplaceSearchDetailIdForAppAsync(
        string appId,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<ResourceIdentifier>>(
                path: $"/v1/apps/{appId}/relationships/marketplaceSearchDetail",
                method: HttpMethod.Get,
                queryParameters: null,
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Tells Apple where the sitemap of your alternative app marketplace is, so people find its
    /// apps in Spotlight.
    /// </summary>
    /// <remarks>
    /// This is only for a developer who runs a marketplace, which Apple has to approve first. An
    /// app that you distribute from your website can't use it. Apple reads the sitemap and the
    /// pages in it, and says that the apps show up within 24 hours. The pages need structured data
    /// that Apple's guide describes.
    /// </remarks>
    /// <param name="request">The URL of the sitemap, and your marketplace app.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the Marketplace Search Details resource you created.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/post-v1-marketplacesearchdetails"/>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/building-a-searchable-catalog-for-your-marketplace-app-for-inclusion-in-spotlight"/>
    /// <seealso href="https://developer.apple.com/help/app-store-connect/managing-alternative-distribution/create-a-marketplace-app"/>
    public async Task<ResourceResponse<MarketplaceSearchDetail>> CreateMarketplaceSearchDetailAsync(
        MarketplaceSearchDetailCreateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<MarketplaceSearchDetail>>(
                path: "/v1/marketplaceSearchDetails",
                method: HttpMethod.Post,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Moves the sitemap of your alternative app marketplace to another URL.
    /// </summary>
    /// <remarks>
    /// This decides which apps of your marketplace people find in Spotlight, so publish the new
    /// sitemap first. To undo it, set the old URL again. Apple doesn't say how soon a change shows,
    /// or what happens to the apps that are only in the old sitemap. It says nothing about the apps
    /// that people have installed, and these details are only about search.
    /// </remarks>
    /// <param name="marketplaceSearchDetailId">The opaque resource ID of the search details.</param>
    /// <param name="request">The changes to apply.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the updated Marketplace Search Details resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/patch-v1-marketplacesearchdetails-_id_"/>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/building-a-searchable-catalog-for-your-marketplace-app-for-inclusion-in-spotlight"/>
    public async Task<ResourceResponse<MarketplaceSearchDetail>> UpdateMarketplaceSearchDetailAsync(
        string marketplaceSearchDetailId,
        MarketplaceSearchDetailUpdateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<MarketplaceSearchDetail>>(
                path: $"/v1/marketplaceSearchDetails/{marketplaceSearchDetailId}",
                method: HttpMethod.Patch,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Deletes the search details of your alternative app marketplace, so Apple no longer has a
    /// sitemap to find its apps with.
    /// </summary>
    /// <remarks>
    /// Expect people to stop finding its apps in Spotlight. Apple doesn't say how soon, and says
    /// nothing about the apps that people have installed, though these details are only about
    /// search. To undo it, add the sitemap again with
    /// <see cref="CreateMarketplaceSearchDetailAsync"/>.
    /// </remarks>
    /// <param name="marketplaceSearchDetailId">The opaque resource ID of the search details.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task that completes once the App Store Connect API accepts the deletion.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/delete-v1-marketplacesearchdetails-_id_"/>
    public async Task DeleteMarketplaceSearchDetailAsync(
        string marketplaceSearchDetailId,
        CancellationToken cancellationToken = default)
    {
        await MakeRequestAsync<object>(
                path: $"/v1/marketplaceSearchDetails/{marketplaceSearchDetailId}",
                method: HttpMethod.Delete,
                queryParameters: null,
                body: null,
                parseResponse: false,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }
}
