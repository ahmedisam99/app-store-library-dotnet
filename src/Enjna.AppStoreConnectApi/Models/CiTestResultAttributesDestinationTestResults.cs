using System.Text.Json.Serialization;
using Enjna.AppStoreConnectApi.Models.Enums;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// How a test ended on one device.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/citestresult/attributes-data.dictionary/destinationtestresults-data.dictionary"/>
public sealed class CiTestResultAttributesDestinationTestResults
{
    /// <summary>
    /// The ID of this result.
    /// </summary>
    [JsonPropertyName("uuid")]
    public string? Uuid { get; set; }

    /// <summary>
    /// The name of the device, such as <c>iPhone X</c>.
    /// </summary>
    [JsonPropertyName("deviceName")]
    public string? DeviceName { get; set; }

    /// <summary>
    /// The version of its operating system, such as <c>11.4.1</c>.
    /// </summary>
    [JsonPropertyName("osVersion")]
    public string? OsVersion { get; set; }

    /// <summary>
    /// How the test ended on it.
    /// </summary>
    [JsonPropertyName("status")]
    public CiTestStatus? Status { get; set; }

    /// <summary>
    /// How long the test took. Apple doesn't say in what.
    /// </summary>
    [JsonPropertyName("duration")]
    public double? Duration { get; set; }
}
