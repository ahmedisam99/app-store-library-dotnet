using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes of the request body that changes the mapping of an Android app to an iOS app.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/androidtoiosappmappingdetailupdaterequest/data-data.dictionary/attributes-data.dictionary"/>
public sealed class AndroidToIosAppMappingDetailUpdateRequestDataAttributes : AttributeChangeSet
{
    /// <summary>
    /// The package name of the Android app, such as <c>com.example.trails</c>.
    /// </summary>
    [JsonPropertyName("packageName")]
    public string? PackageName { get => Get<string?>(); set => Set(value); }

    /// <summary>
    /// The SHA-256 fingerprints of the certificate that signs the Android app, up to five, so you
    /// can change the key. Apple doesn't say how to write them. Send every one you want to keep.
    /// </summary>
    [JsonPropertyName("appSigningKeyPublicCertificateSha256Fingerprints")]
    public string[]? AppSigningKeyPublicCertificateSha256Fingerprints { get => Get<string[]?>(); set => Set(value); }
}
