using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Enjna.AppStoreConnectApi.Models;

namespace Enjna.AppStoreConnectApi;

public partial class AppStoreConnectAPIClient
{
    /// <summary>
    /// Lists the product page experiments of an app, the ones that ended included. Filter by
    /// <c>state</c> to narrow the list.
    /// </summary>
    /// <param name="appId">The opaque resource ID of the app.</param>
    /// <param name="query">Optional query parameters such as filters, fields, includes, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a list of App Store Version Experiments resources.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-apps-_id_-appstoreversionexperimentsv2"/>
    public async Task<ResourceListResponse<AppStoreVersionExperimentV2>> ListAppStoreVersionExperimentsForAppAsync(
        string appId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<AppStoreVersionExperimentV2>>(
                path: $"/v1/apps/{appId}/appStoreVersionExperimentsV2",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the IDs of the product page experiments of an app.
    /// </summary>
    /// <param name="appId">The opaque resource ID of the app.</param>
    /// <param name="query">Optional query parameters such as a paging limit.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource IDs of the experiments.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-apps-_id_-relationships-appstoreversionexperimentsv2"/>
    public async Task<ResourceListResponse<ResourceIdentifier>> ListAppStoreVersionExperimentIdsForAppAsync(
        string appId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<ResourceIdentifier>>(
                path: $"/v1/apps/{appId}/relationships/appStoreVersionExperimentsV2",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the product page experiments of an App Store version. Filter by <c>state</c> to narrow
    /// the list.
    /// </summary>
    /// <param name="appStoreVersionId">The opaque resource ID of the App Store version.</param>
    /// <param name="query">Optional query parameters such as filters, fields, includes, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a list of App Store Version Experiments resources.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-appstoreversions-_id_-appstoreversionexperimentsv2"/>
    public async Task<ResourceListResponse<AppStoreVersionExperimentV2>> ListAppStoreVersionExperimentsForAppStoreVersionAsync(
        string appStoreVersionId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<AppStoreVersionExperimentV2>>(
                path: $"/v1/appStoreVersions/{appStoreVersionId}/appStoreVersionExperimentsV2",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the IDs of the product page experiments of an App Store version.
    /// </summary>
    /// <param name="appStoreVersionId">The opaque resource ID of the App Store version.</param>
    /// <param name="query">Optional query parameters such as a paging limit.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource IDs of the experiments.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-appstoreversions-_id_-relationships-appstoreversionexperimentsv2"/>
    public async Task<ResourceListResponse<ResourceIdentifier>> ListAppStoreVersionExperimentIdsForAppStoreVersionAsync(
        string appStoreVersionId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<ResourceIdentifier>>(
                path: $"/v1/appStoreVersions/{appStoreVersionId}/relationships/appStoreVersionExperimentsV2",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Creates a product page experiment. It shows nothing to anyone until you start it with
    /// <see cref="UpdateAppStoreVersionExperimentAsync"/>.
    /// </summary>
    /// <remarks>
    /// The app has to be on the App Store, or available for pre-order. Apple refuses a second
    /// experiment while one is a draft, so look for one with
    /// <see cref="ListAppStoreVersionExperimentsForAppAsync"/> first.
    /// </remarks>
    /// <param name="request">The experiment to create, and the app it belongs to.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the App Store Version Experiments resource you created.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/post-v2-appstoreversionexperiments"/>
    public async Task<ResourceResponse<AppStoreVersionExperimentV2>> CreateAppStoreVersionExperimentAsync(
        AppStoreVersionExperimentV2CreateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<AppStoreVersionExperimentV2>>(
                path: "/v2/appStoreVersionExperiments",
                method: HttpMethod.Post,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads one product page experiment, including its state.
    /// </summary>
    /// <param name="appStoreVersionExperimentId">The opaque resource ID of the experiment.</param>
    /// <param name="query">Optional query parameters such as fields, includes, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the App Store Version Experiments resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v2-appstoreversionexperiments-_id_"/>
    public async Task<ResourceResponse<AppStoreVersionExperimentV2>> GetAppStoreVersionExperimentAsync(
        string appStoreVersionExperimentId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<AppStoreVersionExperimentV2>>(
                path: $"/v2/appStoreVersionExperiments/{appStoreVersionExperimentId}",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Changes a product page experiment, or starts it.
    /// </summary>
    /// <remarks>
    /// If the experiment needs App Review, Apple refuses to start it before it is approved. Once it
    /// runs, some people see a treatment instead of the product page, for up to 90 days, and you
    /// can't change it. An experiment that you stop can't be started again.
    /// </remarks>
    /// <param name="appStoreVersionExperimentId">The opaque resource ID of the experiment.</param>
    /// <param name="request">The attributes to change.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the updated App Store Version Experiments resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/patch-v2-appstoreversionexperiments-_id_"/>
    public async Task<ResourceResponse<AppStoreVersionExperimentV2>> UpdateAppStoreVersionExperimentAsync(
        string appStoreVersionExperimentId,
        AppStoreVersionExperimentV2UpdateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<AppStoreVersionExperimentV2>>(
                path: $"/v2/appStoreVersionExperiments/{appStoreVersionExperimentId}",
                method: HttpMethod.Patch,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Deletes a product page experiment that hasn't started.
    /// </summary>
    /// <param name="appStoreVersionExperimentId">The opaque resource ID of the experiment.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task that completes once the App Store Connect API accepts the deletion.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/delete-v2-appstoreversionexperiments-_id_"/>
    public async Task DeleteAppStoreVersionExperimentAsync(
        string appStoreVersionExperimentId,
        CancellationToken cancellationToken = default)
    {
        await MakeRequestAsync<object>(
                path: $"/v2/appStoreVersionExperiments/{appStoreVersionExperimentId}",
                method: HttpMethod.Delete,
                queryParameters: null,
                body: null,
                parseResponse: false,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the treatments of a product page experiment.
    /// </summary>
    /// <param name="appStoreVersionExperimentId">The opaque resource ID of the experiment.</param>
    /// <param name="query">Optional query parameters such as fields, includes, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a list of App Store Version Experiment Treatments resources.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v2-appstoreversionexperiments-_id_-appstoreversionexperimenttreatments"/>
    public async Task<ResourceListResponse<AppStoreVersionExperimentTreatment>> ListTreatmentsForAppStoreVersionExperimentAsync(
        string appStoreVersionExperimentId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<AppStoreVersionExperimentTreatment>>(
                path: $"/v2/appStoreVersionExperiments/{appStoreVersionExperimentId}/appStoreVersionExperimentTreatments",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the IDs of the treatments of a product page experiment.
    /// </summary>
    /// <param name="appStoreVersionExperimentId">The opaque resource ID of the experiment.</param>
    /// <param name="query">Optional query parameters such as a paging limit.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource IDs of the treatments.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v2-appstoreversionexperiments-_id_-relationships-appstoreversionexperimenttreatments"/>
    public async Task<ResourceListResponse<ResourceIdentifier>> ListTreatmentIdsForAppStoreVersionExperimentAsync(
        string appStoreVersionExperimentId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<ResourceIdentifier>>(
                path: $"/v2/appStoreVersionExperiments/{appStoreVersionExperimentId}/relationships/appStoreVersionExperimentTreatments",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Adds a treatment to a product page experiment, which can have up to three.
    /// </summary>
    /// <param name="request">The treatment to create, and the experiment it belongs to.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the App Store Version Experiment Treatments resource you created.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/post-v1-appstoreversionexperimenttreatments"/>
    public async Task<ResourceResponse<AppStoreVersionExperimentTreatment>> CreateAppStoreVersionExperimentTreatmentAsync(
        AppStoreVersionExperimentTreatmentCreateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<AppStoreVersionExperimentTreatment>>(
                path: "/v1/appStoreVersionExperimentTreatments",
                method: HttpMethod.Post,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads one treatment of a product page experiment.
    /// </summary>
    /// <param name="appStoreVersionExperimentTreatmentId">The opaque resource ID of the treatment.</param>
    /// <param name="query">Optional query parameters such as fields, includes, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the App Store Version Experiment Treatments resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-appstoreversionexperimenttreatments-_id_"/>
    public async Task<ResourceResponse<AppStoreVersionExperimentTreatment>> GetAppStoreVersionExperimentTreatmentAsync(
        string appStoreVersionExperimentTreatmentId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<AppStoreVersionExperimentTreatment>>(
                path: $"/v1/appStoreVersionExperimentTreatments/{appStoreVersionExperimentTreatmentId}",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Renames a treatment, or changes its app icon, before the experiment starts.
    /// </summary>
    /// <param name="appStoreVersionExperimentTreatmentId">The opaque resource ID of the treatment.</param>
    /// <param name="request">The attributes to change.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the updated App Store Version Experiment Treatments resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/patch-v1-appstoreversionexperimenttreatments-_id_"/>
    public async Task<ResourceResponse<AppStoreVersionExperimentTreatment>> UpdateAppStoreVersionExperimentTreatmentAsync(
        string appStoreVersionExperimentTreatmentId,
        AppStoreVersionExperimentTreatmentUpdateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<AppStoreVersionExperimentTreatment>>(
                path: $"/v1/appStoreVersionExperimentTreatments/{appStoreVersionExperimentTreatmentId}",
                method: HttpMethod.Patch,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Removes a treatment from a product page experiment, before the experiment starts.
    /// </summary>
    /// <param name="appStoreVersionExperimentTreatmentId">The opaque resource ID of the treatment.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task that completes once the App Store Connect API accepts the deletion.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/delete-v1-appstoreversionexperimenttreatments-_id_"/>
    public async Task DeleteAppStoreVersionExperimentTreatmentAsync(
        string appStoreVersionExperimentTreatmentId,
        CancellationToken cancellationToken = default)
    {
        await MakeRequestAsync<object>(
                path: $"/v1/appStoreVersionExperimentTreatments/{appStoreVersionExperimentTreatmentId}",
                method: HttpMethod.Delete,
                queryParameters: null,
                body: null,
                parseResponse: false,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the localizations of a treatment, one for each language that the experiment tests.
    /// Filter by <c>locale</c> to find one.
    /// </summary>
    /// <param name="appStoreVersionExperimentTreatmentId">The opaque resource ID of the treatment.</param>
    /// <param name="query">Optional query parameters such as filters, fields, includes, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a list of App Store Version Experiment Treatment Localizations resources.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-appstoreversionexperimenttreatments-_id_-appstoreversionexperimenttreatmentlocalizations"/>
    public async Task<ResourceListResponse<AppStoreVersionExperimentTreatmentLocalization>> ListLocalizationsForAppStoreVersionExperimentTreatmentAsync(
        string appStoreVersionExperimentTreatmentId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<AppStoreVersionExperimentTreatmentLocalization>>(
                path: $"/v1/appStoreVersionExperimentTreatments/{appStoreVersionExperimentTreatmentId}/appStoreVersionExperimentTreatmentLocalizations",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the IDs of the localizations of a treatment.
    /// </summary>
    /// <param name="appStoreVersionExperimentTreatmentId">The opaque resource ID of the treatment.</param>
    /// <param name="query">Optional query parameters such as a paging limit.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource IDs of the localizations.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-appstoreversionexperimenttreatments-_id_-relationships-appstoreversionexperimenttreatmentlocalizations"/>
    public async Task<ResourceListResponse<ResourceIdentifier>> ListLocalizationIdsForAppStoreVersionExperimentTreatmentAsync(
        string appStoreVersionExperimentTreatmentId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<ResourceIdentifier>>(
                path: $"/v1/appStoreVersionExperimentTreatments/{appStoreVersionExperimentTreatmentId}/relationships/appStoreVersionExperimentTreatmentLocalizations",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Adds a language to a treatment.
    /// </summary>
    /// <remarks>
    /// Apple doesn't document it, but the new localization has been seen starting with the
    /// screenshots and app previews of the product page. Read them with
    /// <see cref="ListPlacementsForAppStoreVersionExperimentTreatmentLocalizationAsync"/> before
    /// you add your own.
    /// </remarks>
    /// <param name="request">The localization to create, and the treatment it belongs to.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the App Store Version Experiment Treatment Localizations resource you created.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/post-v1-appstoreversionexperimenttreatmentlocalizations"/>
    public async Task<ResourceResponse<AppStoreVersionExperimentTreatmentLocalization>> CreateAppStoreVersionExperimentTreatmentLocalizationAsync(
        AppStoreVersionExperimentTreatmentLocalizationCreateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<AppStoreVersionExperimentTreatmentLocalization>>(
                path: "/v1/appStoreVersionExperimentTreatmentLocalizations",
                method: HttpMethod.Post,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads a treatment in one language.
    /// </summary>
    /// <param name="appStoreVersionExperimentTreatmentLocalizationId">The opaque resource ID of the localization.</param>
    /// <param name="query">Optional query parameters such as fields, includes, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the App Store Version Experiment Treatment Localizations resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-appstoreversionexperimenttreatmentlocalizations-_id_"/>
    public async Task<ResourceResponse<AppStoreVersionExperimentTreatmentLocalization>> GetAppStoreVersionExperimentTreatmentLocalizationAsync(
        string appStoreVersionExperimentTreatmentLocalizationId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<AppStoreVersionExperimentTreatmentLocalization>>(
                path: $"/v1/appStoreVersionExperimentTreatmentLocalizations/{appStoreVersionExperimentTreatmentLocalizationId}",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Removes a language from a treatment, before the experiment starts.
    /// </summary>
    /// <param name="appStoreVersionExperimentTreatmentLocalizationId">The opaque resource ID of the localization.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task that completes once the App Store Connect API accepts the deletion.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/delete-v1-appstoreversionexperimenttreatmentlocalizations-_id_"/>
    public async Task DeleteAppStoreVersionExperimentTreatmentLocalizationAsync(
        string appStoreVersionExperimentTreatmentLocalizationId,
        CancellationToken cancellationToken = default)
    {
        await MakeRequestAsync<object>(
                path: $"/v1/appStoreVersionExperimentTreatmentLocalizations/{appStoreVersionExperimentTreatmentLocalizationId}",
                method: HttpMethod.Delete,
                queryParameters: null,
                body: null,
                parseResponse: false,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Applies a treatment of an experiment to the product page of an App Store version. You can't
    /// undo this.
    /// </summary>
    /// <remarks>
    /// The screenshots and app previews of the treatment replace the ones of the version. For a
    /// version that is on the App Store, everyone sees them from then on. Its app icon isn't
    /// applied, so make that the default icon in the next version of the app.
    /// <para>
    /// If the experiment is still running, this stops it for good. App Store Connect Help says you
    /// can apply only one treatment of each experiment.
    /// </para>
    /// </remarks>
    /// <param name="request">The treatment to apply, and the App Store version to apply it to.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the App Store Version Promotions resource you created.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/post-v1-appstoreversionpromotions"/>
    public async Task<ResourceResponse<AppStoreVersionPromotion>> CreateAppStoreVersionPromotionAsync(
        AppStoreVersionPromotionCreateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<AppStoreVersionPromotion>>(
                path: "/v1/appStoreVersionPromotions",
                method: HttpMethod.Post,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }
}
