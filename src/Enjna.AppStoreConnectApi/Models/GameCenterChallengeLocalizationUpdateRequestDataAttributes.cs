using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes of the request body that changes a Game Center challenge localization.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecenterchallengelocalizationupdaterequest/data-data.dictionary/attributes-data.dictionary"/>
public sealed class GameCenterChallengeLocalizationUpdateRequestDataAttributes : AttributeChangeSet
{
    /// <summary>
    /// The name players see for the challenge.
    /// </summary>
    [JsonPropertyName("name")]
    public string? Name { get => Get<string?>(); set => Set(value); }

    /// <summary>
    /// The description players see for the challenge.
    /// </summary>
    /// <remarks>
    /// Assigning <c>null</c> sends an explicit <c>null</c>, which asks Apple to clear the stored
    /// value. Leave the property unassigned to keep it.
    /// </remarks>
    [JsonPropertyName("description")]
    public string? Description { get => Get<string?>(); set => Set(value); }
}
