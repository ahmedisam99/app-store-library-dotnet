using System;
using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes that describe an Alternative Distribution Package Deltas resource.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/alternativedistributionpackagedelta/attributes-data.dictionary"/>
public sealed class AlternativeDistributionPackageDeltaAttributes
{
    /// <summary>
    /// The URL to download the encrypted update from. Anyone who has the URL can use it until it
    /// expires, so don't log it.
    /// </summary>
    [JsonPropertyName("url")]
    public string? Url { get; set; }

    /// <summary>
    /// When <see cref="Url"/> stops working. Apple doesn't say how long one lasts. Read the
    /// resource again for a new one.
    /// </summary>
    [JsonPropertyName("urlExpirationDate")]
    public DateTimeOffset? UrlExpirationDate { get; set; }

    /// <summary>
    /// What your license server needs to issue a license for this file, as Base64. Each file has
    /// its own, so save it with the file, but don't publish it. Apple calls it a key blob, and the
    /// App License Delivery SDK reads it.
    /// </summary>
    [JsonPropertyName("alternativeDistributionKeyBlob")]
    public string? AlternativeDistributionKeyBlob { get; set; }

    /// <summary>
    /// The checksum of the file. Apple doesn't say how it is computed or written, and its examples
    /// have none. The <c>encryptedChunkDigests</c> in the manifest of the package are SHA-256
    /// checksums of the same file, one for each part of <c>chunkSize</c> bytes.
    /// </summary>
    [JsonPropertyName("fileChecksum")]
    public string? FileChecksum { get; set; }
}
