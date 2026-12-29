using System.Text.Json.Serialization;
using Enjna.AppStoreConnectApi.Models.Enums;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes that describe an Artifacts resource.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/ciartifact/attributes-data.dictionary"/>
public sealed class CiArtifactAttributes
{
    /// <summary>
    /// What is in the file.
    /// </summary>
    [JsonPropertyName("fileType")]
    public CiArtifactFileType? FileType { get; set; }

    /// <summary>
    /// The name of the file. Take only the last part of it before you save the file under it.
    /// </summary>
    [JsonPropertyName("fileName")]
    public string? FileName { get; set; }

    /// <summary>
    /// The size of the file. Apple doesn't say in what.
    /// </summary>
    [JsonPropertyName("fileSize")]
    public long? FileSize { get; set; }

    /// <summary>
    /// The URL to download the file from. It works for a limited time, and Apple doesn't say how
    /// long, so read the artifact again right before you download it.
    /// </summary>
    /// <remarks>
    /// Apple doesn't say whether the URL needs your token. Other clients download without it, so
    /// don't send it there. It also means that anyone who has the URL can use it until it expires.
    /// Don't log it, since the logs and test results in the file can have private data of your
    /// team.
    /// </remarks>
    [JsonPropertyName("downloadUrl")]
    public string? DownloadUrl { get; set; }
}
