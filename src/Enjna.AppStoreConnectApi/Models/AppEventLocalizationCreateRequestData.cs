using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data element of the request body that adds a language to an in-app event.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appeventlocalizationcreaterequest/data-data.dictionary"/>
public sealed class AppEventLocalizationCreateRequestData
{
    /// <summary>
    /// The resource type. The value is always <c>appEventLocalizations</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "appEventLocalizations";

    /// <summary>
    /// The attributes that describe the localization to create. This member is required.
    /// </summary>
    [JsonPropertyName("attributes")]
    public required AppEventLocalizationCreateRequestDataAttributes Attributes { get; set; }

    /// <summary>
    /// The relationships to other resources that you set with this request. This member is
    /// required.
    /// </summary>
    [JsonPropertyName("relationships")]
    public required AppEventLocalizationCreateRequestDataRelationships Relationships { get; set; }
}
