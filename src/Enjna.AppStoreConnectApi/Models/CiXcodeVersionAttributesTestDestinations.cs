using System.Text.Json.Serialization;
using Enjna.AppStoreConnectApi.Models.Enums;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// A device that a test action can run on, with the operating systems it can have.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/cixcodeversion/attributes-data.dictionary/testdestinations-data.dictionary"/>
public sealed class CiXcodeVersionAttributesTestDestinations
{
    /// <summary>
    /// The name of the simulated device, such as <c>iPhone 12</c>.
    /// </summary>
    [JsonPropertyName("deviceTypeName")]
    public string? DeviceTypeName { get; set; }

    /// <summary>
    /// The identifier of the simulated device, such as
    /// <c>com.apple.CoreSimulator.SimDeviceType.iPhone-12</c>.
    /// </summary>
    [JsonPropertyName("deviceTypeIdentifier")]
    public string? DeviceTypeIdentifier { get; set; }

    /// <summary>
    /// The operating systems the device can have.
    /// </summary>
    [JsonPropertyName("availableRuntimes")]
    public CiXcodeVersionAttributesTestDestinationsAvailableRuntimes[]? AvailableRuntimes { get; set; }

    /// <summary>
    /// Whether it is a simulated device or a Mac.
    /// </summary>
    [JsonPropertyName("kind")]
    public CiTestDestinationKind? Kind { get; set; }
}
