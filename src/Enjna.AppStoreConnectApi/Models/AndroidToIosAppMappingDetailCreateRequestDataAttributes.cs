using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes of the request body that maps an Android app to an iOS app.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/androidtoiosappmappingdetailcreaterequest/data-data.dictionary/attributes-data.dictionary"/>
public sealed class AndroidToIosAppMappingDetailCreateRequestDataAttributes
{
    /// <summary>
    /// The package name of the Android app, such as <c>com.example.trails</c>. This attribute is
    /// required.
    /// </summary>
    [JsonPropertyName("packageName")]
    public required string PackageName { get; set; }

    /// <summary>
    /// The SHA-256 fingerprints of the certificate that signs the Android app, up to five, so you
    /// can change the key. Apple doesn't say how to write them. This attribute is required.
    /// </summary>
    [JsonPropertyName("appSigningKeyPublicCertificateSha256Fingerprints")]
    public required string[] AppSigningKeyPublicCertificateSha256Fingerprints { get; set; }
}
