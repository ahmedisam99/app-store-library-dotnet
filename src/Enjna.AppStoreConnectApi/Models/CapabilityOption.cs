using System.Text.Json.Serialization;
using Enjna.AppStoreConnectApi.Models.Enums;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// An option of a capability setting.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/capabilityoption"/>
public sealed class CapabilityOption
{
    /// <summary>
    /// Which option it is. Send it in a request.
    /// </summary>
    [JsonPropertyName("key")]
    public CapabilityOptionKey? Key { get; set; }

    /// <summary>
    /// The name of the option.
    /// </summary>
    [JsonPropertyName("name")]
    public string? Name { get; set; }

    /// <summary>
    /// What the option is for.
    /// </summary>
    [JsonPropertyName("description")]
    public string? Description { get; set; }

    /// <summary>
    /// Whether the option is on by default.
    /// </summary>
    [JsonPropertyName("enabledByDefault")]
    public bool? EnabledByDefault { get; set; }

    /// <summary>
    /// Whether the option is on. Send <c>true</c> in a request to turn it on. Apple has been seen
    /// leaving this out of a response for an option that is on, so only <c>false</c> means off.
    /// </summary>
    [JsonPropertyName("enabled")]
    public bool? Enabled { get; set; }

    /// <summary>
    /// Whether a wildcard bundle ID can have the option.
    /// </summary>
    [JsonPropertyName("supportsWildcard")]
    public bool? SupportsWildcard { get; set; }
}
