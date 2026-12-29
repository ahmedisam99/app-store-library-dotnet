using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// Lets people start a build of a pull request by hand.
/// </summary>
/// <remarks>
/// People start it in Xcode or App Store Connect, and you with
/// <see cref="AppStoreConnectAPIClient.CreateCiBuildRunAsync"/>, which Apple counts as a manual
/// start too.
/// </remarks>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/cimanualpullrequeststartcondition"/>
/// <seealso href="https://developer.apple.com/documentation/xcode/configuring-start-conditions"/>
public sealed class CiManualPullRequestStartCondition : CiWorkflowPart
{
    /// <summary>
    /// The branches that a pull request comes from. Set it in a request.
    /// </summary>
    [JsonPropertyName("source")]
    public CiBranchPatterns? Source { get; set; }

    /// <summary>
    /// The branches that a pull request goes into. Set it in a request.
    /// </summary>
    [JsonPropertyName("destination")]
    public CiBranchPatterns? Destination { get; set; }
}
