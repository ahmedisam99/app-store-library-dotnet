using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data element of the request body that creates a Game Center app version.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecenterappversioncreaterequest/data-data.dictionary"/>
public sealed class GameCenterAppVersionCreateRequestData
{
    /// <summary>
    /// The resource type. The value is always <c>gameCenterAppVersions</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "gameCenterAppVersions";

    /// <summary>
    /// The relationships to other resources that you set with this request. This member is
    /// required.
    /// </summary>
    [JsonPropertyName("relationships")]
    public required GameCenterAppVersionCreateRequestDataRelationships Relationships { get; set; }
}
