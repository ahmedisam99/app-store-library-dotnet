using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data element of the request body that adds a language to app information.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appinfolocalizationcreaterequest/data-data.dictionary"/>
public sealed class AppInfoLocalizationCreateRequestData
{
    /// <summary>
    /// The resource type. The value is always <c>appInfoLocalizations</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "appInfoLocalizations";

    /// <summary>
    /// The attributes that describe the localization to create. This member is required.
    /// </summary>
    [JsonPropertyName("attributes")]
    public required AppInfoLocalizationCreateRequestDataAttributes Attributes { get; set; }

    /// <summary>
    /// The relationships to other resources that you set with this request. This member is
    /// required.
    /// </summary>
    [JsonPropertyName("relationships")]
    public required AppInfoLocalizationCreateRequestDataRelationships Relationships { get; set; }
}
