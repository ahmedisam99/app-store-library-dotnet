using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The checksums of an uploaded file.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/checksums"/>
public sealed class Checksums
{
    /// <summary>
    /// The checksum of the whole file.
    /// </summary>
    [JsonPropertyName("file")]
    public ChecksumsFile? File { get; set; }

    /// <summary>
    /// A checksum made up of those of the parts. Apple doesn't say how to compute it, so send
    /// <see cref="File"/>.
    /// </summary>
    [JsonPropertyName("composite")]
    public ChecksumsComposite? Composite { get; set; }
}
