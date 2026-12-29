using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The newest commit of the branch that a pull request goes into.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/cibuildrun/attributes-data.dictionary/destinationcommit-data.dictionary"/>
public sealed class CiBuildRunAttributesDestinationCommit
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
