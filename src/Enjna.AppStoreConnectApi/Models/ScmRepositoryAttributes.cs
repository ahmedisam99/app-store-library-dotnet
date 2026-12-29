using System;
using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes that describe a Repositories resource.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/scmrepository/attributes-data.dictionary"/>
public sealed class ScmRepositoryAttributes
{
    /// <summary>
    /// When Xcode Cloud last accessed the repository.
    /// </summary>
    [JsonPropertyName("lastAccessedDate")]
    public DateTimeOffset? LastAccessedDate { get; set; }

    /// <summary>
    /// The URL to clone the repository with over HTTP.
    /// </summary>
    [JsonPropertyName("httpCloneUrl")]
    public string? HttpCloneUrl { get; set; }

    /// <summary>
    /// The URL to clone the repository with over SSH.
    /// </summary>
    [JsonPropertyName("sshCloneUrl")]
    public string? SshCloneUrl { get; set; }

    /// <summary>
    /// The owner of the repository.
    /// </summary>
    [JsonPropertyName("ownerName")]
    public string? OwnerName { get; set; }

    /// <summary>
    /// The name of the repository, without its owner.
    /// </summary>
    [JsonPropertyName("repositoryName")]
    public string? RepositoryName { get; set; }
}
