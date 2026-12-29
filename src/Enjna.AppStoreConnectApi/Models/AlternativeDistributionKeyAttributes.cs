using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes that describe an Alternative Distribution Keys resource.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/alternativedistributionkey/attributes-data.dictionary"/>
public sealed class AlternativeDistributionKeyAttributes
{
    /// <summary>
    /// The public key, as PEM text. In some of Apple's examples it has no line breaks, so compare
    /// the keys and not the text. <c>ECDsa.ImportFromPem</c> reads both.
    /// </summary>
    [JsonPropertyName("publicKey")]
    public string? PublicKey { get; set; }
}
