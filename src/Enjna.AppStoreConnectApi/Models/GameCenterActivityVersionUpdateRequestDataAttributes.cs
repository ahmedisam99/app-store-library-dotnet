using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes of the request body that changes a Game Center activity version.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/gamecenteractivityversionupdaterequest/data-data.dictionary/attributes-data.dictionary"/>
public sealed class GameCenterActivityVersionUpdateRequestDataAttributes : AttributeChangeSet
{
    /// <summary>
    /// The web page that invites players whose system is older than iOS 26, macOS 26, or tvOS 26.
    /// </summary>
    /// <remarks>
    /// Assigning <c>null</c> sends an explicit <c>null</c>, which asks Apple to clear the stored
    /// value. Leave the property unassigned to keep it.
    /// </remarks>
    [JsonPropertyName("fallbackUrl")]
    public string? FallbackUrl { get => Get<string?>(); set => Set(value); }
}
