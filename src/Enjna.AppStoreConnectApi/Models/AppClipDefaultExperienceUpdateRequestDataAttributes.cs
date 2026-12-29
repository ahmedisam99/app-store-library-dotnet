using System.Text.Json.Serialization;
using Enjna.AppStoreConnectApi.Models.Enums;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes of the request body that changes a default App Clip experience.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appclipdefaultexperienceupdaterequest/data-data.dictionary/attributes-data.dictionary"/>
public sealed class AppClipDefaultExperienceUpdateRequestDataAttributes : AttributeChangeSet
{
    /// <summary>
    /// The verb on the button of the App Clip card.
    /// </summary>
    [JsonPropertyName("action")]
    public AppClipAction? Action { get => Get<AppClipAction?>(); set => Set(value); }
}
