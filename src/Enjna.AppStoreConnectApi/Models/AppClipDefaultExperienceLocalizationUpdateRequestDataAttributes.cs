using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes of the request body that changes the text of a default App Clip experience in one
/// language.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appclipdefaultexperiencelocalizationupdaterequest/data-data.dictionary/attributes-data.dictionary"/>
public sealed class AppClipDefaultExperienceLocalizationUpdateRequestDataAttributes : AttributeChangeSet
{
    /// <summary>
    /// The text under the title of the App Clip card. Apple asks for no more than 56 characters.
    /// </summary>
    [JsonPropertyName("subtitle")]
    public string? Subtitle { get => Get<string?>(); set => Set(value); }
}
