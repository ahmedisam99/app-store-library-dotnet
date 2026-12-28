using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes of the request body that renames a Game Center group.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecentergroupupdaterequest/data-data.dictionary/attributes-data.dictionary"/>
public sealed class GameCenterGroupUpdateRequestDataAttributes : AttributeChangeSet
{
    /// <summary>
    /// The new name of the group in App Store Connect. Players never see it.
    /// </summary>
    [JsonPropertyName("referenceName")]
    public string? ReferenceName { get => Get<string?>(); set => Set(value); }
}
