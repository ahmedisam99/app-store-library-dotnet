using System.Text.Json.Serialization;
using Enjna.AppStoreConnectApi.Models.Enums;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes that describe a Test Results resource.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/citestresult/attributes-data.dictionary"/>
public sealed class CiTestResultAttributes
{
    /// <summary>
    /// The class that has the test.
    /// </summary>
    [JsonPropertyName("className")]
    public string? ClassName { get; set; }

    /// <summary>
    /// The name of the test.
    /// </summary>
    [JsonPropertyName("name")]
    public string? Name { get; set; }

    /// <summary>
    /// How the test ended, on all its devices together.
    /// </summary>
    [JsonPropertyName("status")]
    public CiTestStatus? Status { get; set; }

    /// <summary>
    /// Where the test is in the code, if Xcode Cloud knows.
    /// </summary>
    [JsonPropertyName("fileSource")]
    public FileLocation? FileSource { get; set; }

    /// <summary>
    /// What the test says, such as why it failed. It can have private data of your team, so think
    /// of who can read it before you log it.
    /// </summary>
    [JsonPropertyName("message")]
    public string? Message { get; set; }

    /// <summary>
    /// How the test ended on each device.
    /// </summary>
    [JsonPropertyName("destinationTestResults")]
    public CiTestResultAttributesDestinationTestResults[]? DestinationTestResults { get; set; }
}
