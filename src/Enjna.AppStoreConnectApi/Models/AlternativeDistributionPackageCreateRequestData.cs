using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data element of the request body that creates an alternative distribution package.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/alternativedistributionpackagecreaterequest/data-data.dictionary"/>
public sealed class AlternativeDistributionPackageCreateRequestData
{
    /// <summary>
    /// The resource type. The value is always <c>alternativeDistributionPackages</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "alternativeDistributionPackages";

    /// <summary>
    /// The relationships to other resources that you set with this request. This member is
    /// required.
    /// </summary>
    [JsonPropertyName("relationships")]
    public required AlternativeDistributionPackageCreateRequestDataRelationships Relationships { get; set; }
}
