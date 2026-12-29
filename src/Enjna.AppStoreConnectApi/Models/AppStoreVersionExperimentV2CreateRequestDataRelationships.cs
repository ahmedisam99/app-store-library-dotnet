using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The relationships of the request body that creates an App Store version experiment.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appstoreversionexperimentv2createrequest/data-data.dictionary/relationships-data.dictionary"/>
public sealed class AppStoreVersionExperimentV2CreateRequestDataRelationships
{
    /// <summary>
    /// The app whose product page to test, of type <c>apps</c>. This relationship is required.
    /// </summary>
    [JsonPropertyName("app")]
    public required RelationshipDeclaration App { get; set; }
}
