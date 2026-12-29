using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Enjna.AppStoreConnectApi.Models;
using Enjna.AppStoreConnectApi.Models.Enums;

namespace Enjna.AppStoreConnectApi;

public partial class AppStoreConnectAPIClient
{
    /// <summary>
    /// Reads what you told App Review about an App Store version: whom to contact, how to sign in,
    /// and your notes.
    /// </summary>
    /// <param name="appStoreVersionId">The opaque resource ID of the App Store version.</param>
    /// <param name="query">Optional query parameters such as fields, includes, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the App Store Review Details resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-appstoreversions-_id_-appstorereviewdetail"/>
    public async Task<ResourceResponse<AppStoreReviewDetail>> GetAppStoreReviewDetailForAppStoreVersionAsync(
        string appStoreVersionId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<AppStoreReviewDetail>>(
                path: $"/v1/appStoreVersions/{appStoreVersionId}/appStoreReviewDetail",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads the ID of the App Store review detail of an App Store version.
    /// </summary>
    /// <param name="appStoreVersionId">The opaque resource ID of the App Store version.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource ID of the App Store review detail.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-appstoreversions-_id_-relationships-appstorereviewdetail"/>
    public async Task<ResourceResponse<ResourceIdentifier>> GetAppStoreReviewDetailIdForAppStoreVersionAsync(
        string appStoreVersionId,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<ResourceIdentifier>>(
                path: $"/v1/appStoreVersions/{appStoreVersionId}/relationships/appStoreReviewDetail",
                method: HttpMethod.Get,
                queryParameters: null,
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Tells App Review whom to contact about an App Store version, and how to sign in to test it.
    /// </summary>
    /// <remarks>
    /// A version has only one review detail, and an update starts with a copy of the last
    /// version's. So read it first with
    /// <see cref="GetAppStoreReviewDetailForAppStoreVersionAsync"/>, and change that one with
    /// <see cref="UpdateAppStoreReviewDetailAsync"/>. Before you submit the version, App Review
    /// needs <see cref="AppStoreReviewDetailCreateRequestDataAttributes.ContactFirstName"/>,
    /// <see cref="AppStoreReviewDetailCreateRequestDataAttributes.ContactLastName"/>,
    /// <see cref="AppStoreReviewDetailCreateRequestDataAttributes.ContactPhone"/>,
    /// <see cref="AppStoreReviewDetailCreateRequestDataAttributes.ContactEmail"/> and
    /// <see cref="AppStoreReviewDetailCreateRequestDataAttributes.DemoAccountRequired"/>. If it has
    /// to sign in, it also needs
    /// <see cref="AppStoreReviewDetailCreateRequestDataAttributes.DemoAccountName"/> and
    /// <see cref="AppStoreReviewDetailCreateRequestDataAttributes.DemoAccountPassword"/>. Put any
    /// further accounts in <see cref="AppStoreReviewDetailCreateRequestDataAttributes.Notes"/>.
    /// </remarks>
    /// <param name="request">The details to create, and the version they are for.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the App Store Review Details resource you created.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/post-v1-appstorereviewdetails"/>
    public async Task<ResourceResponse<AppStoreReviewDetail>> CreateAppStoreReviewDetailAsync(
        AppStoreReviewDetailCreateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<AppStoreReviewDetail>>(
                path: "/v1/appStoreReviewDetails",
                method: HttpMethod.Post,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads one App Store review detail.
    /// </summary>
    /// <param name="appStoreReviewDetailId">The opaque resource ID of the App Store review detail.</param>
    /// <param name="query">Optional query parameters such as fields, includes, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the App Store Review Details resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-appstorereviewdetails-_id_"/>
    public async Task<ResourceResponse<AppStoreReviewDetail>> GetAppStoreReviewDetailAsync(
        string appStoreReviewDetailId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<AppStoreReviewDetail>>(
                path: $"/v1/appStoreReviewDetails/{appStoreReviewDetailId}",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Changes what you told App Review about an App Store version. You can do this in any state of
    /// the version.
    /// </summary>
    /// <remarks>
    /// App Review also reads the details of the latest approved version when you submit something
    /// without a version, such as an in-app event.
    /// </remarks>
    /// <param name="appStoreReviewDetailId">The opaque resource ID of the App Store review detail.</param>
    /// <param name="request">The attributes to change.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the updated App Store Review Details resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/patch-v1-appstorereviewdetails-_id_"/>
    public async Task<ResourceResponse<AppStoreReviewDetail>> UpdateAppStoreReviewDetailAsync(
        string appStoreReviewDetailId,
        AppStoreReviewDetailUpdateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<AppStoreReviewDetail>>(
                path: $"/v1/appStoreReviewDetails/{appStoreReviewDetailId}",
                method: HttpMethod.Patch,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the files attached to an App Store review detail.
    /// </summary>
    /// <param name="appStoreReviewDetailId">The opaque resource ID of the App Store review detail.</param>
    /// <param name="query">Optional query parameters such as fields, includes, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a list of App Store Review Attachments resources.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-appstorereviewdetails-_id_-appstorereviewattachments"/>
    public async Task<ResourceListResponse<AppStoreReviewAttachment>> ListAttachmentsForAppStoreReviewDetailAsync(
        string appStoreReviewDetailId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<AppStoreReviewAttachment>>(
                path: $"/v1/appStoreReviewDetails/{appStoreReviewDetailId}/appStoreReviewAttachments",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the IDs of the files attached to an App Store review detail.
    /// </summary>
    /// <param name="appStoreReviewDetailId">The opaque resource ID of the App Store review detail.</param>
    /// <param name="query">Optional query parameters such as a paging limit.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource IDs of the attachments.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-appstorereviewdetails-_id_-relationships-appstorereviewattachments"/>
    public async Task<ResourceListResponse<ResourceIdentifier>> ListAttachmentIdsForAppStoreReviewDetailAsync(
        string appStoreReviewDetailId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<ResourceIdentifier>>(
                path: $"/v1/appStoreReviewDetails/{appStoreReviewDetailId}/relationships/appStoreReviewAttachments",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reserves a file for App Review, such as a document or a demo video. Send the file with
    /// <see cref="UploadAssetAsync"/>, then commit it with
    /// <see cref="UpdateAppStoreReviewAttachmentAsync"/>.
    /// </summary>
    /// <param name="request">The App Store review attachment to reserve, with its file name and size.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the App Store Review Attachments resource you created.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/post-v1-appstorereviewattachments"/>
    public async Task<ResourceResponse<AppStoreReviewAttachment>> CreateAppStoreReviewAttachmentAsync(
        AppStoreReviewAttachmentCreateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<AppStoreReviewAttachment>>(
                path: "/v1/appStoreReviewAttachments",
                method: HttpMethod.Post,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads one App Store review attachment, including how far its upload got.
    /// </summary>
    /// <param name="appStoreReviewAttachmentId">The opaque resource ID of the App Store review attachment.</param>
    /// <param name="query">Optional query parameters such as fields and includes.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the App Store Review Attachments resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-appstorereviewattachments-_id_"/>
    public async Task<ResourceResponse<AppStoreReviewAttachment>> GetAppStoreReviewAttachmentAsync(
        string appStoreReviewAttachmentId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<AppStoreReviewAttachment>>(
                path: $"/v1/appStoreReviewAttachments/{appStoreReviewAttachmentId}",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Commits an App Store review attachment once every part of the file is uploaded, and hands
    /// App Store Connect the checksum to verify what it received.
    /// </summary>
    /// <remarks>
    /// App Store Connect then processes the file, which can take a few minutes. Read it again to
    /// see whether its state became <see cref="AppMediaAssetStateState.Complete"/> or
    /// <see cref="AppMediaAssetStateState.Failed"/>. A committed file can't change and a failed one
    /// can't be retried, so to replace either, delete it and start again.
    /// </remarks>
    /// <param name="appStoreReviewAttachmentId">The opaque resource ID of the App Store review attachment.</param>
    /// <param name="request">The upload result to record.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the updated App Store Review Attachments resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/patch-v1-appstorereviewattachments-_id_"/>
    public async Task<ResourceResponse<AppStoreReviewAttachment>> UpdateAppStoreReviewAttachmentAsync(
        string appStoreReviewAttachmentId,
        AppStoreReviewAttachmentUpdateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<AppStoreReviewAttachment>>(
                path: $"/v1/appStoreReviewAttachments/{appStoreReviewAttachmentId}",
                method: HttpMethod.Patch,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Deletes an App Store review attachment, whether or not you finished uploading it. Do this
    /// before you submit the version to App Review.
    /// </summary>
    /// <param name="appStoreReviewAttachmentId">The opaque resource ID of the App Store review attachment.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task that completes once the App Store Connect API accepts the deletion.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/delete-v1-appstorereviewattachments-_id_"/>
    public async Task DeleteAppStoreReviewAttachmentAsync(
        string appStoreReviewAttachmentId,
        CancellationToken cancellationToken = default)
    {
        await MakeRequestAsync<object>(
                path: $"/v1/appStoreReviewAttachments/{appStoreReviewAttachmentId}",
                method: HttpMethod.Delete,
                queryParameters: null,
                body: null,
                parseResponse: false,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }
}
