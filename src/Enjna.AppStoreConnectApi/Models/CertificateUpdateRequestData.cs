using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data element of the request body that activates an Apple Pay Payment Processing certificate.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/certificateupdaterequest/data-data.dictionary"/>
public sealed class CertificateUpdateRequestData
{
    /// <summary>
    /// The resource type. The value is always <c>certificates</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "certificates";

    /// <summary>
    /// The opaque resource ID of the certificate to activate. This member is required.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id { get; set; }

    /// <summary>
    /// The attributes to change. This member is required.
    /// </summary>
    [JsonPropertyName("attributes")]
    public required CertificateUpdateRequestDataAttributes Attributes { get; set; }
}
