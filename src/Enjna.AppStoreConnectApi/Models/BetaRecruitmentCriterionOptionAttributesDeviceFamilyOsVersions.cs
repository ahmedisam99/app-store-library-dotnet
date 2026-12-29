using System.Text.Json.Serialization;
using Enjna.AppStoreConnectApi.Models.Enums;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// A kind of device that recruitment criteria can name, and the versions to choose from.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/betarecruitmentcriterionoption/attributes-data.dictionary/devicefamilyosversions-data.dictionary"/>
public sealed class BetaRecruitmentCriterionOptionAttributesDeviceFamilyOsVersions
{
    /// <summary>
    /// The kind of device.
    /// </summary>
    [JsonPropertyName("deviceFamily")]
    public DeviceFamily? DeviceFamily { get; set; }

    /// <summary>
    /// The versions of its operating system.
    /// </summary>
    [JsonPropertyName("osVersions")]
    public string[]? OsVersions { get; set; }
}
