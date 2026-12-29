using System.Text.Json.Serialization;
using Enjna.AppStoreConnectApi.Models.Enums;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// What a test action tests, and on which devices.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/ciaction/testconfiguration-data.dictionary"/>
public sealed class CiActionTestConfiguration : CiWorkflowPart
{
    /// <summary>
    /// Whether to run the tests of the scheme or of a test plan.
    /// </summary>
    [JsonPropertyName("kind")]
    public CiActionTestConfigurationKind? Kind { get; set; }

    /// <summary>
    /// The name of the test plan, if <see cref="Kind"/> is
    /// <see cref="CiActionTestConfigurationKind.SpecificTestPlans"/>.
    /// </summary>
    [JsonPropertyName("testPlanName")]
    public string? TestPlanName { get; set; }

    /// <summary>
    /// The devices to run the tests on. The Xcode version of the workflow decides which there are,
    /// and <see cref="CiXcodeVersionAttributes.TestDestinations"/> lists them. More devices take
    /// more compute time.
    /// </summary>
    [JsonPropertyName("testDestinations")]
    public CiTestDestination[]? TestDestinations { get; set; }
}
