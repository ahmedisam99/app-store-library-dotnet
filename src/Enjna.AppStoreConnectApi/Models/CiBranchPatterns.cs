using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The branches that a start condition is for.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/cibranchpatterns"/>
public sealed class CiBranchPatterns : CiWorkflowPart
{
    /// <summary>
    /// Whether it is for every branch. Send <c>true</c> without <see cref="Patterns"/>, or
    /// <c>false</c> with them.
    /// </summary>
    [JsonPropertyName("isAllMatch")]
    public bool? IsAllMatch { get; set; }

    /// <summary>
    /// The names it is for, if it isn't for every branch. It is enough that one matches.
    /// </summary>
    [JsonPropertyName("patterns")]
    public CiBranchPatternsPatterns[]? Patterns { get; set; }
}
