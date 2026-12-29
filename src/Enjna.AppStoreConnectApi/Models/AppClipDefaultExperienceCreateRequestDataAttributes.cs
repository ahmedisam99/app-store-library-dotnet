using System.Text.Json.Serialization;
using Enjna.AppStoreConnectApi.Models.Enums;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes of the request body that creates a default App Clip experience.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appclipdefaultexperiencecreaterequest/data-data.dictionary/attributes-data.dictionary"/>
public sealed class AppClipDefaultExperienceCreateRequestDataAttributes
{
    /// <summary>
    /// The verb on the button of the App Clip card. The experience needs one before you submit the
    /// version to App Review.
    /// </summary>
    [JsonPropertyName("action")]
    public AppClipAction? Action { get; set; }
}
