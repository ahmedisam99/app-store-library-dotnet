using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data element of the request body that changes an in-app event localization.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appeventlocalizationupdaterequest/data-data.dictionary"/>
public sealed class AppEventLocalizationUpdateRequestData
{
    /// <summary>
    /// The resource type. The value is always <c>appEventLocalizations</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "appEventLocalizations";

    /// <summary>
    /// The opaque resource ID of the localization to change. This member is required.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id { get; set; }

    /// <summary>
    /// The attributes to change. Leave an attribute unset to keep its current value.
    /// </summary>
    [JsonPropertyName("attributes")]
    public AppEventLocalizationUpdateRequestDataAttributes? Attributes { get; set; }
}
