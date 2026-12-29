using System.Collections.Generic;
using System.Text.Json.Serialization;
using Enjna.AppStoreConnectApi.Models.Enums;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes of the request body that changes a Game Center activity.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecenteractivityupdaterequest/data-data.dictionary/attributes-data.dictionary"/>
public sealed class GameCenterActivityUpdateRequestDataAttributes : AttributeChangeSet
{
    /// <summary>
    /// The name of the activity in App Store Connect, up to 40 letters and digits. Players never
    /// see it.
    /// </summary>
    [JsonPropertyName("referenceName")]
    public string? ReferenceName { get => Get<string?>(); set => Set(value); }

    /// <summary>
    /// Whether the players of the activity play at the same time.
    /// </summary>
    /// <remarks>
    /// Assigning <c>null</c> sends an explicit <c>null</c>, which asks Apple to clear the stored
    /// value. Leave the property unassigned to keep it.
    /// </remarks>
    [JsonPropertyName("playStyle")]
    public GameCenterActivityPlayStyle? PlayStyle { get => Get<GameCenterActivityPlayStyle?>(); set => Set(value); }

    /// <summary>
    /// The smallest number of players the activity takes.
    /// </summary>
    /// <remarks>
    /// Assigning <c>null</c> sends an explicit <c>null</c>, which asks Apple to clear the stored
    /// value. Leave the property unassigned to keep it.
    /// </remarks>
    [JsonPropertyName("minimumPlayersCount")]
    public int? MinimumPlayersCount { get => Get<int?>(); set => Set(value); }

    /// <summary>
    /// The largest number of players the activity takes.
    /// </summary>
    /// <remarks>
    /// Assigning <c>null</c> sends an explicit <c>null</c>, which asks Apple to clear the stored
    /// value. Leave the property unassigned to keep it.
    /// </remarks>
    [JsonPropertyName("maximumPlayersCount")]
    public int? MaximumPlayersCount { get => Get<int?>(); set => Set(value); }

    /// <summary>
    /// Whether players can get together for the activity with a party code.
    /// </summary>
    [JsonPropertyName("supportsPartyCode")]
    public bool? SupportsPartyCode { get => Get<bool?>(); set => Set(value); }

    /// <summary>
    /// Whether the activity is archived.
    /// </summary>
    [JsonPropertyName("archived")]
    public bool? Archived { get => Get<bool?>(); set => Set(value); }

    /// <summary>
    /// The key-value pairs that go with the activity, for your game to read.
    /// </summary>
    /// <remarks>
    /// Assigning <c>null</c> sends an explicit <c>null</c>, which asks Apple to clear the stored
    /// value. Leave the property unassigned to keep it.
    /// </remarks>
    [JsonPropertyName("properties")]
    public Dictionary<string, string>? Properties { get => Get<Dictionary<string, string>?>(); set => Set(value); }
}
