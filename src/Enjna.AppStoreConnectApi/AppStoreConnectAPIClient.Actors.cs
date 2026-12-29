using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Enjna.AppStoreConnectApi.Models;

namespace Enjna.AppStoreConnectApi;

public partial class AppStoreConnectAPIClient
{
    /// <summary>
    /// Lists who did something in App Store Connect, such as submit an app for review.
    /// </summary>
    /// <remarks>
    /// The name and the email address of a person are personal data.
    /// </remarks>
    /// <param name="actorIds">The opaque resource IDs of the actors, which other resources have in their relationships. At least one actor ID is required.</param>
    /// <param name="query">Optional query parameters such as fields and a paging limit.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a list of Actors resources.</returns>
    /// <exception cref="ArgumentNullException">Thrown when the actor IDs are <c>null</c>.</exception>
    /// <exception cref="ArgumentException">Thrown when the actor IDs are empty, one of them is <c>null</c> or blank, or the query filters by other actors.</exception>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-actors"/>
    public async Task<ResourceListResponse<Actor>> ListActorsAsync(
        string[] actorIds,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(actorIds);

        if (actorIds.Length == 0)
        {
            throw new ArgumentException("At least one actor ID is required.", nameof(actorIds));
        }

        foreach (var actorId in actorIds)
        {
            if (string.IsNullOrWhiteSpace(actorId))
            {
                throw new ArgumentException("An actor ID is null or blank.", nameof(actorIds));
            }
        }

        var queryParameters = query?.ToQueryParameters() ?? new Dictionary<string, string[]>(StringComparer.Ordinal);
        SetRequiredFilter(queryParameters, "filter[id]", actorIds, nameof(query));

        return await MakeRequestAsync<ResourceListResponse<Actor>>(
                path: "/v1/actors",
                method: HttpMethod.Get,
                queryParameters: queryParameters,
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads who did something in App Store Connect, such as submit an app for review.
    /// </summary>
    /// <remarks>
    /// The name and the email address of a person are personal data.
    /// </remarks>
    /// <param name="actorId">The opaque resource ID of the actor, which another resource has in its relationships.</param>
    /// <param name="query">Optional query parameters such as fields.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a single Actors resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-actors-_id_"/>
    public async Task<ResourceResponse<Actor>> GetActorAsync(
        string actorId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<Actor>>(
                path: $"/v1/actors/{actorId}",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }
}
