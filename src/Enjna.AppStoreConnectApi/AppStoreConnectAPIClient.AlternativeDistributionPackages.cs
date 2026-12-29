using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Enjna.AppStoreConnectApi.Models;
using Enjna.AppStoreConnectApi.Models.Enums;

namespace Enjna.AppStoreConnectApi;

public partial class AppStoreConnectAPIClient
{
    /// <summary>
    /// Creates the package of an approved App Store version of your app, so it can be offered
    /// outside the App Store. The API can't delete it.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Only the developer of the app can do this, and not the marketplace that offers it. You need
    /// it for a version that was approved before you set up alternative distribution. From then on,
    /// App Store Connect creates the package itself when a version is approved. Apple's help says
    /// that it also does so for some versions that are approved already, and its API guide says
    /// that you have to. A version can have only one package, so look for it with
    /// <see cref="GetAlternativeDistributionPackageForAppStoreVersionAsync"/> first.
    /// </para>
    /// <para>
    /// All of this has to be true:
    /// </para>
    /// <list type="bullet">
    /// <item><description>The Account Holder accepted the latest Apple Developer Program License
    /// Agreement. Apple's API guide still asks for an addendum for the EU, which that agreement has
    /// replaced.</description></item>
    /// <item><description>App Review approved the version, either for the App Store or only for
    /// distribution outside of it, which <see cref="AppStoreVersionReviewType.Notarization"/> asks
    /// for. The version is waiting for its release, being processed, or ready for
    /// distribution.</description></item>
    /// <item><description>The app runs on iOS or iPadOS, and is built with the iOS 16.1 SDK or
    /// later.</description></item>
    /// <item><description>You chose a marketplace for the app in App Store Connect, or you
    /// distribute the app from your own website, or the app is a marketplace.</description></item>
    /// </list>
    /// <para>
    /// If you turned on notifications for a marketplace, App Store Connect tells it about the
    /// package, and it can offer the version to people. Apple doesn't say whether it has to wait
    /// until you release the version. To take the app back from a marketplace, deselect it there in
    /// App Store Connect. Apple doesn't say what happens to the copies that people have already. On
    /// your own website, nobody gets anything until you host the files.
    /// </para>
    /// </remarks>
    /// <param name="request">The App Store version to create the package for.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the Alternative Distribution Packages resource you created.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/post-v1-alternativedistributionpackages"/>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/creating-alternative-distribution-packages"/>
    /// <seealso href="https://developer.apple.com/help/app-store-connect/managing-alternative-distribution/get-an-alternative-distribution-package-id"/>
    /// <seealso href="https://developer.apple.com/help/app-store-connect/managing-alternative-distribution/manage-distribution-on-an-alternative-app-marketplace"/>
    public async Task<ResourceResponse<AlternativeDistributionPackage>> CreateAlternativeDistributionPackageAsync(
        AlternativeDistributionPackageCreateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<AlternativeDistributionPackage>>(
                path: "/v1/alternativeDistributionPackages",
                method: HttpMethod.Post,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads one alternative distribution package.
    /// </summary>
    /// <remarks>
    /// A marketplace reads the packages of other developers with an API key of its own account. It
    /// gets the ID from the developer, or from a webhook of its marketplace app.
    /// </remarks>
    /// <param name="alternativeDistributionPackageId">The opaque resource ID of the package.</param>
    /// <param name="query">Optional query parameters such as fields, includes, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the Alternative Distribution Packages resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-alternativedistributionpackages-_id_"/>
    public async Task<ResourceResponse<AlternativeDistributionPackage>> GetAlternativeDistributionPackageAsync(
        string alternativeDistributionPackageId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<AlternativeDistributionPackage>>(
                path: $"/v1/alternativeDistributionPackages/{alternativeDistributionPackageId}",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the versions of an alternative distribution package. The current one has the files to
    /// download.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Filter <c>state</c> by <c>COMPLETED</c> for the current one. The package is ready once there
    /// is one. Apple has no state for a package that isn't ready, and doesn't say how long it
    /// takes, so ask again after a while.
    /// </para>
    /// <para>
    /// A marketplace doesn't have to ask. A webhook of its marketplace app gets a
    /// <see cref="WebhookEventType.AlternativeDistributionPackageVersionCreated"/> for each
    /// version, if the developer turned on notifications. App Store Connect sends none for your own
    /// marketplace app. Apple's MarketplaceKit guides still describe the older notifications, which
    /// have other names and which Apple deprecated.
    /// </para>
    /// </remarks>
    /// <param name="alternativeDistributionPackageId">The opaque resource ID of the package.</param>
    /// <param name="query">Optional query parameters such as filters, fields, includes, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a list of Alternative Distribution Package Versions resources.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-alternativedistributionpackages-_id_-versions"/>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/creating-alternative-distribution-packages"/>
    public async Task<ResourceListResponse<AlternativeDistributionPackageVersion>> ListVersionsForAlternativeDistributionPackageAsync(
        string alternativeDistributionPackageId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<AlternativeDistributionPackageVersion>>(
                path: $"/v1/alternativeDistributionPackages/{alternativeDistributionPackageId}/versions",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the IDs of the versions of an alternative distribution package.
    /// </summary>
    /// <param name="alternativeDistributionPackageId">The opaque resource ID of the package.</param>
    /// <param name="query">Optional query parameters such as a paging limit.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource IDs of the versions.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-alternativedistributionpackages-_id_-relationships-versions"/>
    public async Task<ResourceListResponse<ResourceIdentifier>> ListVersionIdsForAlternativeDistributionPackageAsync(
        string alternativeDistributionPackageId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<ResourceIdentifier>>(
                path: $"/v1/alternativeDistributionPackages/{alternativeDistributionPackageId}/relationships/versions",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads the alternative distribution package of an App Store version of your app.
    /// </summary>
    /// <remarks>
    /// Apple doesn't say what it answers for a version without one, so expect either <c>Data</c> to
    /// be <c>null</c> or an <see cref="APIException"/> with status 404.
    /// </remarks>
    /// <param name="appStoreVersionId">The opaque resource ID of the App Store version.</param>
    /// <param name="query">Optional query parameters such as fields, includes, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the Alternative Distribution Packages resource, or no data when the version has none.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-appstoreversions-_id_-alternativedistributionpackage"/>
    public async Task<ResourceResponse<AlternativeDistributionPackage>> GetAlternativeDistributionPackageForAppStoreVersionAsync(
        string appStoreVersionId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<AlternativeDistributionPackage>>(
                path: $"/v1/appStoreVersions/{appStoreVersionId}/alternativeDistributionPackage",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads the ID of the alternative distribution package of an App Store version. A marketplace
    /// that gets no notifications needs it from you.
    /// </summary>
    /// <remarks>
    /// There may be none. Expect what
    /// <see cref="GetAlternativeDistributionPackageForAppStoreVersionAsync"/> says about that here
    /// too.
    /// </remarks>
    /// <param name="appStoreVersionId">The opaque resource ID of the App Store version.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource ID of the package, or no data when the version has none.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-appstoreversions-_id_-relationships-alternativedistributionpackage"/>
    public async Task<ResourceResponse<ResourceIdentifier>> GetAlternativeDistributionPackageIdForAppStoreVersionAsync(
        string appStoreVersionId,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<ResourceIdentifier>>(
                path: $"/v1/appStoreVersions/{appStoreVersionId}/relationships/alternativeDistributionPackage",
                method: HttpMethod.Get,
                queryParameters: null,
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads one version of an alternative distribution package, with a URL for its manifest and
    /// signature.
    /// </summary>
    /// <remarks>
    /// The <c>Instance</c> of an
    /// <see cref="WebhookEventType.AlternativeDistributionPackageVersionCreated"/> has the ID. The
    /// URL expires, so read this again when you need a new one.
    /// </remarks>
    /// <param name="alternativeDistributionPackageVersionId">The opaque resource ID of the version of the package.</param>
    /// <param name="query">Optional query parameters such as fields, includes, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the Alternative Distribution Package Versions resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-alternativedistributionpackageversions-_id_"/>
    public async Task<ResourceResponse<AlternativeDistributionPackageVersion>> GetAlternativeDistributionPackageVersionAsync(
        string alternativeDistributionPackageVersionId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<AlternativeDistributionPackageVersion>>(
                path: $"/v1/alternativeDistributionPackageVersions/{alternativeDistributionPackageVersionId}",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the variants in a version of an alternative distribution package: the whole app, once
    /// for each group of devices.
    /// </summary>
    /// <remarks>
    /// The URLs expire. If you download many files, read each one with
    /// <see cref="GetAlternativeDistributionPackageVariantAsync"/> right before.
    /// </remarks>
    /// <param name="alternativeDistributionPackageVersionId">The opaque resource ID of the version of the package.</param>
    /// <param name="query">Optional query parameters such as fields and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a list of Alternative Distribution Package Variants resources.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-alternativedistributionpackageversions-_id_-variants"/>
    public async Task<ResourceListResponse<AlternativeDistributionPackageVariant>> ListVariantsForAlternativeDistributionPackageVersionAsync(
        string alternativeDistributionPackageVersionId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<AlternativeDistributionPackageVariant>>(
                path: $"/v1/alternativeDistributionPackageVersions/{alternativeDistributionPackageVersionId}/variants",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the IDs of the variants in a version of an alternative distribution package.
    /// </summary>
    /// <param name="alternativeDistributionPackageVersionId">The opaque resource ID of the version of the package.</param>
    /// <param name="query">Optional query parameters such as a paging limit.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource IDs of the variants.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-alternativedistributionpackageversions-_id_-relationships-variants"/>
    public async Task<ResourceListResponse<ResourceIdentifier>> ListVariantIdsForAlternativeDistributionPackageVersionAsync(
        string alternativeDistributionPackageVersionId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<ResourceIdentifier>>(
                path: $"/v1/alternativeDistributionPackageVersions/{alternativeDistributionPackageVersionId}/relationships/variants",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the deltas in a version of an alternative distribution package: the updates from
    /// earlier versions of the app, with only what changed.
    /// </summary>
    /// <remarks>
    /// The list can be empty. Apple sends the deltas some time after the variants, in another
    /// version of the package, and doesn't say how long after. You can offer the app without them.
    /// The URLs expire, so for many files read each one with
    /// <see cref="GetAlternativeDistributionPackageDeltaAsync"/> right before.
    /// </remarks>
    /// <param name="alternativeDistributionPackageVersionId">The opaque resource ID of the version of the package.</param>
    /// <param name="query">Optional query parameters such as fields and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a list of Alternative Distribution Package Deltas resources.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-alternativedistributionpackageversions-_id_-deltas"/>
    public async Task<ResourceListResponse<AlternativeDistributionPackageDelta>> ListDeltasForAlternativeDistributionPackageVersionAsync(
        string alternativeDistributionPackageVersionId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<AlternativeDistributionPackageDelta>>(
                path: $"/v1/alternativeDistributionPackageVersions/{alternativeDistributionPackageVersionId}/deltas",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the IDs of the deltas in a version of an alternative distribution package.
    /// </summary>
    /// <param name="alternativeDistributionPackageVersionId">The opaque resource ID of the version of the package.</param>
    /// <param name="query">Optional query parameters such as a paging limit.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource IDs of the deltas.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-alternativedistributionpackageversions-_id_-relationships-deltas"/>
    public async Task<ResourceListResponse<ResourceIdentifier>> ListDeltaIdsForAlternativeDistributionPackageVersionAsync(
        string alternativeDistributionPackageVersionId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<ResourceIdentifier>>(
                path: $"/v1/alternativeDistributionPackageVersions/{alternativeDistributionPackageVersionId}/relationships/deltas",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads one variant of an alternative distribution package, with a new URL to download it
    /// from.
    /// </summary>
    /// <param name="alternativeDistributionPackageVariantId">The opaque resource ID of the variant, which is its <c>publicId</c> in the manifest.</param>
    /// <param name="query">Optional query parameters such as fields.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the Alternative Distribution Package Variants resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-alternativedistributionpackagevariants-_id_"/>
    public async Task<ResourceResponse<AlternativeDistributionPackageVariant>> GetAlternativeDistributionPackageVariantAsync(
        string alternativeDistributionPackageVariantId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<AlternativeDistributionPackageVariant>>(
                path: $"/v1/alternativeDistributionPackageVariants/{alternativeDistributionPackageVariantId}",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads one delta of an alternative distribution package, with a new URL to download it from.
    /// </summary>
    /// <param name="alternativeDistributionPackageDeltaId">The opaque resource ID of the delta, which is its <c>publicId</c> in the manifest.</param>
    /// <param name="query">Optional query parameters such as fields.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the Alternative Distribution Package Deltas resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-alternativedistributionpackagedeltas-_id_"/>
    public async Task<ResourceResponse<AlternativeDistributionPackageDelta>> GetAlternativeDistributionPackageDeltaAsync(
        string alternativeDistributionPackageDeltaId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<AlternativeDistributionPackageDelta>>(
                path: $"/v1/alternativeDistributionPackageDeltas/{alternativeDistributionPackageDeltaId}",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }
}
