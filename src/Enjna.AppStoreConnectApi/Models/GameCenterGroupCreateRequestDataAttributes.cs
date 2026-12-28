using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes of the request body that creates a Game Center group.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecentergroupcreaterequest/data-data.dictionary/attributes-data.dictionary"/>
public sealed class GameCenterGroupCreateRequestDataAttributes
{
    /// <summary>
    /// The name of the group in App Store Connect. Players never see it.
    /// </summary>
    [JsonPropertyName("referenceName")]
    public string? ReferenceName { get; set; }
}
