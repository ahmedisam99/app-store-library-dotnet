using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Enjna.AppStoreConnectApi.Models;
using Enjna.AppStoreConnectApi.Models.Enums;

namespace Enjna.AppStoreConnectApi;

public partial class AppStoreConnectAPIClient
{
    /// <summary>
    /// Lists the certificates of your team, with their content. A private key is never part of it.
    /// </summary>
    /// <param name="query">Optional query parameters such as filters, fields, includes, sorting, and paging limits.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a list of Certificates resources.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-certificates"/>
    public async Task<ResourceListResponse<Certificate>> ListCertificatesAsync(
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceListResponse<Certificate>>(
                path: "/v1/certificates",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Creates a certificate from a certificate signing request.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Apple gets your public key and never the private one. Save the private key before you call
    /// this, since nobody can sign with the certificate without it, and Apple can't give it back.
    /// </para>
    /// <para>
    /// A team can have only a few certificates of a kind, and Apple refuses another one. So look
    /// for one whose private key you have before you create the next.
    /// </para>
    /// <para>
    /// A signing certificate needs an RSA key of 2048 bits, which is what Keychain Access makes. An
    /// Apple Pay Payment Processing certificate needs an elliptic curve key on P-256.
    /// </para>
    /// <para>
    /// Apple's documentation says that only its website and Xcode can create Developer ID
    /// certificates.
    /// </para>
    /// </remarks>
    /// <param name="request">The signing request, and the kind of certificate to create.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the Certificates resource you created, with its content.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/post-v1-certificates"/>
    public async Task<ResourceResponse<Certificate>> CreateCertificateAsync(
        CertificateCreateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<Certificate>>(
                path: "/v1/certificates",
                method: HttpMethod.Post,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads a single certificate, with its content.
    /// </summary>
    /// <param name="certificateId">The opaque resource ID of the certificate.</param>
    /// <param name="query">Optional query parameters such as fields and includes.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a single Certificates resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-certificates-_id_"/>
    public async Task<ResourceResponse<Certificate>> GetCertificateAsync(
        string certificateId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<Certificate>>(
                path: $"/v1/certificates/{certificateId}",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Activates an Apple Pay Payment Processing certificate, so Apple encrypts payments for it
    /// from then on.
    /// </summary>
    /// <remarks>
    /// <para>
    /// A merchant ID can have several of these certificates, but only one in use, so this also
    /// deactivates the other one. Whoever decrypts your payments needs the private key of the new
    /// one first. To go back, activate the other one again.
    /// </para>
    /// <para>
    /// Apple's guide says in one place that a new certificate is in use at once, and in another
    /// that you activate it. So read <see cref="CertificateAttributes.Activated"/> after you create
    /// one.
    /// </para>
    /// </remarks>
    /// <param name="certificateId">The opaque resource ID of the certificate.</param>
    /// <param name="request">The changes to apply.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the updated Certificates resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/patch-v1-certificates-_id_"/>
    public async Task<ResourceResponse<Certificate>> UpdateCertificateAsync(
        string certificateId,
        CertificateUpdateRequest request,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<Certificate>>(
                path: $"/v1/certificates/{certificateId}",
                method: HttpMethod.Patch,
                queryParameters: null,
                body: request,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Revokes a certificate, for everyone who signs with it. You can't undo this.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Every provisioning profile that has the certificate becomes invalid. What else happens
    /// depends on its kind. This is what Apple's help says:
    /// </para>
    /// <list type="bullet">
    /// <item><description>Distribution, for the App Store: your apps there aren't affected while
    /// your membership is valid. You can't upload a build that is signed with it any more, and one
    /// that you uploaded but didn't submit for review can become invalid. Apple writes this about
    /// iOS and Mac distribution certificates, and doesn't name
    /// <see cref="CertificateType.Distribution"/>.</description></item>
    /// <item><description>Distribution, for apps inside an organization: people can no longer run
    /// the apps.</description></item>
    /// <item><description>Developer ID: people can no longer install the apps that are signed with
    /// it. Another page adds that the installed ones no longer open.</description></item>
    /// <item><description>Apple Pay Payment Processing: payments fail, in apps and on
    /// websites.</description></item>
    /// <item><description>Apple Pay Merchant Identity: payments on websites
    /// fail.</description></item>
    /// <item><description>Pass Type ID: your passes no longer work properly.</description></item>
    /// </list>
    /// <para>
    /// For a Developer ID or Pass Type ID certificate, Apple's help says to ask for it at
    /// product-security@apple.com, and doesn't say whether the API can do it. It also doesn't say
    /// what happens to development and ad hoc builds that are already on devices.
    /// </para>
    /// </remarks>
    /// <param name="certificateId">The opaque resource ID of the certificate.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task that completes once the App Store Connect API accepts the deletion.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/delete-v1-certificates-_id_"/>
    public async Task DeleteCertificateAsync(
        string certificateId,
        CancellationToken cancellationToken = default)
    {
        await MakeRequestAsync<object>(
                path: $"/v1/certificates/{certificateId}",
                method: HttpMethod.Delete,
                queryParameters: null,
                body: null,
                parseResponse: false,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads the pass type ID that a certificate signs passes for.
    /// </summary>
    /// <param name="certificateId">The opaque resource ID of the certificate.</param>
    /// <param name="query">Optional query parameters such as fields, includes, and the limits on included resources.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains a single Pass Type IDs resource.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-certificates-_id_-passtypeid"/>
    public async Task<ResourceResponse<PassTypeId>> GetPassTypeIdForCertificateAsync(
        string certificateId,
        AppStoreConnectQuery? query = null,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<PassTypeId>>(
                path: $"/v1/certificates/{certificateId}/passTypeId",
                method: HttpMethod.Get,
                queryParameters: query?.ToQueryParameters(),
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Reads only the resource ID of the pass type ID that a certificate signs passes for.
    /// </summary>
    /// <param name="certificateId">The opaque resource ID of the certificate.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A response that contains the resource ID of the pass type ID.</returns>
    /// <exception cref="APIException">Thrown if a response was returned indicating the request could not be processed.</exception>
    /// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/get-v1-certificates-_id_-relationships-passtypeid"/>
    public async Task<ResourceResponse<ResourceIdentifier>> GetPassTypeIdIdForCertificateAsync(
        string certificateId,
        CancellationToken cancellationToken = default)
    {
        return await MakeRequestAsync<ResourceResponse<ResourceIdentifier>>(
                path: $"/v1/certificates/{certificateId}/relationships/passTypeId",
                method: HttpMethod.Get,
                queryParameters: null,
                body: null,
                parseResponse: true,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }
}
