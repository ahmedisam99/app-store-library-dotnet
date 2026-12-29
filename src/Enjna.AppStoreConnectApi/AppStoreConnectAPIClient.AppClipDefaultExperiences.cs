using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Enjna.AppStoreConnectApi.Models;
using Enjna.AppStoreConnectApi.Models.Enums;

namespace Enjna.AppStoreConnectApi;

public partial class AppStoreConnectAPIClient
{
    /// <summary>
    /// Lists the default experiences of an App Clip. Include <c>releaseWithAppStoreVersion</c> to
    /// see which App Store version releases each one.
    /// </summary>
    /// <param name="appClipId">The opaque resource ID of the App Clip.</param>
    /// <param name="query">Optional query parameters such as fields, includes, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a list of Default App Clip Experiences resources.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-appclips-_id_-appclipdefaultexperiences"/>
    public async Task<ResourceListResponse<AppClipDefaultExperience>> ListDefaultExperiencesForAppClipAsync(
        string appClipId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<AppClipDefaultExperience>>(
                path: $"/v1/appClips/{appClipId}/appClipDefaultExperiences",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the IDs of the default experiences of an App Clip.
    /// </summary>
    /// <param name="appClipId">The opaque resource ID of the App Clip.</param>
    /// <param name="query">Optional query parameters such as a paging limit.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource IDs of the default App Clip experiences.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-appclips-_id_-relationships-appclipdefaultexperiences"/>
    public async Task<ResourceListResponse<ResourceIdentifier>> ListDefaultExperienceIdsForAppClipAsync(
        string appClipId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<ResourceIdentifier>>(
                path: $"/v1/appClips/{appClipId}/relationships/appClipDefaultExperiences",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads the default App Clip experience that an App Store version releases.
    /// </summary>
    /// <remarks>
    /// Apple doesn't say what it answers for a version without one, so expect either <c>Data</c> to
    /// be <c>null</c> or an <see cref="APIException"/> with status 404. The first has been reported
    /// for an app that has no App Clip.
    /// </remarks>
    /// <param name="appStoreVersionId">The opaque resource ID of the App Store version.</param>
    /// <param name="query">Optional query parameters such as fields, includes, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the Default App Clip Experiences resource, or no data when the version has none.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-appstoreversions-_id_-appclipdefaultexperience"/>
    public async Task<ResourceResponse<AppClipDefaultExperience>> GetAppClipDefaultExperienceForAppStoreVersionAsync(
        string appStoreVersionId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<AppClipDefaultExperience>>(
                path: $"/v1/appStoreVersions/{appStoreVersionId}/appClipDefaultExperience",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads the ID of the default App Clip experience that an App Store version releases.
    /// </summary>
    /// <remarks>
    /// There may be none. Expect what
    /// <see cref="GetAppClipDefaultExperienceForAppStoreVersionAsync"/> says about that here too.
    /// </remarks>
    /// <param name="appStoreVersionId">The opaque resource ID of the App Store version.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource ID of the default App Clip experience, or no data when the version has none.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-appstoreversions-_id_-relationships-appclipdefaultexperience"/>
    public async Task<ResourceResponse<ResourceIdentifier>> GetAppClipDefaultExperienceIdForAppStoreVersionAsync(
        string appStoreVersionId,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<ResourceIdentifier>>(
                path: $"/v1/appStoreVersions/{appStoreVersionId}/relationships/appClipDefaultExperience",
                method: HttpMethod.Get,
                queryParameters: null,
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Attaches a default App Clip experience to an App Store version, in place of the one it has.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Nothing changes for people yet. They see the experience once App Review approves the version
    /// and it is released, and from then on it is the App Clip card of everyone who opens the App
    /// Clip without a matching advanced experience.
    /// </para>
    /// <para>
    /// Apple documents no way to leave a version without one again, and doesn't say until when you
    /// can replace it, or what happens to the experience you replace. Do it before you submit the
    /// version to App Review.
    /// </para>
    /// </remarks>
    /// <param name="appStoreVersionId">The opaque resource ID of the App Store version.</param>
    /// <param name="appClipDefaultExperienceId">The opaque resource ID of the default App Clip experience to attach.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task that completes once the App Store Connect API accepts the change.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/patch-v1-appstoreversions-_id_-relationships-appclipdefaultexperience"/>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/app-clips-and-app-clip-experiences"/>
    public async Task ReplaceAppClipDefaultExperienceForAppStoreVersionAsync(
        string appStoreVersionId,
        string appClipDefaultExperienceId,
        CancellationToken cancellationToken = default)
    {
        await MakeRequestAsync<object>(
                path: $"/v1/appStoreVersions/{appStoreVersionId}/relationships/appClipDefaultExperience",
                method: HttpMethod.Patch,
                queryParameters: null,
                body: RelationshipDeclaration.To("appClipDefaultExperiences", appClipDefaultExperienceId),
                parseResponse: false,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Creates a default experience for an App Clip, which App Review requires for every App Clip.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Upload a build that has the App Clip first. Then name the App Store version to release the
    /// experience with. People see the experience once App Review approves that version and it is
    /// released, and the one that is live until then stays as it is.
    /// </para>
    /// <para>
    /// App Review needs the action here, and a subtitle and a header image in at least the primary
    /// language of the app. If the app has more languages, Apple asks for the same ones here. Add
    /// them with <see cref="CreateAppClipDefaultExperienceLocalizationAsync"/> and
    /// <see cref="CreateAppClipHeaderImageAsync"/>.
    /// </para>
    /// </remarks>
    /// <param name="request">The default App Clip experience to create.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the Default App Clip Experiences resource you created.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/post-v1-appclipdefaultexperiences"/>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/app-clips-and-app-clip-experiences"/>
    /// <seealso href="https://developer.apple.com/help/app-store-connect/reference/app-information/required-localizable-and-editable-properties"/>
    public async Task<ResourceResponse<AppClipDefaultExperience>> CreateAppClipDefaultExperienceAsync(
        AppClipDefaultExperienceCreateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<AppClipDefaultExperience>>(
                path: "/v1/appClipDefaultExperiences",
                method: HttpMethod.Post,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads one default App Clip experience.
    /// </summary>
    /// <param name="appClipDefaultExperienceId">The opaque resource ID of the default App Clip experience.</param>
    /// <param name="query">Optional query parameters such as fields, includes, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the Default App Clip Experiences resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-appclipdefaultexperiences-_id_"/>
    public async Task<ResourceResponse<AppClipDefaultExperience>> GetAppClipDefaultExperienceAsync(
        string appClipDefaultExperienceId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<AppClipDefaultExperience>>(
                path: $"/v1/appClipDefaultExperiences/{appClipDefaultExperienceId}",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Changes the action of a default App Clip experience, or the App Store version to release it
    /// with.
    /// </summary>
    /// <remarks>
    /// Once the version it is attached to is released, Apple doesn't let you change it. Create
    /// another one, attach that to the next version, and people see it when that version is
    /// released.
    /// </remarks>
    /// <param name="appClipDefaultExperienceId">The opaque resource ID of the default App Clip experience.</param>
    /// <param name="request">The attributes and relationships to change.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the updated Default App Clip Experiences resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/patch-v1-appclipdefaultexperiences-_id_"/>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/app-clips-and-app-clip-experiences"/>
    public async Task<ResourceResponse<AppClipDefaultExperience>> UpdateAppClipDefaultExperienceAsync(
        string appClipDefaultExperienceId,
        AppClipDefaultExperienceUpdateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<AppClipDefaultExperience>>(
                path: $"/v1/appClipDefaultExperiences/{appClipDefaultExperienceId}",
                method: HttpMethod.Patch,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Deletes a default App Clip experience that isn't released yet. The API can't bring it back.
    /// </summary>
    /// <remarks>
    /// Apple doesn't let you delete the experience of a released version. To stop offering the App
    /// Clip, release a version of the app without it. If you delete the experience of a version you
    /// are about to submit, give the version another one, since App Review requires it.
    /// </remarks>
    /// <param name="appClipDefaultExperienceId">The opaque resource ID of the default App Clip experience.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task that completes once the App Store Connect API accepts the deletion.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/delete-v1-appclipdefaultexperiences-_id_"/>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/app-clips-and-app-clip-experiences"/>
    public async Task DeleteAppClipDefaultExperienceAsync(
        string appClipDefaultExperienceId,
        CancellationToken cancellationToken = default)
    {
        await MakeRequestAsync<object>(
                path: $"/v1/appClipDefaultExperiences/{appClipDefaultExperienceId}",
                method: HttpMethod.Delete,
                queryParameters: null,
                body: null,
                parseResponse: false,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads the App Store version that releases a default App Clip experience.
    /// </summary>
    /// <remarks>
    /// An experience doesn't need a version. Apple doesn't say what it answers for one without, so
    /// expect either <c>Data</c> to be <c>null</c> or an <see cref="APIException"/> with status 404.
    /// </remarks>
    /// <param name="appClipDefaultExperienceId">The opaque resource ID of the default App Clip experience.</param>
    /// <param name="query">Optional query parameters such as fields, includes, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the App Store Versions resource, or no data when the experience has none.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-appclipdefaultexperiences-_id_-releasewithappstoreversion"/>
    public async Task<ResourceResponse<AppStoreVersion>> GetAppStoreVersionForAppClipDefaultExperienceAsync(
        string appClipDefaultExperienceId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<AppStoreVersion>>(
                path: $"/v1/appClipDefaultExperiences/{appClipDefaultExperienceId}/releaseWithAppStoreVersion",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads the ID of the App Store version that releases a default App Clip experience.
    /// </summary>
    /// <remarks>
    /// There may be none. Expect what
    /// <see cref="GetAppStoreVersionForAppClipDefaultExperienceAsync"/> says about that here too.
    /// </remarks>
    /// <param name="appClipDefaultExperienceId">The opaque resource ID of the default App Clip experience.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource ID of the App Store version, or no data when the experience has none.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-appclipdefaultexperiences-_id_-relationships-releasewithappstoreversion"/>
    public async Task<ResourceResponse<ResourceIdentifier>> GetAppStoreVersionIdForAppClipDefaultExperienceAsync(
        string appClipDefaultExperienceId,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<ResourceIdentifier>>(
                path: $"/v1/appClipDefaultExperiences/{appClipDefaultExperienceId}/relationships/releaseWithAppStoreVersion",
                method: HttpMethod.Get,
                queryParameters: null,
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Sets the App Store version that releases a default App Clip experience, in place of the one
    /// it has.
    /// </summary>
    /// <remarks>
    /// This is <see cref="ReplaceAppClipDefaultExperienceForAppStoreVersionAsync"/> from the other
    /// side, and that method says when people see the experience.
    /// </remarks>
    /// <param name="appClipDefaultExperienceId">The opaque resource ID of the default App Clip experience.</param>
    /// <param name="appStoreVersionId">The opaque resource ID of the App Store version to release the experience with.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task that completes once the App Store Connect API accepts the change.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/patch-v1-appclipdefaultexperiences-_id_-relationships-releasewithappstoreversion"/>
    public async Task ReplaceAppStoreVersionForAppClipDefaultExperienceAsync(
        string appClipDefaultExperienceId,
        string appStoreVersionId,
        CancellationToken cancellationToken = default)
    {
        await MakeRequestAsync<object>(
                path: $"/v1/appClipDefaultExperiences/{appClipDefaultExperienceId}/relationships/releaseWithAppStoreVersion",
                method: HttpMethod.Patch,
                queryParameters: null,
                body: RelationshipDeclaration.To("appStoreVersions", appStoreVersionId),
                parseResponse: false,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the text of a default App Clip experience in each of its languages. Filter by
    /// <c>locale</c> to find one.
    /// </summary>
    /// <param name="appClipDefaultExperienceId">The opaque resource ID of the default App Clip experience.</param>
    /// <param name="query">Optional query parameters such as filters, fields, includes, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a list of Default App Clip Experience Localizations resources.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-appclipdefaultexperiences-_id_-appclipdefaultexperiencelocalizations"/>
    public async Task<ResourceListResponse<AppClipDefaultExperienceLocalization>> ListLocalizationsForAppClipDefaultExperienceAsync(
        string appClipDefaultExperienceId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<AppClipDefaultExperienceLocalization>>(
                path: $"/v1/appClipDefaultExperiences/{appClipDefaultExperienceId}/appClipDefaultExperienceLocalizations",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the IDs of the localizations of a default App Clip experience.
    /// </summary>
    /// <param name="appClipDefaultExperienceId">The opaque resource ID of the default App Clip experience.</param>
    /// <param name="query">Optional query parameters such as a paging limit.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource IDs of the localizations.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-appclipdefaultexperiences-_id_-relationships-appclipdefaultexperiencelocalizations"/>
    public async Task<ResourceListResponse<ResourceIdentifier>> ListLocalizationIdsForAppClipDefaultExperienceAsync(
        string appClipDefaultExperienceId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<ResourceIdentifier>>(
                path: $"/v1/appClipDefaultExperiences/{appClipDefaultExperienceId}/relationships/appClipDefaultExperienceLocalizations",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Adds a language to a default App Clip experience.
    /// </summary>
    /// <remarks>
    /// Each language needs a header image too, which you add with
    /// <see cref="CreateAppClipHeaderImageAsync"/>.
    /// </remarks>
    /// <param name="request">The language to add, with its text.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the Default App Clip Experience Localizations resource you created.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/post-v1-appclipdefaultexperiencelocalizations"/>
    public async Task<ResourceResponse<AppClipDefaultExperienceLocalization>> CreateAppClipDefaultExperienceLocalizationAsync(
        AppClipDefaultExperienceLocalizationCreateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<AppClipDefaultExperienceLocalization>>(
                path: "/v1/appClipDefaultExperienceLocalizations",
                method: HttpMethod.Post,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads one localization of a default App Clip experience.
    /// </summary>
    /// <param name="appClipDefaultExperienceLocalizationId">The opaque resource ID of the localization.</param>
    /// <param name="query">Optional query parameters such as fields and includes.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the Default App Clip Experience Localizations resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-appclipdefaultexperiencelocalizations-_id_"/>
    public async Task<ResourceResponse<AppClipDefaultExperienceLocalization>> GetAppClipDefaultExperienceLocalizationAsync(
        string appClipDefaultExperienceLocalizationId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<AppClipDefaultExperienceLocalization>>(
                path: $"/v1/appClipDefaultExperienceLocalizations/{appClipDefaultExperienceLocalizationId}",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Changes the subtitle of a default App Clip experience in one language.
    /// </summary>
    /// <remarks>
    /// Like the experience itself, it can't change once it is released. See
    /// <see cref="UpdateAppClipDefaultExperienceAsync"/>.
    /// </remarks>
    /// <param name="appClipDefaultExperienceLocalizationId">The opaque resource ID of the localization.</param>
    /// <param name="request">The attributes to change.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the updated Default App Clip Experience Localizations resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/patch-v1-appclipdefaultexperiencelocalizations-_id_"/>
    public async Task<ResourceResponse<AppClipDefaultExperienceLocalization>> UpdateAppClipDefaultExperienceLocalizationAsync(
        string appClipDefaultExperienceLocalizationId,
        AppClipDefaultExperienceLocalizationUpdateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<AppClipDefaultExperienceLocalization>>(
                path: $"/v1/appClipDefaultExperienceLocalizations/{appClipDefaultExperienceLocalizationId}",
                method: HttpMethod.Patch,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Removes a language from a default App Clip experience that isn't released yet. The API can't
    /// bring it back.
    /// </summary>
    /// <remarks>
    /// Keep the primary language of the app, which App Review needs.
    /// </remarks>
    /// <param name="appClipDefaultExperienceLocalizationId">The opaque resource ID of the localization.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task that completes once the App Store Connect API accepts the deletion.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/delete-v1-appclipdefaultexperiencelocalizations-_id_"/>
    public async Task DeleteAppClipDefaultExperienceLocalizationAsync(
        string appClipDefaultExperienceLocalizationId,
        CancellationToken cancellationToken = default)
    {
        await MakeRequestAsync<object>(
                path: $"/v1/appClipDefaultExperienceLocalizations/{appClipDefaultExperienceLocalizationId}",
                method: HttpMethod.Delete,
                queryParameters: null,
                body: null,
                parseResponse: false,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads the header image of a default App Clip experience in one language.
    /// </summary>
    /// <remarks>
    /// Apple doesn't say what it answers for a localization without one, so expect either
    /// <c>Data</c> to be <c>null</c> or an <see cref="APIException"/> with status 404.
    /// </remarks>
    /// <param name="appClipDefaultExperienceLocalizationId">The opaque resource ID of the localization.</param>
    /// <param name="query">Optional query parameters such as fields and includes.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the App Clip Header Images resource, or no data when the localization has none.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-appclipdefaultexperiencelocalizations-_id_-appclipheaderimage"/>
    public async Task<ResourceResponse<AppClipHeaderImage>> GetHeaderImageForAppClipDefaultExperienceLocalizationAsync(
        string appClipDefaultExperienceLocalizationId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<AppClipHeaderImage>>(
                path: $"/v1/appClipDefaultExperienceLocalizations/{appClipDefaultExperienceLocalizationId}/appClipHeaderImage",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads the ID of the header image of a default App Clip experience in one language.
    /// </summary>
    /// <remarks>
    /// There may be none. Expect what
    /// <see cref="GetHeaderImageForAppClipDefaultExperienceLocalizationAsync"/> says about that
    /// here too.
    /// </remarks>
    /// <param name="appClipDefaultExperienceLocalizationId">The opaque resource ID of the localization.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource ID of the header image, or no data when the localization has none.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-appclipdefaultexperiencelocalizations-_id_-relationships-appclipheaderimage"/>
    public async Task<ResourceResponse<ResourceIdentifier>> GetHeaderImageIdForAppClipDefaultExperienceLocalizationAsync(
        string appClipDefaultExperienceLocalizationId,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<ResourceIdentifier>>(
                path: $"/v1/appClipDefaultExperienceLocalizations/{appClipDefaultExperienceLocalizationId}/relationships/appClipHeaderImage",
                method: HttpMethod.Get,
                queryParameters: null,
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reserves the header image of a default App Clip experience in one language. Send the file
    /// with <see cref="UploadAssetAsync"/>, then commit it with
    /// <see cref="UpdateAppClipHeaderImageAsync"/>.
    /// </summary>
    /// <remarks>
    /// The image has to be 1800 x 1200 pixels, in a <c>.png</c>, <c>.jpg</c> or <c>.jpeg</c> file
    /// without transparency.
    /// </remarks>
    /// <param name="request">The header image to reserve, with its file name and size.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the App Clip Header Images resource you created.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/post-v1-appclipheaderimages"/>
    /// <seealso href="https://developer.apple.com/help/app-store-connect/offer-app-clip-experiences/offer-a-default-app-clip-experience"/>
    /// <seealso href="https://developer.apple.com/design/human-interface-guidelines/app-clips"/>
    public async Task<ResourceResponse<AppClipHeaderImage>> CreateAppClipHeaderImageAsync(
        AppClipHeaderImageCreateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<AppClipHeaderImage>>(
                path: "/v1/appClipHeaderImages",
                method: HttpMethod.Post,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads one header image, including how far its upload got.
    /// </summary>
    /// <param name="appClipHeaderImageId">The opaque resource ID of the header image.</param>
    /// <param name="query">Optional query parameters such as fields and includes.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the App Clip Header Images resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-appclipheaderimages-_id_"/>
    public async Task<ResourceResponse<AppClipHeaderImage>> GetAppClipHeaderImageAsync(
        string appClipHeaderImageId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<AppClipHeaderImage>>(
                path: $"/v1/appClipHeaderImages/{appClipHeaderImageId}",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Commits a header image once every part of the file is uploaded, and hands App Store Connect
    /// the checksum to verify what it received.
    /// </summary>
    /// <remarks>
    /// App Store Connect then processes the file, which can take a few minutes. Read it again to
    /// see whether its state became <see cref="AppMediaAssetStateState.Complete"/> or
    /// <see cref="AppMediaAssetStateState.Failed"/>. A committed file can't change and a failed one
    /// can't be retried, so to replace either, delete it and start again.
    /// </remarks>
    /// <param name="appClipHeaderImageId">The opaque resource ID of the header image.</param>
    /// <param name="request">The upload result to record.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the updated App Clip Header Images resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/patch-v1-appclipheaderimages-_id_"/>
    public async Task<ResourceResponse<AppClipHeaderImage>> UpdateAppClipHeaderImageAsync(
        string appClipHeaderImageId,
        AppClipHeaderImageUpdateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<AppClipHeaderImage>>(
                path: $"/v1/appClipHeaderImages/{appClipHeaderImageId}",
                method: HttpMethod.Patch,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Deletes the header image of a default App Clip experience that isn't released yet, whether
    /// or not you finished uploading it. The API can't bring it back.
    /// </summary>
    /// <param name="appClipHeaderImageId">The opaque resource ID of the header image.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task that completes once the App Store Connect API accepts the deletion.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/delete-v1-appclipheaderimages-_id_"/>
    public async Task DeleteAppClipHeaderImageAsync(
        string appClipHeaderImageId,
        CancellationToken cancellationToken = default)
    {
        await MakeRequestAsync<object>(
                path: $"/v1/appClipHeaderImages/{appClipHeaderImageId}",
                method: HttpMethod.Delete,
                queryParameters: null,
                body: null,
                parseResponse: false,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads the links that App Review opens to try a default App Clip experience.
    /// </summary>
    /// <remarks>
    /// Apple doesn't say what it answers for an experience without them, so expect either
    /// <c>Data</c> to be <c>null</c> or an <see cref="APIException"/> with status 404.
    /// </remarks>
    /// <param name="appClipDefaultExperienceId">The opaque resource ID of the default App Clip experience.</param>
    /// <param name="query">Optional query parameters such as fields and includes.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the App Clip App Store Review Details resource, or no data when the experience has none.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-appclipdefaultexperiences-_id_-appclipappstorereviewdetail"/>
    public async Task<ResourceResponse<AppClipAppStoreReviewDetail>> GetAppStoreReviewDetailForAppClipDefaultExperienceAsync(
        string appClipDefaultExperienceId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<AppClipAppStoreReviewDetail>>(
                path: $"/v1/appClipDefaultExperiences/{appClipDefaultExperienceId}/appClipAppStoreReviewDetail",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads the ID of the App Review details of a default App Clip experience.
    /// </summary>
    /// <remarks>
    /// There may be none. Expect what
    /// <see cref="GetAppStoreReviewDetailForAppClipDefaultExperienceAsync"/> says about that here
    /// too.
    /// </remarks>
    /// <param name="appClipDefaultExperienceId">The opaque resource ID of the default App Clip experience.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource ID of the review detail, or no data when the experience has none.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-appclipdefaultexperiences-_id_-relationships-appclipappstorereviewdetail"/>
    public async Task<ResourceResponse<ResourceIdentifier>> GetAppStoreReviewDetailIdForAppClipDefaultExperienceAsync(
        string appClipDefaultExperienceId,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<ResourceIdentifier>>(
                path: $"/v1/appClipDefaultExperiences/{appClipDefaultExperienceId}/relationships/appClipAppStoreReviewDetail",
                method: HttpMethod.Get,
                queryParameters: null,
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Gives App Review links that open an App Clip, so that it can try what the App Clip does.
    /// </summary>
    /// <remarks>
    /// They help App Review understand what the App Clip does. Apple's reference says that App
    /// Review requires them, and its help calls them optional.
    /// </remarks>
    /// <param name="request">The links, and the experience they are for.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the App Clip App Store Review Details resource you created.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/post-v1-appclipappstorereviewdetails"/>
    /// <seealso href="https://developer.apple.com/help/app-store-connect/offer-app-clip-experiences/overview-of-app-clips"/>
    public async Task<ResourceResponse<AppClipAppStoreReviewDetail>> CreateAppClipAppStoreReviewDetailAsync(
        AppClipAppStoreReviewDetailCreateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<AppClipAppStoreReviewDetail>>(
                path: "/v1/appClipAppStoreReviewDetails",
                method: HttpMethod.Post,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads one App Review detail of an App Clip.
    /// </summary>
    /// <param name="appClipAppStoreReviewDetailId">The opaque resource ID of the review detail.</param>
    /// <param name="query">Optional query parameters such as fields and includes.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the App Clip App Store Review Details resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-appclipappstorereviewdetails-_id_"/>
    public async Task<ResourceResponse<AppClipAppStoreReviewDetail>> GetAppClipAppStoreReviewDetailAsync(
        string appClipAppStoreReviewDetailId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<AppClipAppStoreReviewDetail>>(
                path: $"/v1/appClipAppStoreReviewDetails/{appClipAppStoreReviewDetailId}",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Changes the links that App Review opens to try an App Clip.
    /// </summary>
    /// <param name="appClipAppStoreReviewDetailId">The opaque resource ID of the review detail.</param>
    /// <param name="request">The attributes to change.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the updated App Clip App Store Review Details resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/patch-v1-appclipappstorereviewdetails-_id_"/>
    public async Task<ResourceResponse<AppClipAppStoreReviewDetail>> UpdateAppClipAppStoreReviewDetailAsync(
        string appClipAppStoreReviewDetailId,
        AppClipAppStoreReviewDetailUpdateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<AppClipAppStoreReviewDetail>>(
                path: $"/v1/appClipAppStoreReviewDetails/{appClipAppStoreReviewDetailId}",
                method: HttpMethod.Patch,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }
}
