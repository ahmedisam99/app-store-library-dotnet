using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The relationships of the request body that tells App Review how to try an App Clip.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appclipappstorereviewdetailcreaterequest/data-data.dictionary/relationships-data.dictionary"/>
public sealed class AppClipAppStoreReviewDetailCreateRequestDataRelationships
{
    /// <summary>
    /// The experience the links are for, of type <c>appClipDefaultExperiences</c>. This
    /// relationship is required.
    /// </summary>
    [JsonPropertyName("appClipDefaultExperience")]
    public required RelationshipDeclaration AppClipDefaultExperience { get; set; }
}
