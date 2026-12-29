using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes that describe a Pull Requests resource.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/scmpullrequest/attributes-data.dictionary"/>
public sealed class ScmPullRequestAttributes
{
    /// <summary>
    /// The title of the pull request.
    /// </summary>
    [JsonPropertyName("title")]
    public string? Title { get; set; }

    /// <summary>
    /// The number of the pull request in its repository. It isn't the resource ID.
    /// </summary>
    [JsonPropertyName("number")]
    public int? Number { get; set; }

    /// <summary>
    /// The web page of the pull request.
    /// </summary>
    [JsonPropertyName("webUrl")]
    public string? WebUrl { get; set; }

    /// <summary>
    /// The owner of the repository the pull request comes from. Apple describes it as the owner of
    /// the one it goes into, which looks like a mistake.
    /// </summary>
    [JsonPropertyName("sourceRepositoryOwner")]
    public string? SourceRepositoryOwner { get; set; }

    /// <summary>
    /// The name of the repository the pull request comes from.
    /// </summary>
    [JsonPropertyName("sourceRepositoryName")]
    public string? SourceRepositoryName { get; set; }

    /// <summary>
    /// The branch the pull request comes from.
    /// </summary>
    [JsonPropertyName("sourceBranchName")]
    public string? SourceBranchName { get; set; }

    /// <summary>
    /// The owner of the repository the pull request goes into.
    /// </summary>
    [JsonPropertyName("destinationRepositoryOwner")]
    public string? DestinationRepositoryOwner { get; set; }

    /// <summary>
    /// The name of the repository the pull request goes into.
    /// </summary>
    [JsonPropertyName("destinationRepositoryName")]
    public string? DestinationRepositoryName { get; set; }

    /// <summary>
    /// The branch the pull request goes into.
    /// </summary>
    [JsonPropertyName("destinationBranchName")]
    public string? DestinationBranchName { get; set; }

    /// <summary>
    /// Whether the pull request is closed.
    /// </summary>
    [JsonPropertyName("isClosed")]
    public bool? IsClosed { get; set; }

    /// <summary>
    /// Whether the pull request comes from a fork.
    /// </summary>
    [JsonPropertyName("isCrossRepository")]
    public bool? IsCrossRepository { get; set; }
}
