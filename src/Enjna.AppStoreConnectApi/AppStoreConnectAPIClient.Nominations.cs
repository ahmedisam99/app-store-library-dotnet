using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Enjna.AppStoreConnectApi.Models;
using Enjna.AppStoreConnectApi.Models.Enums;

namespace Enjna.AppStoreConnectApi;

public partial class AppStoreConnectAPIClient
{
    /// <summary>
    /// Lists the nominations of your team, for all its apps. Add <c>filter[relatedApps]</c> to the
    /// query for those of one app.
    /// </summary>
    /// <param name="states">The states of the nominations to list. At least one is required.</param>
    /// <param name="query">Optional query parameters such as filters, fields, includes, sorting, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a list of Nominations resources.</returns>
    /// <exception cref="ArgumentNullException">Thrown when the states are <c>null</c>.</exception>
    /// <exception cref="ArgumentException">Thrown when the states are empty, one of them isn't a state this library recognizes, or the query filters by other states.</exception>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-nominations"/>
    public async Task<ResourceListResponse<Nomination>> ListNominationsAsync(
        NominationState[] states,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(states);

        if (states.Length == 0)
        {
            throw new ArgumentException("At least one state is required.", nameof(states));
        }

        var queryParameters = query?.ToQueryParameters() ?? new Dictionary<string, string[]>(StringComparer.Ordinal);
        SetRequiredFilter(queryParameters, "filter[state]", states.Select(state => ToQueryValue(state, nameof(states))).ToArray(), nameof(query));

        return await MakeRequestAsync<ResourceListResponse<Nomination>>(
                path: "/v1/nominations",
                method: HttpMethod.Get,
                queryParameters: queryParameters,
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Tells the App Store editors about news, so they consider featuring your app, or saves that
    /// as a draft.
    /// </summary>
    /// <remarks>
    /// <see cref="NominationCreateRequestDataAttributes.Submitted"/> decides whether Apple gets it
    /// now. You can still change a submitted nomination, but not its type or its apps.
    /// </remarks>
    /// <param name="request">The nomination to create, with the apps it is about.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the Nominations resource you created.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/post-v1-nominations"/>
    public async Task<ResourceResponse<Nomination>> CreateNominationAsync(
        NominationCreateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<Nomination>>(
                path: "/v1/nominations",
                method: HttpMethod.Post,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads a single nomination.
    /// </summary>
    /// <param name="nominationId">The opaque resource ID of the nomination.</param>
    /// <param name="query">Optional query parameters such as fields, includes, and the limits on included resources.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a single Nominations resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-nominations-_id_"/>
    public async Task<ResourceResponse<Nomination>> GetNominationAsync(
        string nominationId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<Nomination>>(
                path: $"/v1/nominations/{nominationId}",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Changes a nomination, sends a draft to the App Store editors, or archives it.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Archiving is for good. You can't change or restore an archived nomination.
    /// </para>
    /// <para>
    /// Apple documents no way to withdraw a submitted nomination through the API. On the App Store
    /// Connect website, saving it as a draft moves it back to the drafts. Apple doesn't say whether
    /// the editors stop considering one that you archive.
    /// </para>
    /// </remarks>
    /// <param name="nominationId">The opaque resource ID of the nomination.</param>
    /// <param name="request">The changes to apply.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the updated Nominations resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/patch-v1-nominations-_id_"/>
    public async Task<ResourceResponse<Nomination>> UpdateNominationAsync(
        string nominationId,
        NominationUpdateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<Nomination>>(
                path: $"/v1/nominations/{nominationId}",
                method: HttpMethod.Patch,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Deletes a nomination. You can't undo this.
    /// </summary>
    /// <remarks>
    /// App Store Connect Help says you have to archive a submitted nomination before you can delete
    /// it.
    /// </remarks>
    /// <param name="nominationId">The opaque resource ID of the nomination.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task that completes once the App Store Connect API accepts the deletion.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/delete-v1-nominations-_id_"/>
    public async Task DeleteNominationAsync(
        string nominationId,
        CancellationToken cancellationToken = default)
    {
        await MakeRequestAsync<object>(
                path: $"/v1/nominations/{nominationId}",
                method: HttpMethod.Delete,
                queryParameters: null,
                body: null,
                parseResponse: false,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }
}
