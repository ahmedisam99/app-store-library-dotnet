using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Enjna.AppStoreConnectApi.Models;
using Enjna.AppStoreConnectApi.Models.Enums;

namespace Enjna.AppStoreConnectApi;

public partial class AppStoreConnectAPIClient
{
    /// <summary>
    /// Lists the advanced experiences of an App Clip. Filter by <c>status</c> to leave out the ones
    /// that are turned off, and include <c>localizations</c> to read their text.
    /// </summary>
    /// <param name="appClipId">The opaque resource ID of the App Clip.</param>
    /// <param name="query">Optional query parameters such as filters, fields, includes, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a list of Advanced App Clip Experiences resources.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-appclips-_id_-appclipadvancedexperiences"/>
    public async Task<ResourceListResponse<AppClipAdvancedExperience>> ListAdvancedExperiencesForAppClipAsync(
        string appClipId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<AppClipAdvancedExperience>>(
                path: $"/v1/appClips/{appClipId}/appClipAdvancedExperiences",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the IDs of the advanced experiences of an App Clip.
    /// </summary>
    /// <param name="appClipId">The opaque resource ID of the App Clip.</param>
    /// <param name="query">Optional query parameters such as a paging limit.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource IDs of the advanced App Clip experiences.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-appclips-_id_-relationships-appclipadvancedexperiences"/>
    public async Task<ResourceListResponse<ResourceIdentifier>> ListAdvancedExperienceIdsForAppClipAsync(
        string appClipId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<ResourceIdentifier>>(
                path: $"/v1/appClips/{appClipId}/relationships/appClipAdvancedExperiences",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Creates an advanced experience for an App Clip: a card of its own for one link, which can
    /// belong to a place in Apple Maps.
    /// </summary>
    /// <remarks>
    /// <para>
    /// It doesn't wait for a version of the app. Apple gets it right away, documents no review for
    /// it, and says that people can use it once its status is
    /// <see cref="AppClipAdvancedExperienceStatus.Received"/>. The App Clip itself has to be on the
    /// App Store, with a default experience.
    /// </para>
    /// <para>
    /// You can't undo this completely. The link can't change, nothing deletes the experience, and
    /// <see cref="AppClipAdvancedExperienceUpdateRequestDataAttributes.Removed"/> only turns it
    /// off. Developers report that the link stays taken after that, also for another app, so don't
    /// try one out with a link you need elsewhere.
    /// </para>
    /// <para>
    /// Upload the image first, with <see cref="CreateAppClipAdvancedExperienceImageAsync"/>.
    /// </para>
    /// </remarks>
    /// <param name="request">The experience to create, with its languages in the included array.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the Advanced App Clip Experiences resource you created.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/post-v1-appclipadvancedexperiences"/>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/app-clips-and-app-clip-experiences"/>
    /// <seealso href="https://developer.apple.com/help/app-store-connect/offer-app-clip-experiences/offer-an-advanced-app-clip-experience"/>
    public async Task<ResourceResponse<AppClipAdvancedExperience>> CreateAppClipAdvancedExperienceAsync(
        AppClipAdvancedExperienceCreateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<AppClipAdvancedExperience>>(
                path: "/v1/appClipAdvancedExperiences",
                method: HttpMethod.Post,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads one advanced App Clip experience. Include <c>localizations</c> to read its text.
    /// </summary>
    /// <param name="appClipAdvancedExperienceId">The opaque resource ID of the advanced App Clip experience.</param>
    /// <param name="query">Optional query parameters such as fields, includes, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the Advanced App Clip Experiences resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-appclipadvancedexperiences-_id_"/>
    public async Task<ResourceResponse<AppClipAdvancedExperience>> GetAppClipAdvancedExperienceAsync(
        string appClipAdvancedExperienceId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<AppClipAdvancedExperience>>(
                path: $"/v1/appClipAdvancedExperiences/{appClipAdvancedExperienceId}",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Changes an advanced App Clip experience, or removes it.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Expect a change to reach people without a new version and without a review. Apple's help
    /// says that you can edit an advanced experience at any time. Its guide says that you can't
    /// change one of an App Clip that is released, but developers report doing so.
    /// </para>
    /// <para>
    /// To remove the experience, set
    /// <see cref="AppClipAdvancedExperienceUpdateRequestDataAttributes.Removed"/>. Apple
    /// contradicts itself on this too. Its guide says that you can't delete the experiences of a
    /// released version unless you release one without the App Clip, and its reference speaks of
    /// unreleased experiences only. Its help says that you can deactivate one as needed. A
    /// developer has reported an App Clip that still opened 48 hours later, so don't rely on people
    /// losing the card.
    /// </para>
    /// </remarks>
    /// <param name="appClipAdvancedExperienceId">The opaque resource ID of the advanced App Clip experience.</param>
    /// <param name="request">The attributes and relationships to change, with new languages in the included array.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the updated Advanced App Clip Experiences resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/patch-v1-appclipadvancedexperiences-_id_"/>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/app-clips-and-app-clip-experiences"/>
    /// <seealso href="https://developer.apple.com/help/app-store-connect/reference/app-information/required-localizable-and-editable-properties"/>
    /// <seealso href="https://developer.apple.com/help/app-store-connect/offer-app-clip-experiences/manage-an-app-clip-experience"/>
    public async Task<ResourceResponse<AppClipAdvancedExperience>> UpdateAppClipAdvancedExperienceAsync(
        string appClipAdvancedExperienceId,
        AppClipAdvancedExperienceUpdateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<AppClipAdvancedExperience>>(
                path: $"/v1/appClipAdvancedExperiences/{appClipAdvancedExperienceId}",
                method: HttpMethod.Patch,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reserves an image for an advanced App Clip experience. Send the file with
    /// <see cref="UploadAssetAsync"/>, then commit it with
    /// <see cref="UpdateAppClipAdvancedExperienceImageAsync"/>.
    /// </summary>
    /// <remarks>
    /// <para>
    /// The image has to be 1800 x 1200 pixels, in a <c>.png</c> or <c>.jpg</c> file without
    /// transparency.
    /// </para>
    /// <para>
    /// It belongs to nothing yet. Name it as the <c>HeaderImage</c> when you create or change an
    /// experience. No endpoint deletes an image, or lists the ones that no experience uses.
    /// </para>
    /// </remarks>
    /// <param name="request">The image to reserve, with its file name and size.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the Advanced App Clip Experience Images resource you created.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/post-v1-appclipadvancedexperienceimages"/>
    /// <seealso href="https://developer.apple.com/design/human-interface-guidelines/app-clips"/>
    public async Task<ResourceResponse<AppClipAdvancedExperienceImage>> CreateAppClipAdvancedExperienceImageAsync(
        AppClipAdvancedExperienceImageCreateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<AppClipAdvancedExperienceImage>>(
                path: "/v1/appClipAdvancedExperienceImages",
                method: HttpMethod.Post,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads one image of an advanced App Clip experience, including how far its upload got.
    /// </summary>
    /// <param name="appClipAdvancedExperienceImageId">The opaque resource ID of the image.</param>
    /// <param name="query">Optional query parameters such as fields.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the Advanced App Clip Experience Images resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-appclipadvancedexperienceimages-_id_"/>
    public async Task<ResourceResponse<AppClipAdvancedExperienceImage>> GetAppClipAdvancedExperienceImageAsync(
        string appClipAdvancedExperienceImageId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<AppClipAdvancedExperienceImage>>(
                path: $"/v1/appClipAdvancedExperienceImages/{appClipAdvancedExperienceImageId}",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Commits an image once every part of the file is uploaded, and hands App Store Connect the
    /// checksum to verify what it received.
    /// </summary>
    /// <remarks>
    /// App Store Connect then processes the file, which can take a few minutes. Read it again to
    /// see whether its state became <see cref="AppMediaAssetStateState.Complete"/> or
    /// <see cref="AppMediaAssetStateState.Failed"/>. A committed file can't change and a failed one
    /// can't be retried, so to replace either, reserve another image.
    /// </remarks>
    /// <param name="appClipAdvancedExperienceImageId">The opaque resource ID of the image.</param>
    /// <param name="request">The upload result to record.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the updated Advanced App Clip Experience Images resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/patch-v1-appclipadvancedexperienceimages-_id_"/>
    public async Task<ResourceResponse<AppClipAdvancedExperienceImage>> UpdateAppClipAdvancedExperienceImageAsync(
        string appClipAdvancedExperienceImageId,
        AppClipAdvancedExperienceImageUpdateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<AppClipAdvancedExperienceImage>>(
                path: $"/v1/appClipAdvancedExperienceImages/{appClipAdvancedExperienceImageId}",
                method: HttpMethod.Patch,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }
}
