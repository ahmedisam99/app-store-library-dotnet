using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data element of the request body that creates a custom product page version.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appcustomproductpageversioncreaterequest/data-data.dictionary"/>
public sealed class AppCustomProductPageVersionCreateRequestData
{
    /// <summary>
    /// The resource type. The value is always <c>appCustomProductPageVersions</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "appCustomProductPageVersions";

    /// <summary>
    /// The attributes that describe the version to create.
    /// </summary>
    [JsonPropertyName("attributes")]
    public AppCustomProductPageVersionCreateRequestDataAttributes? Attributes { get; set; }

    /// <summary>
    /// The relationships to other resources that you set with this request. This member is
    /// required.
    /// </summary>
    [JsonPropertyName("relationships")]
    public required AppCustomProductPageVersionCreateRequestDataRelationships Relationships { get; set; }
}
