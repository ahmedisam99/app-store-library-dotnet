using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes of the request body that changes a Game Center challenge.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecenterchallengeupdaterequest/data-data.dictionary/attributes-data.dictionary"/>
public sealed class GameCenterChallengeUpdateRequestDataAttributes : AttributeChangeSet
{
    /// <summary>
    /// The name of the challenge in App Store Connect, up to 40 letters and digits. Players never
    /// see it.
    /// </summary>
    [JsonPropertyName("referenceName")]
    public string? ReferenceName { get => Get<string?>(); set => Set(value); }

    /// <summary>
    /// Whether the challenge is archived.
    /// </summary>
    [JsonPropertyName("archived")]
    public bool? Archived { get => Get<bool?>(); set => Set(value); }

    /// <summary>
    /// Whether players can take on the challenge more than once.
    /// </summary>
    [JsonPropertyName("repeatable")]
    public bool? Repeatable { get => Get<bool?>(); set => Set(value); }
}
