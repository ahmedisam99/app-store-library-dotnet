using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data element of the request body that changes app information in one language.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appinfolocalizationupdaterequest/data-data.dictionary"/>
public sealed class AppInfoLocalizationUpdateRequestData
{
    /// <summary>
    /// The resource type. The value is always <c>appInfoLocalizations</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "appInfoLocalizations";

    /// <summary>
    /// The opaque resource ID of the app info localization to change. This member is required.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id { get; set; }

    /// <summary>
    /// The attributes to change. Leave an attribute unset to keep its current value.
    /// </summary>
    [JsonPropertyName("attributes")]
    public AppInfoLocalizationUpdateRequestDataAttributes? Attributes { get; set; }
}
