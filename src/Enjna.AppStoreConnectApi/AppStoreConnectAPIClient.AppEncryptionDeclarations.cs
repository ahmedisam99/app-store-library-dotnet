using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Enjna.AppStoreConnectApi.Models;
using Enjna.AppStoreConnectApi.Models.Enums;

namespace Enjna.AppStoreConnectApi;

public partial class AppStoreConnectAPIClient
{
    /// <summary>
    /// Finds and lists app encryption declarations across your apps. Filter by <c>app</c> or
    /// <c>builds</c> to narrow them down.
    /// </summary>
    /// <remarks>
    /// Apple deprecated the <c>platform</c> filter.
    /// </remarks>
    /// <param name="query">Optional query parameters such as filters, fields, includes, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a list of App Encryption Declarations resources.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-appencryptiondeclarations"/>
    public async Task<ResourceListResponse<AppEncryptionDeclaration>> ListAppEncryptionDeclarationsAsync(
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<AppEncryptionDeclaration>>(
                path: "/v1/appEncryptionDeclarations",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the encryption declarations of an app. Older ones stay in the list, so an approved one
    /// may not describe the app as it is now.
    /// </summary>
    /// <remarks>
    /// Apple deprecated the <c>platform</c> filter.
    /// </remarks>
    /// <param name="appId">The opaque resource ID of the app.</param>
    /// <param name="query">Optional query parameters such as filters, fields, includes, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a list of App Encryption Declarations resources.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-apps-_id_-appencryptiondeclarations"/>
    public async Task<ResourceListResponse<AppEncryptionDeclaration>> ListAppEncryptionDeclarationsForAppAsync(
        string appId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<AppEncryptionDeclaration>>(
                path: $"/v1/apps/{appId}/appEncryptionDeclarations",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the IDs of the encryption declarations of an app.
    /// </summary>
    /// <param name="appId">The opaque resource ID of the app.</param>
    /// <param name="query">Optional query parameters such as a paging limit.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource IDs of the app encryption declarations.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-apps-_id_-relationships-appencryptiondeclarations"/>
    public async Task<ResourceListResponse<ResourceIdentifier>> ListAppEncryptionDeclarationIdsForAppAsync(
        string appId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<ResourceIdentifier>>(
                path: $"/v1/apps/{appId}/relationships/appEncryptionDeclarations",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads the encryption declaration attached to a build.
    /// </summary>
    /// <param name="buildId">The opaque resource ID of the build.</param>
    /// <param name="query">Optional query parameters such as fields.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the App Encryption Declarations resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-builds-_id_-appencryptiondeclaration"/>
    public async Task<ResourceResponse<AppEncryptionDeclaration>> GetAppEncryptionDeclarationForBuildAsync(
        string buildId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<AppEncryptionDeclaration>>(
                path: $"/v1/builds/{buildId}/appEncryptionDeclaration",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads the ID of the encryption declaration attached to a build.
    /// </summary>
    /// <param name="buildId">The opaque resource ID of the build.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource ID of the app encryption declaration.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-builds-_id_-relationships-appencryptiondeclaration"/>
    public async Task<ResourceResponse<ResourceIdentifier>> GetAppEncryptionDeclarationIdForBuildAsync(
        string buildId,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<ResourceIdentifier>>(
                path: $"/v1/builds/{buildId}/relationships/appEncryptionDeclaration",
                method: HttpMethod.Get,
                queryParameters: null,
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Declares the encryption in an app, when Apple needs documents for it.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Not every app needs one. An app needs no documents if it uses only the encryption in Apple's
    /// operating systems, or a standard algorithm of its own while it isn't on the App Store in
    /// France. For those, set
    /// <see cref="BuildUpdateRequestDataAttributes.UsesNonExemptEncryption"/> to <c>false</c>, and
    /// create no declaration.
    /// </para>
    /// <para>
    /// A standard algorithm of its own needs the French encryption declaration if the app is on the
    /// App Store in France. A proprietary algorithm needs a US CCATS, also the French one if the
    /// app is on the App Store in France. Upload the document with
    /// <see cref="CreateAppEncryptionDeclarationDocumentAsync"/>. Once Apple approves the
    /// declaration, attach it to a build with <see cref="UpdateBuildAsync"/>, and set
    /// <see cref="BuildUpdateRequestDataAttributes.UsesNonExemptEncryption"/> to <c>true</c> if the
    /// build has no answer yet.
    /// </para>
    /// <para>
    /// The API can't change or delete a declaration.
    /// </para>
    /// </remarks>
    /// <param name="request">The declaration to create, and the app it is for.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the App Encryption Declarations resource you created.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/post-v1-appencryptiondeclarations"/>
    public async Task<ResourceResponse<AppEncryptionDeclaration>> CreateAppEncryptionDeclarationAsync(
        AppEncryptionDeclarationCreateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<AppEncryptionDeclaration>>(
                path: "/v1/appEncryptionDeclarations",
                method: HttpMethod.Post,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads one app encryption declaration, including whether Apple approved it.
    /// </summary>
    /// <param name="appEncryptionDeclarationId">The opaque resource ID of the app encryption declaration.</param>
    /// <param name="query">Optional query parameters such as fields, includes, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the App Encryption Declarations resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-appencryptiondeclarations-_id_"/>
    public async Task<ResourceResponse<AppEncryptionDeclaration>> GetAppEncryptionDeclarationAsync(
        string appEncryptionDeclarationId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<AppEncryptionDeclaration>>(
                path: $"/v1/appEncryptionDeclarations/{appEncryptionDeclarationId}",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads the document of an app encryption declaration.
    /// </summary>
    /// <param name="appEncryptionDeclarationId">The opaque resource ID of the app encryption declaration.</param>
    /// <param name="query">Optional query parameters such as fields.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the App Encryption Declaration Documents resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-appencryptiondeclarations-_id_-appencryptiondeclarationdocument"/>
    public async Task<ResourceResponse<AppEncryptionDeclarationDocument>> GetDocumentForAppEncryptionDeclarationAsync(
        string appEncryptionDeclarationId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<AppEncryptionDeclarationDocument>>(
                path: $"/v1/appEncryptionDeclarations/{appEncryptionDeclarationId}/appEncryptionDeclarationDocument",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads the ID of the document of an app encryption declaration.
    /// </summary>
    /// <param name="appEncryptionDeclarationId">The opaque resource ID of the app encryption declaration.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource ID of the document.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-appencryptiondeclarations-_id_-relationships-appencryptiondeclarationdocument"/>
    public async Task<ResourceResponse<ResourceIdentifier>> GetDocumentIdForAppEncryptionDeclarationAsync(
        string appEncryptionDeclarationId,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<ResourceIdentifier>>(
                path: $"/v1/appEncryptionDeclarations/{appEncryptionDeclarationId}/relationships/appEncryptionDeclarationDocument",
                method: HttpMethod.Get,
                queryParameters: null,
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reserves the document of an app encryption declaration. Send the file with
    /// <see cref="UploadAssetAsync"/>, then commit it with
    /// <see cref="UpdateAppEncryptionDeclarationDocumentAsync"/>.
    /// </summary>
    /// <remarks>
    /// Before you send it, write the app's description and set its availability. Apple needs both
    /// to judge the document.
    /// </remarks>
    /// <param name="request">The document to reserve, with its file name and size.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the App Encryption Declaration Documents resource you created.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/post-v1-appencryptiondeclarationdocuments"/>
    public async Task<ResourceResponse<AppEncryptionDeclarationDocument>> CreateAppEncryptionDeclarationDocumentAsync(
        AppEncryptionDeclarationDocumentCreateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<AppEncryptionDeclarationDocument>>(
                path: "/v1/appEncryptionDeclarationDocuments",
                method: HttpMethod.Post,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads one encryption document, including how far its upload got.
    /// </summary>
    /// <param name="appEncryptionDeclarationDocumentId">The opaque resource ID of the document.</param>
    /// <param name="query">Optional query parameters such as fields.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the App Encryption Declaration Documents resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-appencryptiondeclarationdocuments-_id_"/>
    public async Task<ResourceResponse<AppEncryptionDeclarationDocument>> GetAppEncryptionDeclarationDocumentAsync(
        string appEncryptionDeclarationDocumentId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<AppEncryptionDeclarationDocument>>(
                path: $"/v1/appEncryptionDeclarationDocuments/{appEncryptionDeclarationDocumentId}",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Commits an encryption document once every part of the file is uploaded, and hands App Store
    /// Connect the checksum to verify what it received.
    /// </summary>
    /// <remarks>
    /// App Store Connect then processes the file, which can take a few minutes. Read it again to
    /// see whether its state became <see cref="AppMediaAssetStateState.Complete"/> or
    /// <see cref="AppMediaAssetStateState.Failed"/>. Apple reviews the declaration after that,
    /// which it expects to take about two business days. Follow it in
    /// <see cref="AppEncryptionDeclarationAttributes.AppEncryptionDeclarationState"/>.
    /// </remarks>
    /// <param name="appEncryptionDeclarationDocumentId">The opaque resource ID of the document.</param>
    /// <param name="request">The upload result to record.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the updated App Encryption Declaration Documents resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/patch-v1-appencryptiondeclarationdocuments-_id_"/>
    public async Task<ResourceResponse<AppEncryptionDeclarationDocument>> UpdateAppEncryptionDeclarationDocumentAsync(
        string appEncryptionDeclarationDocumentId,
        AppEncryptionDeclarationDocumentUpdateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<AppEncryptionDeclarationDocument>>(
                path: $"/v1/appEncryptionDeclarationDocuments/{appEncryptionDeclarationDocumentId}",
                method: HttpMethod.Patch,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }
}
