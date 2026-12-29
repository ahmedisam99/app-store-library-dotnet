using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Enjna.AppStoreConnectApi.Models;

namespace Enjna.AppStoreConnectApi;

public partial class AppStoreConnectAPIClient
{
    /// <summary>
    /// Lists the alternative distribution keys of your account.
    /// </summary>
    /// <remarks>
    /// A key here doesn't say which app it is for. <c>Exists("app", "true")</c> keeps the keys for
    /// one app, and <c>Exists("app", "false")</c> the ones for every app of your account. For the
    /// key of an app, use <see cref="GetAlternativeDistributionKeyForAppAsync"/>.
    /// </remarks>
    /// <param name="query">Optional query parameters such as fields, paging limits, and whether a key has an app.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a list of Alternative Distribution Keys resources.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-alternativedistributionkeys"/>
    public async Task<ResourceListResponse<AlternativeDistributionKey>> ListAlternativeDistributionKeysAsync(
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<AlternativeDistributionKey>>(
                path: "/v1/alternativeDistributionKeys",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Adds the public key that Apple checks the installs from your website or your alternative app
    /// marketplace with.
    /// </summary>
    /// <remarks>
    /// <para>
    /// You need one if you distribute apps from your own website, or if you run an alternative app
    /// marketplace. Apple has to approve either first. To offer an app on the marketplace of
    /// someone else, you don't need a key.
    /// </para>
    /// <para>
    /// Make an elliptic curve key pair on P-256, for example with
    /// <c>ECDsa.Create(ECCurve.NamedCurves.nistP256)</c>, and save the private key before you call
    /// this. Apple gets only the public key and can't give you the private one back. Your server
    /// signs the tokens for installs, updates and repeated downloads with it, and a marketplace
    /// also signs the token that lets a developer join.
    /// </para>
    /// <para>
    /// A marketplace uses one key for all the apps it offers. For your own website, Apple's guides
    /// disagree: one says that a key can be for every app of your account, and another that each
    /// app needs its own. A key for each app fits both.
    /// </para>
    /// <para>
    /// Apple has no way to change a key, only to add another one and delete the old one, and
    /// doesn't say which of two keys counts in the meantime. Read
    /// <see cref="DeleteAlternativeDistributionKeyAsync"/> before you replace one that is in use.
    /// </para>
    /// <para>
    /// A developer who had the marketplace entitlement, but couldn't upload the marketplace app
    /// yet, has reported a 409 here with "Provider doesn't have marketplace apps."
    /// </para>
    /// </remarks>
    /// <param name="request">The public key, and the app it is for.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the Alternative Distribution Keys resource you created.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/post-v1-alternativedistributionkeys"/>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/creating-and-configuring-keys-for-web-distribution"/>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/creating-keys-and-establishing-alternative-marketplace-connections"/>
    /// <seealso href="https://developer.apple.com/help/app-store-connect/managing-alternative-distribution/create-a-marketplace-app"/>
    public async Task<ResourceResponse<AlternativeDistributionKey>> CreateAlternativeDistributionKeyAsync(
        AlternativeDistributionKeyCreateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<AlternativeDistributionKey>>(
                path: "/v1/alternativeDistributionKeys",
                method: HttpMethod.Post,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads one alternative distribution key.
    /// </summary>
    /// <param name="alternativeDistributionKeyId">The opaque resource ID of the key.</param>
    /// <param name="query">Optional query parameters such as fields.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the Alternative Distribution Keys resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-alternativedistributionkeys-_id_"/>
    public async Task<ResourceResponse<AlternativeDistributionKey>> GetAlternativeDistributionKeyAsync(
        string alternativeDistributionKeyId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<AlternativeDistributionKey>>(
                path: $"/v1/alternativeDistributionKeys/{alternativeDistributionKeyId}",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Deletes an alternative distribution key. If it has no app, that is for every app of your
    /// account.
    /// </summary>
    /// <remarks>
    /// <para>
    /// The token for every install, update and repeated download names the key that signed it, so
    /// expect the ones that this key signed to stop working. For a marketplace, that is every app
    /// it offers.
    /// </para>
    /// <para>
    /// Apple says only that this removes the key from your account. It doesn't say how soon
    /// installs fail, what happens to the apps that people have already, whether you have to
    /// download your packages again for another key, or whether you can add the same key again.
    /// </para>
    /// </remarks>
    /// <param name="alternativeDistributionKeyId">The opaque resource ID of the key.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task that completes once the App Store Connect API accepts the deletion.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/delete-v1-alternativedistributionkeys-_id_"/>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/alternative-distribution-keys"/>
    public async Task DeleteAlternativeDistributionKeyAsync(
        string alternativeDistributionKeyId,
        CancellationToken cancellationToken = default)
    {
        await MakeRequestAsync<object>(
                path: $"/v1/alternativeDistributionKeys/{alternativeDistributionKeyId}",
                method: HttpMethod.Delete,
                queryParameters: null,
                body: null,
                parseResponse: false,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads the alternative distribution key of an app that you distribute from your website, or
    /// of your marketplace app.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Apple doesn't say what it answers for an app without one, so expect either <c>Data</c> to be
    /// <c>null</c> or an <see cref="APIException"/> with status 404. It also doesn't say whether a
    /// key for every app of your account shows up here.
    /// </para>
    /// <para>
    /// The release notes of version 3.7 of the API say that this shows several keys when an app has
    /// several, but Apple's reference still has room for one. If Apple answers with a list, this
    /// throws a <see cref="System.Text.Json.JsonException"/>. Use
    /// <see cref="ListAlternativeDistributionKeysAsync"/> then.
    /// </para>
    /// </remarks>
    /// <param name="appId">The opaque resource ID of the app.</param>
    /// <param name="query">Optional query parameters such as fields.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the Alternative Distribution Keys resource, or no data when the app has none.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-apps-_id_-alternativedistributionkey"/>
    public async Task<ResourceResponse<AlternativeDistributionKey>> GetAlternativeDistributionKeyForAppAsync(
        string appId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<AlternativeDistributionKey>>(
                path: $"/v1/apps/{appId}/alternativeDistributionKey",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads the ID of the alternative distribution key of an app.
    /// </summary>
    /// <remarks>
    /// There may be none, and a list would throw a <see cref="System.Text.Json.JsonException"/>.
    /// <see cref="GetAlternativeDistributionKeyForAppAsync"/> says more about both, and
    /// <see cref="ListAlternativeDistributionKeysAsync"/> has the IDs of all keys.
    /// </remarks>
    /// <param name="appId">The opaque resource ID of the app.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource ID of the key, or no data when the app has none.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-apps-_id_-relationships-alternativedistributionkey"/>
    public async Task<ResourceResponse<ResourceIdentifier>> GetAlternativeDistributionKeyIdForAppAsync(
        string appId,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<ResourceIdentifier>>(
                path: $"/v1/apps/{appId}/relationships/alternativeDistributionKey",
                method: HttpMethod.Get,
                queryParameters: null,
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }
}
