using System;
using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes that describe a Beta Recruitment Criteria resource.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/betarecruitmentcriterion/attributes-data.dictionary"/>
public sealed class BetaRecruitmentCriterionAttributes
{
    /// <summary>
    /// When the criteria last changed.
    /// </summary>
    [JsonPropertyName("lastModifiedDate")]
    public DateTimeOffset? LastModifiedDate { get; set; }

    /// <summary>
    /// The devices the link accepts, one filter for each kind.
    /// </summary>
    [JsonPropertyName("deviceFamilyOsVersionFilters")]
    public DeviceFamilyOsVersionFilter[]? DeviceFamilyOsVersionFilters { get; set; }
}
