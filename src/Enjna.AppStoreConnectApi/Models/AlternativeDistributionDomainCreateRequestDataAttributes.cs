using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes of the request body that adds an alternative distribution domain.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/alternativedistributiondomaincreaterequest/data-data.dictionary/attributes-data.dictionary"/>
public sealed class AlternativeDistributionDomainCreateRequestDataAttributes
{
    /// <summary>
    /// The base domain of your website, such as <c>example.com</c>, without <c>https://</c>.
    /// Apple's guide to install links shows a page on a subdomain of it, such as
    /// <c>shop.example.com</c>. This attribute is required.
    /// </summary>
    [JsonPropertyName("domain")]
    public required string Domain { get; set; }

    /// <summary>
    /// Your own name for the domain. This attribute is required.
    /// </summary>
    [JsonPropertyName("referenceName")]
    public required string ReferenceName { get; set; }
}
