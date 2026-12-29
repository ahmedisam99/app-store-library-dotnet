using System;
using System.Text.Json.Serialization;
using Enjna.AppStoreConnectApi.Models.Enums;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes that describe a Certificates resource.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/certificate/attributes-data.dictionary"/>
public sealed class CertificateAttributes
{
    /// <summary>
    /// The name of the certificate, which has its kind and your team or a person in it.
    /// </summary>
    [JsonPropertyName("name")]
    public string? Name { get; set; }

    /// <summary>
    /// The kind of certificate.
    /// </summary>
    [JsonPropertyName("certificateType")]
    public CertificateType? CertificateType { get; set; }

    /// <summary>
    /// The name your developer account shows. For a development certificate it can be the name of a
    /// person.
    /// </summary>
    [JsonPropertyName("displayName")]
    public string? DisplayName { get; set; }

    /// <summary>
    /// The serial number of the certificate.
    /// </summary>
    [JsonPropertyName("serialNumber")]
    public string? SerialNumber { get; set; }

    /// <summary>
    /// The platform the certificate is for. One that is for every platform has been seen without
    /// it.
    /// </summary>
    [JsonPropertyName("platform")]
    public BundleIdPlatform? Platform { get; set; }

    /// <summary>
    /// When the certificate expires.
    /// </summary>
    [JsonPropertyName("expirationDate")]
    public DateTimeOffset? ExpirationDate { get; set; }

    /// <summary>
    /// The certificate itself, as Base64. The bytes are a DER-encoded X.509 certificate, so write
    /// them to a <c>.cer</c> file. It doesn't have the private key, which stays with whoever made
    /// the signing request.
    /// </summary>
    [JsonPropertyName("certificateContent")]
    public string? CertificateContent { get; set; }

    /// <summary>
    /// Whether an Apple Pay Payment Processing certificate is the one in use. Only one of a
    /// merchant ID can be.
    /// </summary>
    [JsonPropertyName("activated")]
    public bool? Activated { get; set; }
}
