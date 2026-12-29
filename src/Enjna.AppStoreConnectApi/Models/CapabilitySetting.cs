using System.Text.Json.Serialization;
using Enjna.AppStoreConnectApi.Models.Enums;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// A setting of a capability.
/// </summary>
/// <remarks>
/// In a request, a setting needs only its <see cref="Key"/> and its <see cref="Options"/>. The type
/// has no required members, since Apple also uses it in responses.
/// </remarks>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/capabilitysetting"/>
public sealed class CapabilitySetting
{
    /// <summary>
    /// Which setting it is. Send it in a request.
    /// </summary>
    [JsonPropertyName("key")]
    public CapabilitySettingKey? Key { get; set; }

    /// <summary>
    /// The name of the setting.
    /// </summary>
    [JsonPropertyName("name")]
    public string? Name { get; set; }

    /// <summary>
    /// What the setting is for.
    /// </summary>
    [JsonPropertyName("description")]
    public string? Description { get; set; }

    /// <summary>
    /// Whether the setting is on by default.
    /// </summary>
    [JsonPropertyName("enabledByDefault")]
    public bool? EnabledByDefault { get; set; }

    /// <summary>
    /// Whether the setting is visible. Apple doesn't say where.
    /// </summary>
    [JsonPropertyName("visible")]
    public bool? Visible { get; set; }

    /// <summary>
    /// How many of the options can be on.
    /// </summary>
    [JsonPropertyName("allowedInstances")]
    public CapabilitySettingAllowedInstances? AllowedInstances { get; set; }

    /// <summary>
    /// The smallest number of options that have to be on.
    /// </summary>
    [JsonPropertyName("minInstances")]
    public int? MinInstances { get; set; }

    /// <summary>
    /// The options of the setting. Send the ones to turn on in a request.
    /// </summary>
    [JsonPropertyName("options")]
    public CapabilityOption[]? Options { get; set; }
}
