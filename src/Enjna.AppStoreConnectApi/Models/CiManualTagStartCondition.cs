using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// Lets people start a build of a tag by hand.
/// </summary>
/// <remarks>
/// People start it in Xcode or App Store Connect, and you with
/// <see cref="AppStoreConnectAPIClient.CreateCiBuildRunAsync"/>, which Apple counts as a manual
/// start too.
/// </remarks>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/cimanualtagstartcondition"/>
/// <seealso href="https://developer.apple.com/documentation/xcode/configuring-start-conditions"/>
public sealed class CiManualTagStartCondition : CiWorkflowPart
{
    /// <summary>
    /// The tags it is for. Set it in a request.
    /// </summary>
    [JsonPropertyName("source")]
    public CiTagPatterns? Source { get; set; }
}
