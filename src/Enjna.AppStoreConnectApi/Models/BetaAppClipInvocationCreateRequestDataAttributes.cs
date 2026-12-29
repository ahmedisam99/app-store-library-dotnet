using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes of the request body that gives testers a link that opens an App Clip.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/betaappclipinvocationcreaterequest/data-data.dictionary/attributes-data.dictionary"/>
public sealed class BetaAppClipInvocationCreateRequestDataAttributes
{
    /// <summary>
    /// The link to open the App Clip with. The domain of the link has to be associated with the App
    /// Clip, as for the link of an advanced experience. This attribute is required.
    /// </summary>
    [JsonPropertyName("url")]
    public required string Url { get; set; }
}
