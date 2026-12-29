using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data element of the request body that limits the public link of a beta group.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/betarecruitmentcriterioncreaterequest/data-data.dictionary"/>
public sealed class BetaRecruitmentCriterionCreateRequestData
{
    /// <summary>
    /// The resource type. The value is always <c>betaRecruitmentCriteria</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "betaRecruitmentCriteria";

    /// <summary>
    /// The attributes to set. This member is required.
    /// </summary>
    [JsonPropertyName("attributes")]
    public required BetaRecruitmentCriterionCreateRequestDataAttributes Attributes { get; set; }

    /// <summary>
    /// The relationships to other resources that you set with this request. This member is
    /// required.
    /// </summary>
    [JsonPropertyName("relationships")]
    public required BetaRecruitmentCriterionCreateRequestDataRelationships Relationships { get; set; }
}
