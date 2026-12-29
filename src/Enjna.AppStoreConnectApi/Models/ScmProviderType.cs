using System.Text.Json.Serialization;
using Enjna.AppStoreConnectApi.Models.Enums;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// Which service hosts the Git repositories.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/scmprovidertype"/>
public sealed class ScmProviderType
{
    /// <summary>
    /// The service.
    /// </summary>
    [JsonPropertyName("kind")]
    public ScmProviderTypeKind? Kind { get; set; }

    /// <summary>
    /// The name to show, such as <c>GitHub</c>.
    /// </summary>
    [JsonPropertyName("displayName")]
    public string? DisplayName { get; set; }

    /// <summary>
    /// Whether it runs on a server of your own.
    /// </summary>
    [JsonPropertyName("isOnPremise")]
    public bool? IsOnPremise { get; set; }
}
