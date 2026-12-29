using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes of the request body that changes recruitment criteria.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/betarecruitmentcriterionupdaterequest/data-data.dictionary/attributes-data.dictionary"/>
public sealed class BetaRecruitmentCriterionUpdateRequestDataAttributes : AttributeChangeSet
{
    /// <summary>
    /// The devices the link accepts, one filter for each kind. Send every filter you want to keep.
    /// To accept every device, delete the criteria instead.
    /// </summary>
    [JsonPropertyName("deviceFamilyOsVersionFilters")]
    public DeviceFamilyOsVersionFilter[]? DeviceFamilyOsVersionFilters { get => Get<DeviceFamilyOsVersionFilter[]?>(); set => Set(value); }
}
