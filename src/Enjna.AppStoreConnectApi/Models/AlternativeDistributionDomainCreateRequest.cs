using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The request body you use to add an alternative distribution domain.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/alternativedistributiondomaincreaterequest"/>
public sealed class AlternativeDistributionDomainCreateRequest
{
    /// <summary>
    /// The resource data. This member is required.
    /// </summary>
    [JsonPropertyName("data")]
    public required AlternativeDistributionDomainCreateRequestData Data { get; set; }
}
