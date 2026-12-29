using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The request body you use to change which devices the public link of a beta group accepts.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/betarecruitmentcriterionupdaterequest"/>
public sealed class BetaRecruitmentCriterionUpdateRequest
{
    /// <summary>
    /// The resource data. This member is required.
    /// </summary>
    [JsonPropertyName("data")]
    public required BetaRecruitmentCriterionUpdateRequestData Data { get; set; }
}
