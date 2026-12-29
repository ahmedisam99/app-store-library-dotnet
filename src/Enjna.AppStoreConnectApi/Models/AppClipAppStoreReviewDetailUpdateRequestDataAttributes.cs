using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes of the request body that changes how App Review can try an App Clip.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appclipappstorereviewdetailupdaterequest/data-data.dictionary/attributes-data.dictionary"/>
public sealed class AppClipAppStoreReviewDetailUpdateRequestDataAttributes : AttributeChangeSet
{
    /// <summary>
    /// The links that App Review opens to try the App Clip, in place of all the ones it has. Send
    /// the whole links. Apple's help allows up to three, each for something else the App Clip does.
    /// </summary>
    [JsonPropertyName("invocationUrls")]
    public string[]? InvocationUrls { get => Get<string[]?>(); set => Set(value); }
}
