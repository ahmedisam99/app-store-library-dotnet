using System.Text.Json.Serialization;
using Enjna.AppStoreConnectApi.Models.Enums;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes that describe a Git References resource.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/scmgitreference/attributes-data.dictionary"/>
public sealed class ScmGitReferenceAttributes
{
    /// <summary>
    /// The short name, such as <c>main</c>. A branch and a tag can have the same one, so look for
    /// <see cref="CanonicalName"/> instead.
    /// </summary>
    [JsonPropertyName("name")]
    public string? Name { get; set; }

    /// <summary>
    /// The full name, such as <c>refs/heads/main</c> for a branch or <c>refs/tags/release-1.0</c>
    /// for a tag.
    /// </summary>
    [JsonPropertyName("canonicalName")]
    public string? CanonicalName { get; set; }

    /// <summary>
    /// Whether the branch or tag was deleted from the repository.
    /// </summary>
    [JsonPropertyName("isDeleted")]
    public bool? IsDeleted { get; set; }

    /// <summary>
    /// Whether it is a branch or a tag.
    /// </summary>
    [JsonPropertyName("kind")]
    public CiGitRefKind? Kind { get; set; }
}
