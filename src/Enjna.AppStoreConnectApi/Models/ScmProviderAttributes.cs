using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes that describe a Providers resource.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/scmprovider/attributes-data.dictionary"/>
public sealed class ScmProviderAttributes
{
    /// <summary>
    /// Which service it is.
    /// </summary>
    [JsonPropertyName("scmProviderType")]
    public ScmProviderType? ScmProviderType { get; set; }

    /// <summary>
    /// The address of the service. In Apple's example it is <c>github.com</c>, without
    /// <c>https://</c>.
    /// </summary>
    [JsonPropertyName("url")]
    public string? Url { get; set; }
}
