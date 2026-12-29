using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data element of the request body that creates a custom product page.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appcustomproductpagecreaterequest/data-data.dictionary"/>
public sealed class AppCustomProductPageCreateRequestData
{
    /// <summary>
    /// The resource type. The value is always <c>appCustomProductPages</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "appCustomProductPages";

    /// <summary>
    /// The attributes that describe the page to create. This member is required.
    /// </summary>
    [JsonPropertyName("attributes")]
    public required AppCustomProductPageCreateRequestDataAttributes Attributes { get; set; }

    /// <summary>
    /// The relationships to other resources that you set with this request. This member is
    /// required.
    /// </summary>
    [JsonPropertyName("relationships")]
    public required AppCustomProductPageCreateRequestDataRelationships Relationships { get; set; }
}
