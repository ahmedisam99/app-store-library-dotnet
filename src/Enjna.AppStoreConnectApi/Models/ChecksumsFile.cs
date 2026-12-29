using System.Text.Json.Serialization;
using Enjna.AppStoreConnectApi.Models.Enums;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The checksum of a whole file.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/checksums/file-data.dictionary"/>
public sealed class ChecksumsFile
{
    /// <summary>
    /// The checksum. Apple doesn't say how to write it here. For its other uploads, it is lowercase
    /// hexadecimal.
    /// </summary>
    [JsonPropertyName("hash")]
    public string? Hash { get; set; }

    /// <summary>
    /// How the checksum is computed.
    /// </summary>
    [JsonPropertyName("algorithm")]
    public ChecksumAlgorithm? Algorithm { get; set; }
}
