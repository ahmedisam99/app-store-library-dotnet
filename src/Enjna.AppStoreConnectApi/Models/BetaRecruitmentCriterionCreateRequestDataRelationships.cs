using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The relationships of the request body that limits the public link of a beta group.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/betarecruitmentcriterioncreaterequest/data-data.dictionary/relationships-data.dictionary"/>
public sealed class BetaRecruitmentCriterionCreateRequestDataRelationships
{
    /// <summary>
    /// The beta group whose public link to limit, of type <c>betaGroups</c>. This relationship is
    /// required.
    /// </summary>
    [JsonPropertyName("betaGroup")]
    public required RelationshipDeclaration BetaGroup { get; set; }
}
