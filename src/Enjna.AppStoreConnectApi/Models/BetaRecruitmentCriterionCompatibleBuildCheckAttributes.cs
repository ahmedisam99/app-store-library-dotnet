using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes that describe a Beta Recruitment Criterion Compatible Build Checks resource.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/betarecruitmentcriterioncompatiblebuildcheck/attributes-data.dictionary"/>
public sealed class BetaRecruitmentCriterionCompatibleBuildCheckAttributes
{
    /// <summary>
    /// Whether at least one build of the group works on a device the criteria accept.
    /// </summary>
    [JsonPropertyName("hasCompatibleBuild")]
    public bool? HasCompatibleBuild { get; set; }
}
