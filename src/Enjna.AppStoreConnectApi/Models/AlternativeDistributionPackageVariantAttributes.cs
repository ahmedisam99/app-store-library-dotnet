using System;
using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes that describe an Alternative Distribution Package Variants resource.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/alternativedistributionpackagevariant/attributes-data.dictionary"/>
public sealed class AlternativeDistributionPackageVariantAttributes
{
    /// <summary>
    /// The URL to download the encrypted app from. Anyone who has the URL can use it until it
    /// expires, so don't log it.
    /// </summary>
    [JsonPropertyName("url")]
    public string? Url { get; set; }

    /// <summary>
    /// When <see cref="Url"/> stops working. Apple doesn't say how long one lasts. In its examples,
    /// each read of the resource returns a new one.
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
    /// The SHA-256 checksum of the file. Apple doesn't say how it is written, and its examples have
    /// none. The <c>encryptedChunkDigests</c> in the manifest of the package are checksums of the
    /// same file, one for each part of <c>chunkSize</c> bytes.
    /// </summary>
    [JsonPropertyName("fileChecksum")]
    public string? FileChecksum { get; set; }
}
