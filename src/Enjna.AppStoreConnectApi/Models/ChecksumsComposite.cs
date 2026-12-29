using System.Text.Json.Serialization;
using Enjna.AppStoreConnectApi.Models.Enums;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// A checksum made up of those of the parts of a file.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/checksums/composite-data.dictionary"/>
public sealed class ChecksumsComposite
{
    /// <summary>
    /// The checksum.
    /// </summary>
    [JsonPropertyName("hash")]
    public string? Hash { get; set; }

    /// <summary>
    /// How the checksum is computed. Apple takes only <see cref="ChecksumAlgorithm.Md5"/> here.
    /// </summary>
    [JsonPropertyName("algorithm")]
    public ChecksumAlgorithm? Algorithm { get; set; }
}
