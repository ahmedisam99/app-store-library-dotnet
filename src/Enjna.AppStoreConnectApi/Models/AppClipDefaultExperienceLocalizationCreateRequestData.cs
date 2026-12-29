using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data element of the request body that adds a language to a default App Clip experience.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appclipdefaultexperiencelocalizationcreaterequest/data-data.dictionary"/>
public sealed class AppClipDefaultExperienceLocalizationCreateRequestData
{
    /// <summary>
    /// The resource type. The value is always <c>appClipDefaultExperienceLocalizations</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "appClipDefaultExperienceLocalizations";

    /// <summary>
    /// The attributes that describe the localization. This member is required.
    /// </summary>
    [JsonPropertyName("attributes")]
    public required AppClipDefaultExperienceLocalizationCreateRequestDataAttributes Attributes { get; set; }

    /// <summary>
    /// The relationships to other resources that you set with this request. This member is
    /// required.
    /// </summary>
    [JsonPropertyName("relationships")]
    public required AppClipDefaultExperienceLocalizationCreateRequestDataRelationships Relationships { get; set; }
}
