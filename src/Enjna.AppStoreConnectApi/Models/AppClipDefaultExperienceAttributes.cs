using System.Text.Json.Serialization;
using Enjna.AppStoreConnectApi.Models.Enums;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes that describe a Default App Clip Experiences resource.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appclipdefaultexperience/attributes-data.dictionary"/>
public sealed class AppClipDefaultExperienceAttributes
{
    /// <summary>
    /// The verb on the button of the App Clip card.
    /// </summary>
    [JsonPropertyName("action")]
    public AppClipAction? Action { get; set; }
}
