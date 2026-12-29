using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data element of the request body that maps an Android app to an iOS app.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/androidtoiosappmappingdetailcreaterequest/data-data.dictionary"/>
public sealed class AndroidToIosAppMappingDetailCreateRequestData
{
    /// <summary>
    /// The resource type. The value is always <c>androidToIosAppMappingDetails</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "androidToIosAppMappingDetails";

    /// <summary>
    /// The attributes to set. This member is required.
    /// </summary>
    [JsonPropertyName("attributes")]
    public required AndroidToIosAppMappingDetailCreateRequestDataAttributes Attributes { get; set; }

    /// <summary>
    /// The relationships to other resources that you set with this request. This member is
    /// required.
    /// </summary>
    [JsonPropertyName("relationships")]
    public required AndroidToIosAppMappingDetailCreateRequestDataRelationships Relationships { get; set; }
}
