using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The commit that a build is of.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/cibuildrun/attributes-data.dictionary/sourcecommit-data.dictionary"/>
public sealed class CiBuildRunAttributesSourceCommit
{
    /// <summary>
    /// The hash of the commit.
    /// </summary>
    [JsonPropertyName("commitSha")]
    public string? CommitSha { get; set; }

    /// <summary>
    /// The commit message.
    /// </summary>
    [JsonPropertyName("message")]
    public string? Message { get; set; }

    /// <summary>
    /// Who wrote the change.
    /// </summary>
    [JsonPropertyName("author")]
    public CiGitUser? Author { get; set; }

    /// <summary>
    /// Who committed it.
    /// </summary>
    [JsonPropertyName("committer")]
    public CiGitUser? Committer { get; set; }

    /// <summary>
    /// The web page of the commit.
    /// </summary>
    [JsonPropertyName("webUrl")]
    public string? WebUrl { get; set; }
}
