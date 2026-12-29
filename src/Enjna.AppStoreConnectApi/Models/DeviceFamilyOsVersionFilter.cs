using System.Text.Json.Serialization;
using Enjna.AppStoreConnectApi.Models.Enums;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// A kind of device that a public link accepts, and the versions of its operating system.
/// </summary>
/// <remarks>
/// <see cref="AppStoreConnectAPIClient.ListBetaRecruitmentCriterionOptionsAsync"/> lists the
/// devices and versions you can choose from.
/// </remarks>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/devicefamilyosversionfilter"/>
public sealed class DeviceFamilyOsVersionFilter
{
    /// <summary>
    /// The kind of device. Set it in every filter you send.
    /// </summary>
    [JsonPropertyName("deviceFamily")]
    public DeviceFamily? DeviceFamily { get; set; }

    /// <summary>
    /// The oldest version the link accepts. Leave it out to have no lower limit.
    /// </summary>
    [JsonPropertyName("minimumOsInclusive")]
    public string? MinimumOsInclusive { get; set; }

    /// <summary>
    /// The newest version the link accepts. Leave it out to have no upper limit.
    /// </summary>
    [JsonPropertyName("maximumOsInclusive")]
    public string? MaximumOsInclusive { get; set; }
}
