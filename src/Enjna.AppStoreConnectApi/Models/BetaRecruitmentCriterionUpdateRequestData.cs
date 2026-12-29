using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data element of the request body that changes recruitment criteria.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/betarecruitmentcriterionupdaterequest/data-data.dictionary"/>
public sealed class BetaRecruitmentCriterionUpdateRequestData
{
    /// <summary>
    /// The resource type. The value is always <c>betaRecruitmentCriteria</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "betaRecruitmentCriteria";

    /// <summary>
    /// The opaque resource ID of the recruitment criteria to change. This member is required.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id { get; set; }

    /// <summary>
    /// The attributes to change. Leave an attribute unset to keep its current value. This member is
    /// required.
    /// </summary>
    [JsonPropertyName("attributes")]
    public required BetaRecruitmentCriterionUpdateRequestDataAttributes Attributes { get; set; }
}
