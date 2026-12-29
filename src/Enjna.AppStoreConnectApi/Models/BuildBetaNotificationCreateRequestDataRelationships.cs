using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The relationships of the request body that notifies the testers of a build.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/buildbetanotificationcreaterequest/data-data.dictionary/relationships-data.dictionary"/>
public sealed class BuildBetaNotificationCreateRequestDataRelationships
{
    /// <summary>
    /// The build that is available, of type <c>builds</c>. This relationship is required.
    /// </summary>
    [JsonPropertyName("build")]
    public required RelationshipDeclaration Build { get; set; }
}
