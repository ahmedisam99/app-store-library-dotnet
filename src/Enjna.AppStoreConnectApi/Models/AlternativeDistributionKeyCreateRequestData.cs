using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data element of the request body that adds an alternative distribution key.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/alternativedistributionkeycreaterequest/data-data.dictionary"/>
public sealed class AlternativeDistributionKeyCreateRequestData
{
    /// <summary>
    /// The resource type. The value is always <c>alternativeDistributionKeys</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "alternativeDistributionKeys";

    /// <summary>
    /// The attributes to set. This member is required.
    /// </summary>
    [JsonPropertyName("attributes")]
    public required AlternativeDistributionKeyCreateRequestDataAttributes Attributes { get; set; }

    /// <summary>
    /// The app the key is for. Without this, the key is for every app of your account that you
    /// distribute outside the App Store.
    /// </summary>
    [JsonPropertyName("relationships")]
    public AlternativeDistributionKeyCreateRequestDataRelationships? Relationships { get; set; }
}
