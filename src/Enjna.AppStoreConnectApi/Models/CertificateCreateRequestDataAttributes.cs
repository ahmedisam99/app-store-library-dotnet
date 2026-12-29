using System.Text.Json.Serialization;
using Enjna.AppStoreConnectApi.Models.Enums;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes of the request body that creates a certificate.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/certificatecreaterequest/data-data.dictionary/attributes-data.dictionary"/>
public sealed class CertificateCreateRequestDataAttributes
{
    /// <summary>
    /// The certificate signing request, as PEM text. Make it with
    /// <c>CertificateRequest.CreateSigningRequestPem</c>. It has your public key, and the private
    /// key stays with you. This attribute is required.
    /// </summary>
    [JsonPropertyName("csrContent")]
    public required string CsrContent { get; set; }

    /// <summary>
    /// The kind of certificate to create. This attribute is required.
    /// </summary>
    [JsonPropertyName("certificateType")]
    public required CertificateType CertificateType { get; set; }
}
