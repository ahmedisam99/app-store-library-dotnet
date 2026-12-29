using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes that describe a Beta Recruitment Criterion Options resource.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/betarecruitmentcriterionoption/attributes-data.dictionary"/>
public sealed class BetaRecruitmentCriterionOptionAttributes
{
    /// <summary>
    /// The kinds of device, each with its versions.
    /// </summary>
    [JsonPropertyName("deviceFamilyOsVersions")]
    public BetaRecruitmentCriterionOptionAttributesDeviceFamilyOsVersions[]? DeviceFamilyOsVersions { get; set; }
}
