using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data element of the request body that adds a language to what testers read about an app.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/betaapplocalizationcreaterequest/data-data.dictionary"/>
public sealed class BetaAppLocalizationCreateRequestData
{
    /// <summary>
    /// The resource type. The value is always <c>betaAppLocalizations</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "betaAppLocalizations";

    /// <summary>
    /// The attributes to set. This member is required.
    /// </summary>
    [JsonPropertyName("attributes")]
    public required BetaAppLocalizationCreateRequestDataAttributes Attributes { get; set; }

    /// <summary>
    /// The relationships to other resources that you set with this request. This member is
    /// required.
    /// </summary>
    [JsonPropertyName("relationships")]
    public required BetaAppLocalizationCreateRequestDataRelationships Relationships { get; set; }
}
