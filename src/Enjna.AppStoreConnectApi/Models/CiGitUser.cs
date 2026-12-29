using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// A person in a Git commit.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/cigituser"/>
public sealed class CiGitUser
{
    /// <summary>
    /// The name of the person.
    /// </summary>
    [JsonPropertyName("displayName")]
    public string? DisplayName { get; set; }

    /// <summary>
    /// The URL of their picture. It can be empty.
    /// </summary>
    [JsonPropertyName("avatarUrl")]
    public string? AvatarUrl { get; set; }
}
