using System.Text.Json.Serialization;
using Enjna.AppStoreConnectApi.Models.Enums;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes that describe an Issues resource.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/ciissue/attributes-data.dictionary"/>
public sealed class CiIssueAttributes
{
    /// <summary>
    /// What kind of issue it is.
    /// </summary>
    [JsonPropertyName("issueType")]
    public CiIssueType? IssueType { get; set; }

    /// <summary>
    /// What is wrong. It can have private data of your team, so think of who can read it before you
    /// log it.
    /// </summary>
    [JsonPropertyName("message")]
    public string? Message { get; set; }

    /// <summary>
    /// Where in the code it is, if Xcode Cloud knows.
    /// </summary>
    [JsonPropertyName("fileSource")]
    public FileLocation? FileSource { get; set; }

    /// <summary>
    /// Where in the build it happened, such as the name of a build phase.
    /// </summary>
    [JsonPropertyName("category")]
    public string? Category { get; set; }
}
