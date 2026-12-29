using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data element of the request body that reserves the header image of a default App Clip
/// experience.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appclipheaderimagecreaterequest/data-data.dictionary"/>
public sealed class AppClipHeaderImageCreateRequestData
{
    /// <summary>
    /// The resource type. The value is always <c>appClipHeaderImages</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "appClipHeaderImages";

    /// <summary>
    /// The attributes that describe the image to reserve. This member is required.
    /// </summary>
    [JsonPropertyName("attributes")]
    public required AppClipHeaderImageCreateRequestDataAttributes Attributes { get; set; }

    /// <summary>
    /// The relationships to other resources that you set with this request. This member is
    /// required.
    /// </summary>
    [JsonPropertyName("relationships")]
    public required AppClipHeaderImageCreateRequestDataRelationships Relationships { get; set; }
}
