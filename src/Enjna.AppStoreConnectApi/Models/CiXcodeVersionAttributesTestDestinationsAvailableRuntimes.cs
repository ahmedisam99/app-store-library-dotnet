using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// An operating system that a device can have.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/cixcodeversion/attributes-data.dictionary/testdestinations-data.dictionary/availableruntimes-data.dictionary"/>
public sealed class CiXcodeVersionAttributesTestDestinationsAvailableRuntimes
{
    /// <summary>
    /// The name of the operating system, such as <c>iOS 13.0</c>.
    /// </summary>
    [JsonPropertyName("runtimeName")]
    public string? RuntimeName { get; set; }

    /// <summary>
    /// The identifier of the operating system, such as
    /// <c>com.apple.CoreSimulator.SimRuntime.iOS-13-0</c>. For a Mac, Apple's example also has
    /// <c>builder</c>, for the macOS version of the workflow.
    /// </summary>
    [JsonPropertyName("runtimeIdentifier")]
    public string? RuntimeIdentifier { get; set; }
}
