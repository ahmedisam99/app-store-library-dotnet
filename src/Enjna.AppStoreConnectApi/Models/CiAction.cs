using System.Text.Json.Serialization;
using Enjna.AppStoreConnectApi.Models.Enums;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// A step of a workflow, such as running the tests or archiving the app.
/// </summary>
/// <remarks>
/// In a request, Apple's example of an archive has everything here except
/// <see cref="Destination"/>, <see cref="BuildDistributionAudience"/> and
/// <see cref="TestConfiguration"/>. Apple doesn't say which members each kind of action needs. This
/// type has no required ones, since Apple also uses it in responses.
/// </remarks>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/ciaction"/>
/// <seealso href="https://developer.apple.com/documentation/xcode/configuring-your-xcode-cloud-workflow-s-actions"/>
public sealed class CiAction : CiWorkflowPart
{
    /// <summary>
    /// The name of the action, such as <c>Archive iOS</c>.
    /// </summary>
    [JsonPropertyName("name")]
    public string? Name { get; set; }

    /// <summary>
    /// What the action does.
    /// </summary>
    [JsonPropertyName("actionType")]
    public CiActionType? ActionType { get; set; }

    /// <summary>
    /// What the action builds for. In Apple's example, an archive has none.
    /// </summary>
    [JsonPropertyName("destination")]
    public CiActionDestination? Destination { get; set; }

    /// <summary>
    /// For an archive, who can get the build. Xcode calls it Deployment Preparation. Without it,
    /// the build can't go to TestFlight or the App Store.
    /// </summary>
    [JsonPropertyName("buildDistributionAudience")]
    public BuildAudienceType? BuildDistributionAudience { get; set; }

    /// <summary>
    /// What a test action tests, and on which devices. Set it only for a test action.
    /// </summary>
    [JsonPropertyName("testConfiguration")]
    public CiActionTestConfiguration? TestConfiguration { get; set; }

    /// <summary>
    /// The name of the scheme in your Xcode project.
    /// </summary>
    [JsonPropertyName("scheme")]
    public string? Scheme { get; set; }

    /// <summary>
    /// The platform the action builds for.
    /// </summary>
    [JsonPropertyName("platform")]
    public CiActionPlatform? Platform { get; set; }

    /// <summary>
    /// Whether the build fails when the action does.
    /// </summary>
    [JsonPropertyName("isRequiredToPass")]
    public bool? IsRequiredToPass { get; set; }
}
