using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data element of the request body that changes the text of a default App Clip experience in
/// one language.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appclipdefaultexperiencelocalizationupdaterequest/data-data.dictionary"/>
public sealed class AppClipDefaultExperienceLocalizationUpdateRequestData
{
    /// <summary>
    /// The resource type. The value is always <c>appClipDefaultExperienceLocalizations</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "appClipDefaultExperienceLocalizations";

    /// <summary>
    /// The opaque resource ID of the localization to change. This member is required.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id { get; set; }

    /// <summary>
    /// The attributes to change. This member is required.
    /// </summary>
    [JsonPropertyName("attributes")]
    public required AppClipDefaultExperienceLocalizationUpdateRequestDataAttributes Attributes { get; set; }
}
