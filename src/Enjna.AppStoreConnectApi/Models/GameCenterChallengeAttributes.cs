using System.Text.Json.Serialization;
using Enjna.AppStoreConnectApi.Models.Enums;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes that describe a Game Center Challenges resource.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecenterchallenge/attributes-data.dictionary"/>
public sealed class GameCenterChallengeAttributes
{
    /// <summary>
    /// The name of the challenge in App Store Connect, up to 40 letters and digits. Players never
    /// see it.
    /// </summary>
    [JsonPropertyName("referenceName")]
    public string? ReferenceName { get; set; }

    /// <summary>
    /// The identifier your game uses for the challenge, in reverse-domain form. The identifier of a
    /// challenge that a group shares starts with <c>grp.</c>.
    /// </summary>
    [JsonPropertyName("vendorIdentifier")]
    public string? VendorIdentifier { get; set; }

    /// <summary>
    /// Whether the challenge is archived.
    /// </summary>
    [JsonPropertyName("archived")]
    public bool? Archived { get; set; }

    /// <summary>
    /// What the players compete on.
    /// </summary>
    [JsonPropertyName("challengeType")]
    public GameCenterChallengeType? ChallengeType { get; set; }

    /// <summary>
    /// Whether players can take on the challenge more than once.
    /// </summary>
    [JsonPropertyName("repeatable")]
    public bool? Repeatable { get; set; }
}
