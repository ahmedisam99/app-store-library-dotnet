using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The relationships of the request body that adds a language to app information.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appinfolocalizationcreaterequest/data-data.dictionary/relationships-data.dictionary"/>
public sealed class AppInfoLocalizationCreateRequestDataRelationships
{
    /// <summary>
    /// The app information to add the language to, of type <c>appInfos</c>. This relationship is
    /// required.
    /// </summary>
    [JsonPropertyName("appInfo")]
    public required RelationshipDeclaration AppInfo { get; set; }
}
