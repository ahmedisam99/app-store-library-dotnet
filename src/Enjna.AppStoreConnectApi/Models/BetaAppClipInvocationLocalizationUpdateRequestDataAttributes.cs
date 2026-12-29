using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes of the request body that changes the title of a link that testers open an App
/// Clip with.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/betaappclipinvocationlocalizationupdaterequest/data-data.dictionary/attributes-data.dictionary"/>
public sealed class BetaAppClipInvocationLocalizationUpdateRequestDataAttributes : AttributeChangeSet
{
    /// <summary>
    /// The title that testers see in the App Clips section of the build in the TestFlight app.
    /// </summary>
    [JsonPropertyName("title")]
    public string? Title { get => Get<string?>(); set => Set(value); }
}
