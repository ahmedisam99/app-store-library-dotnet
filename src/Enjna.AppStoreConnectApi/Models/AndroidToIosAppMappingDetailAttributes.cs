using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes that describe an Android to iOS App Mapping Details resource.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/androidtoiosappmappingdetail/attributes-data.dictionary"/>
public sealed class AndroidToIosAppMappingDetailAttributes
{
    /// <summary>
    /// The package name of the Android app, such as <c>com.example.trails</c>.
    /// </summary>
    [JsonPropertyName("packageName")]
    public string? PackageName { get; set; }

    /// <summary>
    /// The SHA-256 fingerprints of the certificate that signs the Android app.
    /// </summary>
    [JsonPropertyName("appSigningKeyPublicCertificateSha256Fingerprints")]
    public string[]? AppSigningKeyPublicCertificateSha256Fingerprints { get; set; }
}
