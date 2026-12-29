using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes of the request body that adds an alternative distribution key.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/alternativedistributionkeycreaterequest/data-data.dictionary/attributes-data.dictionary"/>
public sealed class AlternativeDistributionKeyCreateRequestDataAttributes
{
    /// <summary>
    /// <para>
    /// The public key of an elliptic curve key pair on P-256, as PEM text that starts with
    /// <c>-----BEGIN PUBLIC KEY-----</c>. This attribute is required.
    /// </para>
    /// <para>
    /// Write it with <c>ECDsa.ExportSubjectPublicKeyInfoPem</c>. Apple's guide calls the format
    /// PKCS#8, but its OpenSSL command writes this one, and <c>ExportPkcs8PrivateKeyPem</c> would
    /// send your private key.
    /// </para>
    /// </summary>
    [JsonPropertyName("publicKey")]
    public required string PublicKey { get; set; }
}
