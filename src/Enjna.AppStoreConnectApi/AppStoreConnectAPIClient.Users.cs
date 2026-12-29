using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Enjna.AppStoreConnectApi.Models;
using Enjna.AppStoreConnectApi.Models.Enums;

namespace Enjna.AppStoreConnectApi;

public partial class AppStoreConnectAPIClient
{
    /// <summary>
    /// Lists the people on your App Store Connect team.
    /// </summary>
    /// <remarks>
    /// This is personal data: it has the name and the Apple Account of a person.
    /// </remarks>
    /// <param name="query">Optional query parameters such as filters, fields, includes, sorting, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a list of Users resources.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-users"/>
    public async Task<ResourceListResponse<User>> ListUsersAsync(
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<User>>(
                path: "/v1/users",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads a single person on your team.
    /// </summary>
    /// <remarks>
    /// This is personal data: it has the name and the Apple Account of a person.
    /// </remarks>
    /// <param name="userId">The opaque resource ID of the user, and not their Apple Account.</param>
    /// <param name="query">Optional query parameters such as fields, includes, and the limits on included resources.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a single Users resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-users-_id_"/>
    public async Task<ResourceResponse<User>> GetUserAsync(
        string userId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<User>>(
                path: $"/v1/users/{userId}",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Changes the roles of a person on your team, the apps they see, or whether they can use
    /// certificates, identifiers and profiles.
    /// </summary>
    /// <remarks>
    /// <para>
    /// The roles and the apps you send replace the ones the person has, and everything you leave
    /// out of a list is gone. The person can then no longer do what only that role allowed. To undo
    /// a change, send the old values, so read them first.
    /// </para>
    /// <para>
    /// Someone can have a role that this version doesn't know, such as the deprecated access to
    /// reports. It reads as <see cref="UserRole._Unmapped"/>, and sending that throws. A list
    /// without it takes that role away, and <c>null</c> asks Apple to clear all roles. So leave
    /// <see cref="UserUpdateRequestDataAttributes.Roles"/> unassigned to keep them, and change the
    /// roles of such a person in App Store Connect.
    /// </para>
    /// <para>
    /// To change only the apps, use <see cref="AddVisibleAppsToUserAsync"/>,
    /// <see cref="RemoveVisibleAppsFromUserAsync"/> or
    /// <see cref="ReplaceVisibleAppsForUserAsync"/>.
    /// </para>
    /// </remarks>
    /// <param name="userId">The opaque resource ID of the user, and not their Apple Account.</param>
    /// <param name="request">The changes to apply.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the updated Users resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/patch-v1-users-_id_"/>
    public async Task<ResourceResponse<User>> UpdateUserAsync(
        string userId,
        UserUpdateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<User>>(
                path: $"/v1/users/{userId}",
                method: HttpMethod.Patch,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Removes a person from your team. You can't undo this, only invite them again.
    /// </summary>
    /// <remarks>
    /// <para>
    /// They can no longer open App Store Connect, or use what your organization's membership gives
    /// them on Apple's website. Apple's help says that this can take up to 10 minutes.
    /// </para>
    /// <para>
    /// Apple doesn't say what happens to their individual API key, or to the development
    /// certificates they made. Look after those yourself.
    /// </para>
    /// </remarks>
    /// <param name="userId">The opaque resource ID of the user, and not their Apple Account.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task that completes once the App Store Connect API accepts the deletion.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/delete-v1-users-_id_"/>
    public async Task DeleteUserAsync(
        string userId,
        CancellationToken cancellationToken = default)
    {
        await MakeRequestAsync<object>(
                path: $"/v1/users/{userId}",
                method: HttpMethod.Delete,
                queryParameters: null,
                body: null,
                parseResponse: false,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the apps that a person on your team sees.
    /// </summary>
    /// <param name="userId">The opaque resource ID of the user, and not their Apple Account.</param>
    /// <param name="query">Optional query parameters such as fields and a paging limit.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a list of Apps resources.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-users-_id_-visibleapps"/>
    public async Task<ResourceListResponse<App>> ListVisibleAppsForUserAsync(
        string userId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<App>>(
                path: $"/v1/users/{userId}/visibleApps",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the IDs of the apps that a person on your team sees.
    /// </summary>
    /// <param name="userId">The opaque resource ID of the user, and not their Apple Account.</param>
    /// <param name="query">Optional query parameters such as a paging limit.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource IDs of the apps.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-users-_id_-relationships-visibleapps"/>
    public async Task<ResourceListResponse<ResourceIdentifier>> ListVisibleAppIdsForUserAsync(
        string userId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<ResourceIdentifier>>(
                path: $"/v1/users/{userId}/relationships/visibleApps",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Lets a person on your team see more apps. They keep the ones they see now.
    /// </summary>
    /// <remarks>
    /// This is for someone who doesn't see all apps. Apple doesn't say what it does while
    /// <see cref="UserAttributes.AllAppsVisible"/> is <c>true</c>, and its help says that you can't
    /// limit an Admin, someone with the Finance role, someone who can use certificates, identifiers
    /// and profiles, or someone with access to reports, which reads as
    /// <see cref="UserRole._Unmapped"/>.
    /// </remarks>
    /// <param name="userId">The opaque resource ID of the user, and not their Apple Account.</param>
    /// <param name="appIds">The opaque resource IDs of the apps to add.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task that completes once the App Store Connect API accepts the change.</returns>
    /// <exception cref="ArgumentNullException">Thrown when the app IDs are <c>null</c>.</exception>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/post-v1-users-_id_-relationships-visibleapps"/>
    public async Task AddVisibleAppsToUserAsync(
        string userId,
        string[] appIds,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(appIds);

        await MakeRequestAsync<object>(
                path: $"/v1/users/{userId}/relationships/visibleApps",
                method: HttpMethod.Post,
                queryParameters: null,
                body: RelationshipDeclarationList.To("apps", appIds),
                parseResponse: false,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Replaces the whole list of apps that a person on your team sees. They lose every app you
    /// leave out.
    /// </summary>
    /// <remarks>
    /// <para>
    /// To add an app and keep the others, use <see cref="AddVisibleAppsToUserAsync"/>. An empty
    /// array asks Apple to take all of them away.
    /// </para>
    /// <para>
    /// This is for someone who doesn't see all apps. Apple doesn't say what it does while
    /// <see cref="UserAttributes.AllAppsVisible"/> is <c>true</c>, and its help says that you can't
    /// limit an Admin, someone with the Finance role, someone who can use certificates, identifiers
    /// and profiles, or someone with access to reports, which reads as
    /// <see cref="UserRole._Unmapped"/>.
    /// </para>
    /// </remarks>
    /// <param name="userId">The opaque resource ID of the user, and not their Apple Account.</param>
    /// <param name="appIds">The opaque resource IDs of the apps they see from now on, all of them.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task that completes once the App Store Connect API accepts the change.</returns>
    /// <exception cref="ArgumentNullException">Thrown when the app IDs are <c>null</c>.</exception>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/patch-v1-users-_id_-relationships-visibleapps"/>
    public async Task ReplaceVisibleAppsForUserAsync(
        string userId,
        string[] appIds,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(appIds);

        await MakeRequestAsync<object>(
                path: $"/v1/users/{userId}/relationships/visibleApps",
                method: HttpMethod.Patch,
                queryParameters: null,
                body: RelationshipDeclarationList.To("apps", appIds),
                parseResponse: false,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Takes the apps you pass away from a person on your team. They keep the others.
    /// </summary>
    /// <remarks>
    /// This is for someone who doesn't see all apps. Apple doesn't say what it does while
    /// <see cref="UserAttributes.AllAppsVisible"/> is <c>true</c>, and its help says that you can't
    /// limit an Admin, someone with the Finance role, someone who can use certificates, identifiers
    /// and profiles, or someone with access to reports, which reads as
    /// <see cref="UserRole._Unmapped"/>.
    /// </remarks>
    /// <param name="userId">The opaque resource ID of the user, and not their Apple Account.</param>
    /// <param name="appIds">The opaque resource IDs of the apps to take away.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task that completes once the App Store Connect API accepts the change.</returns>
    /// <exception cref="ArgumentNullException">Thrown when the app IDs are <c>null</c>.</exception>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/delete-v1-users-_id_-relationships-visibleapps"/>
    public async Task RemoveVisibleAppsFromUserAsync(
        string userId,
        string[] appIds,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(appIds);

        await MakeRequestAsync<object>(
                path: $"/v1/users/{userId}/relationships/visibleApps",
                method: HttpMethod.Delete,
                queryParameters: null,
                body: RelationshipDeclarationList.To("apps", appIds),
                parseResponse: false,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }
}
