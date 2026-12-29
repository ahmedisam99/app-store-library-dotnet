using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data element of the request body that adds an alternative distribution domain.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/alternativedistributiondomaincreaterequest/data-data.dictionary"/>
public sealed class AlternativeDistributionDomainCreateRequestData
{
    /// <summary>
    /// The resource type. The value is always <c>alternativeDistributionDomains</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "alternativeDistributionDomains";

    /// <summary>
    /// The attributes to set. This member is required.
    /// </summary>
    [JsonPropertyName("attributes")]
    public required AlternativeDistributionDomainCreateRequestDataAttributes Attributes { get; set; }
}
