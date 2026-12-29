using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes of the request body that tells App Review how to try an App Clip.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appclipappstorereviewdetailcreaterequest/data-data.dictionary/attributes-data.dictionary"/>
public sealed class AppClipAppStoreReviewDetailCreateRequestDataAttributes
{
    /// <summary>
    /// The links that App Review opens to try the App Clip. Send the whole links. Apple's help
    /// allows up to three, each for something else the App Clip does. This attribute is required.
    /// </summary>
    [JsonPropertyName("invocationUrls")]
    public required string[] InvocationUrls { get; set; }
}
