using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Enjna.AppStoreConnectApi.Models;

namespace Enjna.AppStoreConnectApi;

public partial class AppStoreConnectAPIClient
{
    /// <summary>
    /// Lists the build uploads of an app and how each one went, including those that failed.
    /// </summary>
    /// <param name="appId">The opaque resource ID of the app.</param>
    /// <param name="query">Optional query parameters such as filters, fields, includes, sorting, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a list of Build Uploads resources.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-apps-_id_-builduploads"/>
    public async Task<ResourceListResponse<BuildUpload>> ListBuildUploadsForAppAsync(
        string appId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<BuildUpload>>(
                path: $"/v1/apps/{appId}/buildUploads",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the IDs of the build uploads of an app.
    /// </summary>
    /// <param name="appId">The opaque resource ID of the app.</param>
    /// <param name="query">Optional query parameters such as a paging limit.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource IDs of the build uploads.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-apps-_id_-relationships-builduploads"/>
    public async Task<ResourceListResponse<ResourceIdentifier>> ListBuildUploadIdsForAppAsync(
        string appId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<ResourceIdentifier>>(
                path: $"/v1/apps/{appId}/relationships/buildUploads",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Starts the upload of a build. Reserve its file with <see cref="CreateBuildUploadFileAsync"/>
    /// next.
    /// </summary>
    /// <param name="request">The build to upload, with its app.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the Build Uploads resource you created.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/post-v1-builduploads"/>
    public async Task<ResourceResponse<BuildUpload>> CreateBuildUploadAsync(
        BuildUploadCreateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<BuildUpload>>(
                path: "/v1/buildUploads",
                method: HttpMethod.Post,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads how the upload of a build is going, and the errors if it failed. Add <c>build</c> to
    /// the <c>include</c> to get the ID of the build that came out of it.
    /// </summary>
    /// <param name="buildUploadId">The opaque resource ID of the build upload.</param>
    /// <param name="query">Optional query parameters such as fields and includes.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a single Build Uploads resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-builduploads-_id_"/>
    public async Task<ResourceResponse<BuildUpload>> GetBuildUploadAsync(
        string buildUploadId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<BuildUpload>>(
                path: $"/v1/buildUploads/{buildUploadId}",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Removes a build upload.
    /// </summary>
    /// <remarks>
    /// Apple doesn't say what happens to the build of an upload that is complete, so use this for
    /// one that failed or that you gave up on. To stop testing a build, expire it with
    /// <see cref="UpdateBuildAsync"/>.
    /// </remarks>
    /// <param name="buildUploadId">The opaque resource ID of the build upload.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task that completes once the App Store Connect API accepts the deletion.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/delete-v1-builduploads-_id_"/>
    public async Task DeleteBuildUploadAsync(
        string buildUploadId,
        CancellationToken cancellationToken = default)
    {
        await MakeRequestAsync<object>(
                path: $"/v1/buildUploads/{buildUploadId}",
                method: HttpMethod.Delete,
                queryParameters: null,
                body: null,
                parseResponse: false,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the files of a build upload.
    /// </summary>
    /// <param name="buildUploadId">The opaque resource ID of the build upload.</param>
    /// <param name="query">Optional query parameters such as fields and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a list of Build Upload Files resources.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-builduploads-_id_-builduploadfiles"/>
    public async Task<ResourceListResponse<BuildUploadFile>> ListFilesForBuildUploadAsync(
        string buildUploadId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<BuildUploadFile>>(
                path: $"/v1/buildUploads/{buildUploadId}/buildUploadFiles",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the IDs of the files of a build upload.
    /// </summary>
    /// <param name="buildUploadId">The opaque resource ID of the build upload.</param>
    /// <param name="query">Optional query parameters such as a paging limit.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource IDs of the files.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-builduploads-_id_-relationships-builduploadfiles"/>
    public async Task<ResourceListResponse<ResourceIdentifier>> ListFileIdsForBuildUploadAsync(
        string buildUploadId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<ResourceIdentifier>>(
                path: $"/v1/buildUploads/{buildUploadId}/relationships/buildUploadFiles",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reserves a file of a build upload. The response says how to split the file and where to send
    /// each part.
    /// </summary>
    /// <remarks>
    /// Send the parts with <see cref="UploadFileAsync"/>, and commit the file with
    /// <see cref="UpdateBuildUploadFileAsync"/>.
    /// </remarks>
    /// <param name="request">The file to reserve, with its build upload.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the Build Upload Files resource you created.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/post-v1-builduploadfiles"/>
    public async Task<ResourceResponse<BuildUploadFile>> CreateBuildUploadFileAsync(
        BuildUploadFileCreateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<BuildUploadFile>>(
                path: "/v1/buildUploadFiles",
                method: HttpMethod.Post,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads a single file of a build upload.
    /// </summary>
    /// <param name="buildUploadFileId">The opaque resource ID of the file.</param>
    /// <param name="query">Optional query parameters such as fields.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a single Build Upload Files resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-builduploadfiles-_id_"/>
    public async Task<ResourceResponse<BuildUploadFile>> GetBuildUploadFileAsync(
        string buildUploadFileId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<BuildUploadFile>>(
                path: $"/v1/buildUploadFiles/{buildUploadFileId}",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Commits a file of a build upload once every part is sent, which makes App Store Connect
    /// process the build.
    /// </summary>
    /// <remarks>
    /// Follow the processing with <see cref="GetBuildUploadAsync"/>. The state of the file only
    /// says that the file arrived.
    /// </remarks>
    /// <param name="buildUploadFileId">The opaque resource ID of the file.</param>
    /// <param name="request">The request body that says the file is complete.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the updated Build Upload Files resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/patch-v1-builduploadfiles-_id_"/>
    public async Task<ResourceResponse<BuildUploadFile>> UpdateBuildUploadFileAsync(
        string buildUploadFileId,
        BuildUploadFileUpdateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<BuildUploadFile>>(
                path: $"/v1/buildUploadFiles/{buildUploadFileId}",
                method: HttpMethod.Patch,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }
}
