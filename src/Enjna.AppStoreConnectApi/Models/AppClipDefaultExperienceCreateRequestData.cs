using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data element of the request body that creates a default App Clip experience.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appclipdefaultexperiencecreaterequest/data-data.dictionary"/>
public sealed class AppClipDefaultExperienceCreateRequestData
{
    /// <summary>
    /// The resource type. The value is always <c>appClipDefaultExperiences</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "appClipDefaultExperiences";

    /// <summary>
    /// The attributes that describe the default App Clip experience. Leave them out when you create
    /// it from a template.
    /// </summary>
    [JsonPropertyName("attributes")]
    public AppClipDefaultExperienceCreateRequestDataAttributes? Attributes { get; set; }

    /// <summary>
    /// The relationships to other resources that you set with this request. This member is
    /// required.
    /// </summary>
    [JsonPropertyName("relationships")]
    public required AppClipDefaultExperienceCreateRequestDataRelationships Relationships { get; set; }
}
