using System.Collections.Generic;
using System.Text.Json.Serialization;
using Enjna.AppStoreConnectApi.Models.Enums;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes of the request body that creates a Game Center activity.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecenteractivitycreaterequest/data-data.dictionary/attributes-data.dictionary"/>
public sealed class GameCenterActivityCreateRequestDataAttributes
{
    /// <summary>
    /// The name of the activity in App Store Connect, up to 40 letters and digits. Players never
    /// see it. This attribute is required.
    /// </summary>
    [JsonPropertyName("referenceName")]
    public required string ReferenceName { get; set; }

    /// <summary>
    /// The identifier your game uses for the activity, in reverse-domain form. The identifier of an
    /// activity that a group shares starts with <c>grp.</c>. This attribute is required.
    /// </summary>
    [JsonPropertyName("vendorIdentifier")]
    public required string VendorIdentifier { get; set; }

    /// <summary>
    /// Whether the players of the activity play at the same time.
    /// </summary>
    [JsonPropertyName("playStyle")]
    public GameCenterActivityPlayStyle? PlayStyle { get; set; }

    /// <summary>
    /// The smallest number of players the activity takes.
    /// </summary>
    [JsonPropertyName("minimumPlayersCount")]
    public int? MinimumPlayersCount { get; set; }

    /// <summary>
    /// The largest number of players the activity takes.
    /// </summary>
    [JsonPropertyName("maximumPlayersCount")]
    public int? MaximumPlayersCount { get; set; }

    /// <summary>
    /// Whether players can get together for the activity with a party code.
    /// </summary>
    [JsonPropertyName("supportsPartyCode")]
    public bool? SupportsPartyCode { get; set; }

    /// <summary>
    /// The key-value pairs that go with the activity, for your game to read.
    /// </summary>
    [JsonPropertyName("properties")]
    public Dictionary<string, string>? Properties { get; set; }
}
