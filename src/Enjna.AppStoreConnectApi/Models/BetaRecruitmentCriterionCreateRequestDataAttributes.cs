using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes of the request body that limits the public link of a beta group.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/betarecruitmentcriterioncreaterequest/data-data.dictionary/attributes-data.dictionary"/>
public sealed class BetaRecruitmentCriterionCreateRequestDataAttributes
{
    /// <summary>
    /// The devices the link accepts, one filter for each kind. This attribute is required.
    /// </summary>
    [JsonPropertyName("deviceFamilyOsVersionFilters")]
    public required DeviceFamilyOsVersionFilter[] DeviceFamilyOsVersionFilters { get; set; }
}
