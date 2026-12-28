using System.Text.Json.Serialization;
using Enjna.AppStoreConnectApi.Models.Enums;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes of the request body that creates a Game Center challenge.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecenterchallengecreaterequest/data-data.dictionary/attributes-data.dictionary"/>
public sealed class GameCenterChallengeCreateRequestDataAttributes
{
    /// <summary>
    /// The name of the challenge in App Store Connect, up to 40 letters and digits. Players never
    /// see it. This attribute is required.
    /// </summary>
    [JsonPropertyName("referenceName")]
    public required string ReferenceName { get; set; }

    /// <summary>
    /// The identifier your game uses for the challenge, in reverse-domain form. The identifier of a
    /// challenge that a group shares starts with <c>grp.</c>. This attribute is required.
    /// </summary>
    [JsonPropertyName("vendorIdentifier")]
    public required string VendorIdentifier { get; set; }

    /// <summary>
    /// What the players compete on. This attribute is required.
    /// </summary>
    [JsonPropertyName("challengeType")]
    public required GameCenterChallengeType ChallengeType { get; set; }

    /// <summary>
    /// Whether players can take on the challenge more than once.
    /// </summary>
    [JsonPropertyName("repeatable")]
    public bool? Repeatable { get; set; }
}
