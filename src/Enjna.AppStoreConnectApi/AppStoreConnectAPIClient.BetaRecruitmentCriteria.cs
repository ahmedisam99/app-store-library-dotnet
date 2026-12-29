using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Enjna.AppStoreConnectApi.Models;

namespace Enjna.AppStoreConnectApi;

public partial class AppStoreConnectAPIClient
{
    /// <summary>
    /// Reads which devices and versions of the operating system the public link of a beta group
    /// accepts.
    /// </summary>
    /// <param name="betaGroupId">The opaque resource ID of the beta group.</param>
    /// <param name="query">Optional query parameters such as fields.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a single Beta Recruitment Criteria resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-betagroups-_id_-betarecruitmentcriteria"/>
    public async Task<ResourceResponse<BetaRecruitmentCriterion>> GetBetaRecruitmentCriterionForBetaGroupAsync(
        string betaGroupId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<BetaRecruitmentCriterion>>(
                path: $"/v1/betaGroups/{betaGroupId}/betaRecruitmentCriteria",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads the ID of the recruitment criteria of a beta group.
    /// </summary>
    /// <param name="betaGroupId">The opaque resource ID of the beta group.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource ID of the recruitment criteria.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-betagroups-_id_-relationships-betarecruitmentcriteria"/>
    public async Task<ResourceResponse<ResourceIdentifier>> GetBetaRecruitmentCriterionIdForBetaGroupAsync(
        string betaGroupId,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<ResourceIdentifier>>(
                path: $"/v1/betaGroups/{betaGroupId}/relationships/betaRecruitmentCriteria",
                method: HttpMethod.Get,
                queryParameters: null,
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the devices, and the versions of their operating systems, that recruitment criteria
    /// can name.
    /// </summary>
    /// <param name="query">Optional query parameters such as fields and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a list of Beta Recruitment Criterion Options resources.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-betarecruitmentcriterionoptions"/>
    public async Task<ResourceListResponse<BetaRecruitmentCriterionOption>> ListBetaRecruitmentCriterionOptionsAsync(
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<BetaRecruitmentCriterionOption>>(
                path: "/v1/betaRecruitmentCriterionOptions",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Limits the public link of a beta group to people with certain devices and versions of the
    /// operating system.
    /// </summary>
    /// <remarks>
    /// If the group already has a public link, the people you shared it with need a device that
    /// matches from now on. Apple doesn't say what happens to testers who joined before. Check with
    /// <see cref="GetCompatibleBuildCheckForBetaGroupAsync"/> that the group has a build for them.
    /// The criteria decide who can join, and not which device a tester uses after that.
    /// </remarks>
    /// <param name="request">The criteria to create, with their beta group.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the Beta Recruitment Criteria resource you created.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/post-v1-betarecruitmentcriteria"/>
    public async Task<ResourceResponse<BetaRecruitmentCriterion>> CreateBetaRecruitmentCriterionAsync(
        BetaRecruitmentCriterionCreateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<BetaRecruitmentCriterion>>(
                path: "/v1/betaRecruitmentCriteria",
                method: HttpMethod.Post,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Changes which devices and versions of the operating system the public link of a beta group
    /// accepts.
    /// </summary>
    /// <remarks>
    /// This changes who can join through a link that you already shared. Apple doesn't say what
    /// happens to testers who joined before, or to a filter you leave out, so send every filter you
    /// want to keep.
    /// </remarks>
    /// <param name="betaRecruitmentCriterionId">The opaque resource ID of the recruitment criteria.</param>
    /// <param name="request">The new criteria.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the updated Beta Recruitment Criteria resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/patch-v1-betarecruitmentcriteria-_id_"/>
    public async Task<ResourceResponse<BetaRecruitmentCriterion>> UpdateBetaRecruitmentCriterionAsync(
        string betaRecruitmentCriterionId,
        BetaRecruitmentCriterionUpdateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<BetaRecruitmentCriterion>>(
                path: $"/v1/betaRecruitmentCriteria/{betaRecruitmentCriterionId}",
                method: HttpMethod.Patch,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Removes the criteria from the public link of a beta group.
    /// </summary>
    /// <remarks>
    /// Apple doesn't say that this turns the link off, and App Store Connect Help describes a link
    /// without criteria as open to anyone. So expect that everyone who has the link can join, up to
    /// the tester limit of the group. To close it, set
    /// <see cref="BetaGroupUpdateRequestDataAttributes.PublicLinkEnabled"/> to <c>false</c> with
    /// <see cref="UpdateBetaGroupAsync"/> first.
    /// </remarks>
    /// <param name="betaRecruitmentCriterionId">The opaque resource ID of the recruitment criteria.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task that completes once the App Store Connect API accepts the deletion.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/delete-v1-betarecruitmentcriteria-_id_"/>
    public async Task DeleteBetaRecruitmentCriterionAsync(
        string betaRecruitmentCriterionId,
        CancellationToken cancellationToken = default)
    {
        await MakeRequestAsync<object>(
                path: $"/v1/betaRecruitmentCriteria/{betaRecruitmentCriterionId}",
                method: HttpMethod.Delete,
                queryParameters: null,
                body: null,
                parseResponse: false,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Checks whether a beta group has a build that works for the people its recruitment criteria
    /// accept.
    /// </summary>
    /// <param name="betaGroupId">The opaque resource ID of the beta group.</param>
    /// <param name="query">Optional query parameters such as fields.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a single Beta Recruitment Criterion Compatible Build Checks resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-betagroups-_id_-betarecruitmentcriterioncompatiblebuildcheck"/>
    public async Task<ResourceResponse<BetaRecruitmentCriterionCompatibleBuildCheck>> GetCompatibleBuildCheckForBetaGroupAsync(
        string betaGroupId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<BetaRecruitmentCriterionCompatibleBuildCheck>>(
                path: $"/v1/betaGroups/{betaGroupId}/betaRecruitmentCriterionCompatibleBuildCheck",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads the ID of the compatible build check of a beta group.
    /// </summary>
    /// <param name="betaGroupId">The opaque resource ID of the beta group.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource ID of the compatible build check.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-betagroups-_id_-relationships-betarecruitmentcriterioncompatiblebuildcheck"/>
    public async Task<ResourceResponse<ResourceIdentifier>> GetCompatibleBuildCheckIdForBetaGroupAsync(
        string betaGroupId,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<ResourceIdentifier>>(
                path: $"/v1/betaGroups/{betaGroupId}/relationships/betaRecruitmentCriterionCompatibleBuildCheck",
                method: HttpMethod.Get,
                queryParameters: null,
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }
}
