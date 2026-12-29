using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The request body you use to create a certificate.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/certificatecreaterequest"/>
public sealed class CertificateCreateRequest
{
    /// <summary>
    /// The resource data. This member is required.
    /// </summary>
    [JsonPropertyName("data")]
    public required CertificateCreateRequestData Data { get; set; }
}
