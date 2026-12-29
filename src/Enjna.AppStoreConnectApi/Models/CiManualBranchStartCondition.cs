using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// Lets people start a build of a branch by hand.
/// </summary>
/// <remarks>
/// People start it in Xcode or App Store Connect, and you with
/// <see cref="AppStoreConnectAPIClient.CreateCiBuildRunAsync"/>, which Apple counts as a manual
/// start too.
/// </remarks>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/cimanualbranchstartcondition"/>
/// <seealso href="https://developer.apple.com/documentation/xcode/configuring-start-conditions"/>
public sealed class CiManualBranchStartCondition : CiWorkflowPart
{
    /// <summary>
    /// The branches it is for. Set it in a request.
    /// </summary>
    [JsonPropertyName("source")]
    public CiBranchPatterns? Source { get; set; }
}
