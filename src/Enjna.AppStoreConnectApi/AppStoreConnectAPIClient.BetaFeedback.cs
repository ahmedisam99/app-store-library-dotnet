using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Enjna.AppStoreConnectApi.Models;

namespace Enjna.AppStoreConnectApi;

public partial class AppStoreConnectAPIClient
{
    /// <summary>
    /// Lists the crashes that testers of an app sent feedback about in TestFlight. Read the log of
    /// one with <see cref="GetCrashLogForBetaFeedbackCrashSubmissionAsync"/>.
    /// </summary>
    /// <remarks>
    /// This is personal data about a tester: it can have their email address, what they wrote and
    /// details of their device. With <c>tester</c> in the <c>include</c>, their name comes along
    /// too.
    /// </remarks>
    /// <param name="appId">The opaque resource ID of the app.</param>
    /// <param name="query">Optional query parameters such as filters, fields, includes, sorting, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a list of Beta Feedback Crash Submissions resources.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-apps-_id_-betafeedbackcrashsubmissions"/>
    public async Task<ResourceListResponse<BetaFeedbackCrashSubmission>> ListBetaFeedbackCrashSubmissionsForAppAsync(
        string appId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<BetaFeedbackCrashSubmission>>(
                path: $"/v1/apps/{appId}/betaFeedbackCrashSubmissions",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the IDs of the crash feedback of an app.
    /// </summary>
    /// <param name="appId">The opaque resource ID of the app.</param>
    /// <param name="query">Optional query parameters such as a paging limit.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource IDs of the crash feedback.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-apps-_id_-relationships-betafeedbackcrashsubmissions"/>
    public async Task<ResourceListResponse<ResourceIdentifier>> ListBetaFeedbackCrashSubmissionIdsForAppAsync(
        string appId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<ResourceIdentifier>>(
                path: $"/v1/apps/{appId}/relationships/betaFeedbackCrashSubmissions",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads what a tester sent about a single crash.
    /// </summary>
    /// <remarks>
    /// This is personal data about a tester: it can have their email address, what they wrote and
    /// details of their device.
    /// </remarks>
    /// <param name="betaFeedbackCrashSubmissionId">The opaque resource ID of the crash feedback.</param>
    /// <param name="query">Optional query parameters such as fields and includes.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a single Beta Feedback Crash Submissions resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-betafeedbackcrashsubmissions-_id_"/>
    public async Task<ResourceResponse<BetaFeedbackCrashSubmission>> GetBetaFeedbackCrashSubmissionAsync(
        string betaFeedbackCrashSubmissionId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<BetaFeedbackCrashSubmission>>(
                path: $"/v1/betaFeedbackCrashSubmissions/{betaFeedbackCrashSubmissionId}",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Deletes the feedback a tester sent about a crash.
    /// </summary>
    /// <remarks>
    /// No endpoint brings it back, so save the comment and the crash log first if you need them.
    /// The tester stays in TestFlight. Apple doesn't say whether the log can still be read by its
    /// own ID.
    /// </remarks>
    /// <param name="betaFeedbackCrashSubmissionId">The opaque resource ID of the crash feedback.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task that completes once the App Store Connect API accepts the deletion.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/delete-v1-betafeedbackcrashsubmissions-_id_"/>
    public async Task DeleteBetaFeedbackCrashSubmissionAsync(
        string betaFeedbackCrashSubmissionId,
        CancellationToken cancellationToken = default)
    {
        await MakeRequestAsync<object>(
                path: $"/v1/betaFeedbackCrashSubmissions/{betaFeedbackCrashSubmissionId}",
                method: HttpMethod.Delete,
                queryParameters: null,
                body: null,
                parseResponse: false,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads the crash log that came with a tester's feedback.
    /// </summary>
    /// <remarks>
    /// The log describes a real person's device, so treat it as personal data. App Store Connect
    /// Help says that crash reports can be downloaded for 120 days.
    /// </remarks>
    /// <param name="betaFeedbackCrashSubmissionId">The opaque resource ID of the crash feedback.</param>
    /// <param name="query">Optional query parameters such as fields.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a single Beta Crash Logs resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-betafeedbackcrashsubmissions-_id_-crashlog"/>
    public async Task<ResourceResponse<BetaCrashLog>> GetCrashLogForBetaFeedbackCrashSubmissionAsync(
        string betaFeedbackCrashSubmissionId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<BetaCrashLog>>(
                path: $"/v1/betaFeedbackCrashSubmissions/{betaFeedbackCrashSubmissionId}/crashLog",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads the ID of the crash log that came with a tester's feedback.
    /// </summary>
    /// <param name="betaFeedbackCrashSubmissionId">The opaque resource ID of the crash feedback.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource ID of the crash log.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-betafeedbackcrashsubmissions-_id_-relationships-crashlog"/>
    public async Task<ResourceResponse<ResourceIdentifier>> GetCrashLogIdForBetaFeedbackCrashSubmissionAsync(
        string betaFeedbackCrashSubmissionId,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<ResourceIdentifier>>(
                path: $"/v1/betaFeedbackCrashSubmissions/{betaFeedbackCrashSubmissionId}/relationships/crashLog",
                method: HttpMethod.Get,
                queryParameters: null,
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads a single crash log by its own ID.
    /// </summary>
    /// <remarks>
    /// The log describes a real person's device, so treat it as personal data.
    /// </remarks>
    /// <param name="betaCrashLogId">The opaque resource ID of the crash log.</param>
    /// <param name="query">Optional query parameters such as fields.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a single Beta Crash Logs resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-betacrashlogs-_id_"/>
    public async Task<ResourceResponse<BetaCrashLog>> GetBetaCrashLogAsync(
        string betaCrashLogId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<BetaCrashLog>>(
                path: $"/v1/betaCrashLogs/{betaCrashLogId}",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the screenshots and comments that testers of an app sent from TestFlight.
    /// </summary>
    /// <remarks>
    /// This is personal data about a tester: it can have their email address, what they wrote and
    /// details of their device. A screenshot shows whatever was on their screen. With <c>tester</c>
    /// in the <c>include</c>, their name comes along too.
    /// </remarks>
    /// <param name="appId">The opaque resource ID of the app.</param>
    /// <param name="query">Optional query parameters such as filters, fields, includes, sorting, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a list of Beta Feedback Screenshot Submissions resources.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-apps-_id_-betafeedbackscreenshotsubmissions"/>
    public async Task<ResourceListResponse<BetaFeedbackScreenshotSubmission>> ListBetaFeedbackScreenshotSubmissionsForAppAsync(
        string appId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<BetaFeedbackScreenshotSubmission>>(
                path: $"/v1/apps/{appId}/betaFeedbackScreenshotSubmissions",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the IDs of the screenshot feedback of an app.
    /// </summary>
    /// <param name="appId">The opaque resource ID of the app.</param>
    /// <param name="query">Optional query parameters such as a paging limit.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource IDs of the screenshot feedback.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-apps-_id_-relationships-betafeedbackscreenshotsubmissions"/>
    public async Task<ResourceListResponse<ResourceIdentifier>> ListBetaFeedbackScreenshotSubmissionIdsForAppAsync(
        string appId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<ResourceIdentifier>>(
                path: $"/v1/apps/{appId}/relationships/betaFeedbackScreenshotSubmissions",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads the screenshots and the comment of a single piece of feedback.
    /// </summary>
    /// <remarks>
    /// This is personal data about a tester: it can have their email address, what they wrote and
    /// details of their device. A screenshot shows whatever was on their screen.
    /// </remarks>
    /// <param name="betaFeedbackScreenshotSubmissionId">The opaque resource ID of the screenshot feedback.</param>
    /// <param name="query">Optional query parameters such as fields and includes.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a single Beta Feedback Screenshot Submissions resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-betafeedbackscreenshotsubmissions-_id_"/>
    public async Task<ResourceResponse<BetaFeedbackScreenshotSubmission>> GetBetaFeedbackScreenshotSubmissionAsync(
        string betaFeedbackScreenshotSubmissionId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<BetaFeedbackScreenshotSubmission>>(
                path: $"/v1/betaFeedbackScreenshotSubmissions/{betaFeedbackScreenshotSubmissionId}",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Deletes the screenshots and the comment a tester sent.
    /// </summary>
    /// <remarks>
    /// No endpoint brings them back, so save the comment and the images first if you need them. The
    /// tester stays in TestFlight.
    /// </remarks>
    /// <param name="betaFeedbackScreenshotSubmissionId">The opaque resource ID of the screenshot feedback.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task that completes once the App Store Connect API accepts the deletion.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/delete-v1-betafeedbackscreenshotsubmissions-_id_"/>
    public async Task DeleteBetaFeedbackScreenshotSubmissionAsync(
        string betaFeedbackScreenshotSubmissionId,
        CancellationToken cancellationToken = default)
    {
        await MakeRequestAsync<object>(
                path: $"/v1/betaFeedbackScreenshotSubmissions/{betaFeedbackScreenshotSubmissionId}",
                method: HttpMethod.Delete,
                queryParameters: null,
                body: null,
                parseResponse: false,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }
}
