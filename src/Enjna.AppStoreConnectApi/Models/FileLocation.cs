using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// A line in a source file.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/filelocation"/>
public sealed class FileLocation
{
    /// <summary>
    /// The path of the file.
    /// </summary>
    [JsonPropertyName("path")]
    public string? Path { get; set; }

    /// <summary>
    /// The line in the file.
    /// </summary>
    [JsonPropertyName("lineNumber")]
    public long? LineNumber { get; set; }
}
