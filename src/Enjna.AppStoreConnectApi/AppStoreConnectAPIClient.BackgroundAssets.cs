using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Enjna.AppStoreConnectApi.Models;

namespace Enjna.AppStoreConnectApi;

public partial class AppStoreConnectAPIClient
{
    /// <summary>
    /// Lists the asset packs that Apple hosts for an app.
    /// </summary>
    /// <param name="appId">The opaque resource ID of the app.</param>
    /// <param name="query">Optional query parameters such as filters, fields, includes, sorting, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a list of Background Assets resources.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-apps-_id_-backgroundassets"/>
    public async Task<ResourceListResponse<BackgroundAsset>> ListBackgroundAssetsForAppAsync(
        string appId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<BackgroundAsset>>(
                path: $"/v1/apps/{appId}/backgroundAssets",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the IDs of the asset packs that Apple hosts for an app.
    /// </summary>
    /// <param name="appId">The opaque resource ID of the app.</param>
    /// <param name="query">Optional query parameters such as a paging limit.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource IDs of the asset packs.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-apps-_id_-relationships-backgroundassets"/>
    public async Task<ResourceListResponse<ResourceIdentifier>> ListBackgroundAssetIdsForAppAsync(
        string appId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<ResourceIdentifier>>(
                path: $"/v1/apps/{appId}/relationships/backgroundAssets",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Creates an asset pack that has no content yet. Give it some with
    /// <see cref="CreateBackgroundAssetVersionAsync"/> next.
    /// </summary>
    /// <remarks>
    /// An app can have 200 asset packs, and 200 GB of them in total.
    /// </remarks>
    /// <param name="request">The asset pack to create, with its app.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the Background Assets resource you created.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/post-v1-backgroundassets"/>
    public async Task<ResourceResponse<BackgroundAsset>> CreateBackgroundAssetAsync(
        BackgroundAssetCreateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<BackgroundAsset>>(
                path: "/v1/backgroundAssets",
                method: HttpMethod.Post,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads a single asset pack. Add <c>internalBetaVersion</c>, <c>externalBetaVersion</c> or
    /// <c>appStoreVersion</c> to the <c>include</c> to get its version in internal testing, in
    /// external testing or on the App Store.
    /// </summary>
    /// <param name="backgroundAssetId">The opaque resource ID of the asset pack.</param>
    /// <param name="query">Optional query parameters such as fields and includes.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a single Background Assets resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-backgroundassets-_id_"/>
    public async Task<ResourceResponse<BackgroundAsset>> GetBackgroundAssetAsync(
        string backgroundAssetId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<BackgroundAsset>>(
                path: $"/v1/backgroundAssets/{backgroundAssetId}",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Archives an asset pack, which removes all its versions from App Store Connect, including the
    /// ones in TestFlight and live on the App Store. You can't undo this.
    /// </summary>
    /// <remarks>
    /// <para>
    /// An archived asset pack can't be restored, and its ID can't be used again. Apple doesn't say
    /// what happens on devices that have downloaded it.
    /// </para>
    /// <para>
    /// App Store Connect Help says you can't archive an asset pack while a version of it is
    /// processing, in TestFlight App Review, or in a review submission, even one that App Review
    /// rejected. The same goes while the app is being transferred to another account.
    /// </para>
    /// </remarks>
    /// <param name="backgroundAssetId">The opaque resource ID of the asset pack.</param>
    /// <param name="request">The request body that archives the asset pack.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the updated Background Assets resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/patch-v1-backgroundassets-_id_"/>
    public async Task<ResourceResponse<BackgroundAsset>> UpdateBackgroundAssetAsync(
        string backgroundAssetId,
        BackgroundAssetUpdateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<BackgroundAsset>>(
                path: $"/v1/backgroundAssets/{backgroundAssetId}",
                method: HttpMethod.Patch,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the versions of an asset pack.
    /// </summary>
    /// <param name="backgroundAssetId">The opaque resource ID of the asset pack.</param>
    /// <param name="query">Optional query parameters such as filters, fields, includes, sorting, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a list of Background Asset Versions resources.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-backgroundassets-_id_-versions"/>
    public async Task<ResourceListResponse<BackgroundAssetVersion>> ListVersionsForBackgroundAssetAsync(
        string backgroundAssetId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<BackgroundAssetVersion>>(
                path: $"/v1/backgroundAssets/{backgroundAssetId}/versions",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the IDs of the versions of an asset pack.
    /// </summary>
    /// <param name="backgroundAssetId">The opaque resource ID of the asset pack.</param>
    /// <param name="query">Optional query parameters such as a paging limit.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource IDs of the versions.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-backgroundassets-_id_-relationships-versions"/>
    public async Task<ResourceListResponse<ResourceIdentifier>> ListVersionIdsForBackgroundAssetAsync(
        string backgroundAssetId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<ResourceIdentifier>>(
                path: $"/v1/backgroundAssets/{backgroundAssetId}/relationships/versions",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Creates the next version of an asset pack, which App Store Connect numbers. Reserve its file
    /// with <see cref="CreateBackgroundAssetUploadFileAsync"/> next.
    /// </summary>
    /// <remarks>
    /// The API can't delete a version.
    /// </remarks>
    /// <param name="request">The asset pack to create a version of.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the Background Asset Versions resource you created.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/post-v1-backgroundassetversions"/>
    public async Task<ResourceResponse<BackgroundAssetVersion>> CreateBackgroundAssetVersionAsync(
        BackgroundAssetVersionCreateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<BackgroundAssetVersion>>(
                path: "/v1/backgroundAssetVersions",
                method: HttpMethod.Post,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads how the upload of an asset pack version is going, and the errors if it failed. Add
    /// <c>internalBetaRelease</c>, <c>externalBetaRelease</c> or <c>appStoreRelease</c> to the
    /// <c>include</c> to see who can get the version.
    /// </summary>
    /// <param name="backgroundAssetVersionId">The opaque resource ID of the asset pack version.</param>
    /// <param name="query">Optional query parameters such as fields and includes.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a single Background Asset Versions resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-backgroundassetversions-_id_"/>
    public async Task<ResourceResponse<BackgroundAssetVersion>> GetBackgroundAssetVersionAsync(
        string backgroundAssetVersionId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<BackgroundAssetVersion>>(
                path: $"/v1/backgroundAssetVersions/{backgroundAssetVersionId}",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the files of an asset pack version.
    /// </summary>
    /// <param name="backgroundAssetVersionId">The opaque resource ID of the asset pack version.</param>
    /// <param name="query">Optional query parameters such as fields and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a list of Background Asset Upload Files resources.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-backgroundassetversions-_id_-backgroundassetuploadfiles"/>
    public async Task<ResourceListResponse<BackgroundAssetUploadFile>> ListUploadFilesForBackgroundAssetVersionAsync(
        string backgroundAssetVersionId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<BackgroundAssetUploadFile>>(
                path: $"/v1/backgroundAssetVersions/{backgroundAssetVersionId}/backgroundAssetUploadFiles",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the IDs of the files of an asset pack version.
    /// </summary>
    /// <param name="backgroundAssetVersionId">The opaque resource ID of the asset pack version.</param>
    /// <param name="query">Optional query parameters such as a paging limit.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource IDs of the files.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-backgroundassetversions-_id_-relationships-backgroundassetuploadfiles"/>
    public async Task<ResourceListResponse<ResourceIdentifier>> ListUploadFileIdsForBackgroundAssetVersionAsync(
        string backgroundAssetVersionId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<ResourceIdentifier>>(
                path: $"/v1/backgroundAssetVersions/{backgroundAssetVersionId}/relationships/backgroundAssetUploadFiles",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reserves a file of an asset pack version. The response says how to split the file and where
    /// to send each part.
    /// </summary>
    /// <remarks>
    /// Send the parts with <see cref="UploadFileAsync"/>, and commit the file with
    /// <see cref="UpdateBackgroundAssetUploadFileAsync"/>.
    /// </remarks>
    /// <param name="request">The file to reserve, with its version.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the Background Asset Upload Files resource you created.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/post-v1-backgroundassetuploadfiles"/>
    public async Task<ResourceResponse<BackgroundAssetUploadFile>> CreateBackgroundAssetUploadFileAsync(
        BackgroundAssetUploadFileCreateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<BackgroundAssetUploadFile>>(
                path: "/v1/backgroundAssetUploadFiles",
                method: HttpMethod.Post,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads a single file of an asset pack version.
    /// </summary>
    /// <param name="backgroundAssetUploadFileId">The opaque resource ID of the file.</param>
    /// <param name="query">Optional query parameters such as fields.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a single Background Asset Upload Files resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-backgroundassetuploadfiles-_id_"/>
    public async Task<ResourceResponse<BackgroundAssetUploadFile>> GetBackgroundAssetUploadFileAsync(
        string backgroundAssetUploadFileId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<BackgroundAssetUploadFile>>(
                path: $"/v1/backgroundAssetUploadFiles/{backgroundAssetUploadFileId}",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Commits a file of an asset pack version once every part is sent, which makes App Store
    /// Connect process the version.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Follow the processing with <see cref="GetBackgroundAssetVersionAsync"/>. The state of the
    /// file only says that the file arrived.
    /// </para>
    /// <para>
    /// As soon as the version is processed, it replaces the previous one for internal testing in
    /// TestFlight. Testers outside your team and people on the App Store keep the version they have
    /// until Apple approves this one for them.
    /// </para>
    /// </remarks>
    /// <param name="backgroundAssetUploadFileId">The opaque resource ID of the file.</param>
    /// <param name="request">The request body that says the file is complete.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the updated Background Asset Upload Files resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/patch-v1-backgroundassetuploadfiles-_id_"/>
    public async Task<ResourceResponse<BackgroundAssetUploadFile>> UpdateBackgroundAssetUploadFileAsync(
        string backgroundAssetUploadFileId,
        BackgroundAssetUploadFileUpdateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<BackgroundAssetUploadFile>>(
                path: $"/v1/backgroundAssetUploadFiles/{backgroundAssetUploadFileId}",
                method: HttpMethod.Patch,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads whether testers in your team get an asset pack version.
    /// </summary>
    /// <param name="backgroundAssetVersionInternalBetaReleaseId">The opaque resource ID of the release, from the <c>internalBetaRelease</c> of the version.</param>
    /// <param name="query">Optional query parameters such as fields and includes.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a single Background Asset Version Internal Beta Releases resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-backgroundassetversioninternalbetareleases-_id_"/>
    public async Task<ResourceResponse<BackgroundAssetVersionInternalBetaRelease>> GetBackgroundAssetVersionInternalBetaReleaseAsync(
        string backgroundAssetVersionInternalBetaReleaseId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<BackgroundAssetVersionInternalBetaRelease>>(
                path: $"/v1/backgroundAssetVersionInternalBetaReleases/{backgroundAssetVersionInternalBetaReleaseId}",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads whether testers outside your team get an asset pack version, and how its review for
    /// TestFlight is going.
    /// </summary>
    /// <remarks>
    /// Submit the version on the App Store Connect website. Apple's guide does it with a beta app
    /// review submission, but documents only a build for that request.
    /// </remarks>
    /// <param name="backgroundAssetVersionExternalBetaReleaseId">The opaque resource ID of the release, from the <c>externalBetaRelease</c> of the version.</param>
    /// <param name="query">Optional query parameters such as fields and includes.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a single Background Asset Version External Beta Releases resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-backgroundassetversionexternalbetareleases-_id_"/>
    public async Task<ResourceResponse<BackgroundAssetVersionExternalBetaRelease>> GetBackgroundAssetVersionExternalBetaReleaseAsync(
        string backgroundAssetVersionExternalBetaReleaseId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<BackgroundAssetVersionExternalBetaRelease>>(
                path: $"/v1/backgroundAssetVersionExternalBetaReleases/{backgroundAssetVersionExternalBetaReleaseId}",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads whether people on the App Store get an asset pack version, and how its review is
    /// going.
    /// </summary>
    /// <remarks>
    /// Submit the version through the <c>BackgroundAssetVersion</c> of a review submission item.
    /// Once App Review approves it, it replaces the previous version for everyone on the App Store
    /// by itself, and nothing in the API holds it back or brings the previous one back.
    /// </remarks>
    /// <param name="backgroundAssetVersionAppStoreReleaseId">The opaque resource ID of the release, from the <c>appStoreRelease</c> of the version.</param>
    /// <param name="query">Optional query parameters such as fields and includes.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a single Background Asset Version App Store Releases resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-backgroundassetversionappstorereleases-_id_"/>
    public async Task<ResourceResponse<BackgroundAssetVersionAppStoreRelease>> GetBackgroundAssetVersionAppStoreReleaseAsync(
        string backgroundAssetVersionAppStoreReleaseId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<BackgroundAssetVersionAppStoreRelease>>(
                path: $"/v1/backgroundAssetVersionAppStoreReleases/{backgroundAssetVersionAppStoreReleaseId}",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }
}
