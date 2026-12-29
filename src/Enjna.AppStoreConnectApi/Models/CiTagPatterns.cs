using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The tags that a start condition is for.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/citagpatterns"/>
public sealed class CiTagPatterns : CiWorkflowPart
{
    /// <summary>
    /// Whether it is for every tag. Send <c>true</c> without <see cref="Patterns"/>, or
    /// <c>false</c> with them.
    /// </summary>
    [JsonPropertyName("isAllMatch")]
    public bool? IsAllMatch { get; set; }

    /// <summary>
    /// The names it is for, if it isn't for every tag. It is enough that one matches.
    /// </summary>
    [JsonPropertyName("patterns")]
    public CiTagPatternsPatterns[]? Patterns { get; set; }
}
