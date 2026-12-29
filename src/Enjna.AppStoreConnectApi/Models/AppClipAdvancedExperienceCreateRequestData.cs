using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data element of the request body that creates an advanced App Clip experience.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appclipadvancedexperiencecreaterequest/data-data.dictionary"/>
public sealed class AppClipAdvancedExperienceCreateRequestData
{
    /// <summary>
    /// The resource type. The value is always <c>appClipAdvancedExperiences</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "appClipAdvancedExperiences";

    /// <summary>
    /// The attributes that describe the experience. This member is required.
    /// </summary>
    [JsonPropertyName("attributes")]
    public required AppClipAdvancedExperienceCreateRequestDataAttributes Attributes { get; set; }

    /// <summary>
    /// The relationships to other resources that you set with this request. This member is
    /// required.
    /// </summary>
    [JsonPropertyName("relationships")]
    public required AppClipAdvancedExperienceCreateRequestDataRelationships Relationships { get; set; }
}
