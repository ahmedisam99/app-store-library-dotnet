using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data element of the request body that changes what testers read about an app in one
/// language.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/betaapplocalizationupdaterequest/data-data.dictionary"/>
public sealed class BetaAppLocalizationUpdateRequestData
{
    /// <summary>
    /// The resource type. The value is always <c>betaAppLocalizations</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "betaAppLocalizations";

    /// <summary>
    /// The opaque resource ID of the localization to change. This member is required.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id { get; set; }

    /// <summary>
    /// The attributes to change. Leave an attribute unset to keep its current value. This member is
    /// required.
    /// </summary>
    [JsonPropertyName("attributes")]
    public required BetaAppLocalizationUpdateRequestDataAttributes Attributes { get; set; }
}
