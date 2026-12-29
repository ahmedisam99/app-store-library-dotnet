using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Enjna.AppStoreConnectApi.Models;

namespace Enjna.AppStoreConnectApi;

public partial class AppStoreConnectAPIClient
{
    /// <summary>
    /// Lists the invitations to join your team that nobody has accepted yet.
    /// </summary>
    /// <remarks>
    /// This is personal data: it has the name and the email address of a person.
    /// </remarks>
    /// <param name="query">Optional query parameters such as filters, fields, includes, sorting, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a list of User Invitations resources.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-userinvitations"/>
    public async Task<ResourceListResponse<UserInvitation>> ListUserInvitationsAsync(
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<UserInvitation>>(
                path: "/v1/userInvitations",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Invites a person to join your team. Apple sends them an email right away.
    /// </summary>
    /// <remarks>
    /// The invitation expires after three days. When the person accepts it, the invitation is gone
    /// and they are a user. To change one or send it again, cancel it with
    /// <see cref="DeleteUserInvitationAsync"/> first.
    /// </remarks>
    /// <param name="request">Who to invite, and what they will see and be able to do.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the User Invitations resource you created.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/post-v1-userinvitations"/>
    public async Task<ResourceResponse<UserInvitation>> CreateUserInvitationAsync(
        UserInvitationCreateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<UserInvitation>>(
                path: "/v1/userInvitations",
                method: HttpMethod.Post,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads a single invitation to join your team.
    /// </summary>
    /// <remarks>
    /// This is personal data: it has the name and the email address of a person.
    /// </remarks>
    /// <param name="userInvitationId">The opaque resource ID of the invitation.</param>
    /// <param name="query">Optional query parameters such as fields, includes, and the limits on included resources.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a single User Invitations resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-userinvitations-_id_"/>
    public async Task<ResourceResponse<UserInvitation>> GetUserInvitationAsync(
        string userInvitationId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<UserInvitation>>(
                path: $"/v1/userInvitations/{userInvitationId}",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Cancels an invitation that the person hasn't accepted yet, so they can't join your team with
    /// it.
    /// </summary>
    /// <remarks>
    /// You can't undo this, but you can invite them again. Apple doesn't say whether the person
    /// hears about it. Someone who already accepted is a user, so remove them with
    /// <see cref="DeleteUserAsync"/>.
    /// </remarks>
    /// <param name="userInvitationId">The opaque resource ID of the invitation.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task that completes once the App Store Connect API accepts the deletion.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/delete-v1-userinvitations-_id_"/>
    public async Task DeleteUserInvitationAsync(
        string userInvitationId,
        CancellationToken cancellationToken = default)
    {
        await MakeRequestAsync<object>(
                path: $"/v1/userInvitations/{userInvitationId}",
                method: HttpMethod.Delete,
                queryParameters: null,
                body: null,
                parseResponse: false,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the apps that an invited person will see.
    /// </summary>
    /// <param name="userInvitationId">The opaque resource ID of the invitation.</param>
    /// <param name="query">Optional query parameters such as fields and a paging limit.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a list of Apps resources.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-userinvitations-_id_-visibleapps"/>
    public async Task<ResourceListResponse<App>> ListVisibleAppsForUserInvitationAsync(
        string userInvitationId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<App>>(
                path: $"/v1/userInvitations/{userInvitationId}/visibleApps",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the IDs of the apps that an invited person will see.
    /// </summary>
    /// <param name="userInvitationId">The opaque resource ID of the invitation.</param>
    /// <param name="query">Optional query parameters such as a paging limit.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource IDs of the apps.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-userinvitations-_id_-relationships-visibleapps"/>
    public async Task<ResourceListResponse<ResourceIdentifier>> ListVisibleAppIdsForUserInvitationAsync(
        string userInvitationId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<ResourceIdentifier>>(
                path: $"/v1/userInvitations/{userInvitationId}/relationships/visibleApps",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }
}
