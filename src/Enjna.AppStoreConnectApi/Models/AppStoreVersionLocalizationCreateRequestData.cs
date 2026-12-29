using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data element of the request body that creates an App Store version localization.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appstoreversionlocalizationcreaterequest/data-data.dictionary"/>
public sealed class AppStoreVersionLocalizationCreateRequestData
{
    /// <summary>
    /// The resource type. The value is always <c>appStoreVersionLocalizations</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "appStoreVersionLocalizations";

    /// <summary>
    /// The attributes that describe the App Store version localization to create. This member is
    /// required.
    /// </summary>
    [JsonPropertyName("attributes")]
    public required AppStoreVersionLocalizationCreateRequestDataAttributes Attributes { get; set; }

    /// <summary>
    /// The relationships to other resources that you set with this request. This member is
    /// required.
    /// </summary>
    [JsonPropertyName("relationships")]
    public required AppStoreVersionLocalizationCreateRequestDataRelationships Relationships { get; set; }
}
