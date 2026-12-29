using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The relationships of the request body that creates an App Store review detail.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appstorereviewdetailcreaterequest/data-data.dictionary/relationships-data.dictionary"/>
public sealed class AppStoreReviewDetailCreateRequestDataRelationships
{
    /// <summary>
    /// The App Store version the details are for, of type <c>appStoreVersions</c>. This
    /// relationship is required.
    /// </summary>
    [JsonPropertyName("appStoreVersion")]
    public required RelationshipDeclaration AppStoreVersion { get; set; }
}
