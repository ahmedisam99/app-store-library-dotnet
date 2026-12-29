using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The request body you use to activate an Apple Pay Payment Processing certificate.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/certificateupdaterequest"/>
public sealed class CertificateUpdateRequest
{
    /// <summary>
    /// The resource data. This member is required.
    /// </summary>
    [JsonPropertyName("data")]
    public required CertificateUpdateRequestData Data { get; set; }
}
