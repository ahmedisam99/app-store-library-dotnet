using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data element of the request body that changes or removes an advanced App Clip experience.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appclipadvancedexperienceupdaterequest/data-data.dictionary"/>
public sealed class AppClipAdvancedExperienceUpdateRequestData
{
    /// <summary>
    /// The resource type. The value is always <c>appClipAdvancedExperiences</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "appClipAdvancedExperiences";

    /// <summary>
    /// The opaque resource ID of the advanced App Clip experience to change. This member is
    /// required.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id { get; set; }

    /// <summary>
    /// The attributes to change. Leave an attribute unset to keep its current value.
    /// </summary>
    [JsonPropertyName("attributes")]
    public AppClipAdvancedExperienceUpdateRequestDataAttributes? Attributes { get; set; }

    /// <summary>
    /// The relationships to change. Leave one unset to keep it as it is.
    /// </summary>
    [JsonPropertyName("relationships")]
    public AppClipAdvancedExperienceUpdateRequestDataRelationships? Relationships { get; set; }
}
