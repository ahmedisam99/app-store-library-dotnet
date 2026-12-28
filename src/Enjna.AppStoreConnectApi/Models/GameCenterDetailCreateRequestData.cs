using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The data element of the request body that creates a Game Center detail.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecenterdetailcreaterequest/data-data.dictionary"/>
public sealed class GameCenterDetailCreateRequestData
{
    /// <summary>
    /// The resource type. The value is always <c>gameCenterDetails</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "gameCenterDetails";

    /// <summary>
    /// The relationships to other resources that you set with this request. This member is
    /// required.
    /// </summary>
    [JsonPropertyName("relationships")]
    public required GameCenterDetailCreateRequestDataRelationships Relationships { get; set; }
}
