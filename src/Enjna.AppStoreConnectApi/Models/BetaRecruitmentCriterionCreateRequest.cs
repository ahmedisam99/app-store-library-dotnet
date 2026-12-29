using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The request body you use to limit the public link of a beta group to certain devices.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/betarecruitmentcriterioncreaterequest"/>
public sealed class BetaRecruitmentCriterionCreateRequest
{
    /// <summary>
    /// The resource data. This member is required.
    /// </summary>
    [JsonPropertyName("data")]
    public required BetaRecruitmentCriterionCreateRequestData Data { get; set; }
}
