using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes of the request body that changes a Game Center app version.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecenterappversionupdaterequest/data-data.dictionary/attributes-data.dictionary"/>
public sealed class GameCenterAppVersionUpdateRequestDataAttributes : AttributeChangeSet
{
    /// <summary>
    /// Whether Game Center is enabled for the version.
    /// </summary>
    [JsonPropertyName("enabled")]
    public bool? Enabled { get => Get<bool?>(); set => Set(value); }
}
