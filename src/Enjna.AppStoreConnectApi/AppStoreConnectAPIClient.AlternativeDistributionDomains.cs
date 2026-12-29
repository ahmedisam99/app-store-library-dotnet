using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Enjna.AppStoreConnectApi.Models;

namespace Enjna.AppStoreConnectApi;

public partial class AppStoreConnectAPIClient
{
    /// <summary>
    /// Lists the domains that people can install your apps from.
    /// </summary>
    /// <param name="query">Optional query parameters such as fields and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a list of Alternative Distribution Domains resources.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-alternativedistributiondomains"/>
    public async Task<ResourceListResponse<AlternativeDistributionDomain>> ListAlternativeDistributionDomainsAsync(
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<AlternativeDistributionDomain>>(
                path: "/v1/alternativeDistributionDomains",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Adds the domain of the website that people install your apps from. It counts for every app
    /// of your account.
    /// </summary>
    /// <remarks>
    /// <para>
    /// You need one if you distribute apps from your own website, or if you run an alternative app
    /// marketplace, whose app people install from its website. Apple has to approve either first,
    /// and doesn't offer both in every region. To offer an app on the marketplace of someone else,
    /// you don't need a domain.
    /// </para>
    /// <para>
    /// The page with the install link and the package it installs have to be on this domain. For a
    /// marketplace, so do the pages of its apps and the sitemap for
    /// <see cref="CreateMarketplaceSearchDetailAsync"/>.
    /// </para>
    /// </remarks>
    /// <param name="request">The domain to add, and your own name for it.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the Alternative Distribution Domains resource you created.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/post-v1-alternativedistributiondomains"/>
    /// <seealso href="https://developer.apple.com/support/web-distribution-eu/"/>
    /// <seealso href="https://developer.apple.com/help/app-store-connect/managing-alternative-distribution/create-a-marketplace-app"/>
    public async Task<ResourceResponse<AlternativeDistributionDomain>> CreateAlternativeDistributionDomainAsync(
        AlternativeDistributionDomainCreateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<AlternativeDistributionDomain>>(
                path: "/v1/alternativeDistributionDomains",
                method: HttpMethod.Post,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads one domain that people can install your apps from.
    /// </summary>
    /// <param name="alternativeDistributionDomainId">The opaque resource ID of the domain.</param>
    /// <param name="query">Optional query parameters such as fields.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the Alternative Distribution Domains resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-alternativedistributiondomains-_id_"/>
    public async Task<ResourceResponse<AlternativeDistributionDomain>> GetAlternativeDistributionDomainAsync(
        string alternativeDistributionDomainId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<AlternativeDistributionDomain>>(
                path: $"/v1/alternativeDistributionDomains/{alternativeDistributionDomainId}",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Deletes a domain that people can install your apps from, for every app of your account.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Apple lets people install an app only from a domain that you registered, so expect new
    /// installs from this one to fail. Apple doesn't say how soon, or what happens to the apps that
    /// people have already and to their updates.
    /// </para>
    /// <para>
    /// Apple's page says that this deletes the domain "for an app", but a domain has no app, and
    /// Apple's guide says that it is enabled for all of them. Apple doesn't say whether you can add
    /// the same one again.
    /// </para>
    /// </remarks>
    /// <param name="alternativeDistributionDomainId">The opaque resource ID of the domain.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task that completes once the App Store Connect API accepts the deletion.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/delete-v1-alternativedistributiondomains-_id_"/>
    public async Task DeleteAlternativeDistributionDomainAsync(
        string alternativeDistributionDomainId,
        CancellationToken cancellationToken = default)
    {
        await MakeRequestAsync<object>(
                path: $"/v1/alternativeDistributionDomains/{alternativeDistributionDomainId}",
                method: HttpMethod.Delete,
                queryParameters: null,
                body: null,
                parseResponse: false,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }
}
