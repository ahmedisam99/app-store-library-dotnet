using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes of the request body that changes a link that testers open an App Clip with.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/betaappclipinvocationupdaterequest/data-data.dictionary/attributes-data.dictionary"/>
public sealed class BetaAppClipInvocationUpdateRequestDataAttributes : AttributeChangeSet
{
    /// <summary>
    /// The link to open the App Clip with. The domain of the link has to be associated with the App
    /// Clip, as for the link of an advanced experience.
    /// </summary>
    [JsonPropertyName("url")]
    public string? Url { get => Get<string?>(); set => Set(value); }
}
