using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The name of a tag, or how it starts.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/citagpatterns/patterns-data.dictionary"/>
public sealed class CiTagPatternsPatterns : CiWorkflowPart
{
    /// <summary>
    /// The name of the tag, or how it starts. It is case-sensitive, and it isn't a wildcard:
    /// <c>release/*</c> doesn't stand for every tag in <c>release/</c>.
    /// </summary>
    [JsonPropertyName("pattern")]
    public string? Pattern { get; set; }

    /// <summary>
    /// <c>true</c> for every tag that starts with <see cref="Pattern"/>, or <c>false</c> for only
    /// the tag with exactly that name.
    /// </summary>
    [JsonPropertyName("isPrefix")]
    public bool? IsPrefix { get; set; }
}
