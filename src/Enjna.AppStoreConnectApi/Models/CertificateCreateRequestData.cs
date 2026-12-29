using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data element of the request body that creates a certificate.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/certificatecreaterequest/data-data.dictionary"/>
public sealed class CertificateCreateRequestData
{
    /// <summary>
    /// The resource type. The value is always <c>certificates</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "certificates";

    /// <summary>
    /// The attributes to set. This member is required.
    /// </summary>
    [JsonPropertyName("attributes")]
    public required CertificateCreateRequestDataAttributes Attributes { get; set; }

    /// <summary>
    /// What the certificate belongs to. Only Apple Pay and Pass Type ID certificates need this.
    /// </summary>
    [JsonPropertyName("relationships")]
    public CertificateCreateRequestDataRelationships? Relationships { get; set; }
}
