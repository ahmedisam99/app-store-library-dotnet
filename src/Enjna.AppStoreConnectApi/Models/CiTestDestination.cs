using System.Text.Json.Serialization;
using Enjna.AppStoreConnectApi.Models.Enums;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// A device that a test action runs the tests on.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/citestdestination"/>
public sealed class CiTestDestination : CiWorkflowPart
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
    /// The name of the operating system, such as <c>iOS 13.0</c>.
    /// </summary>
    [JsonPropertyName("runtimeName")]
    public string? RuntimeName { get; set; }

    /// <summary>
    /// The identifier of the operating system, such as
    /// <c>com.apple.CoreSimulator.SimRuntime.iOS-13-0</c>.
    /// </summary>
    [JsonPropertyName("runtimeIdentifier")]
    public string? RuntimeIdentifier { get; set; }

    /// <summary>
    /// Whether it is a simulated device or a Mac.
    /// </summary>
    [JsonPropertyName("kind")]
    public CiTestDestinationKind? Kind { get; set; }
}
