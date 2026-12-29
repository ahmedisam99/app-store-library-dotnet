using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes of the request body that changes a retention message's text in one locale.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/retentionmessagelocalizationupdaterequest/data-data.dictionary/attributes-data.dictionary"/>
public sealed class RetentionMessageLocalizationUpdateRequestDataAttributes : AttributeChangeSet
{
    /// <summary>
    /// The heading of the message, up to 66 characters.
    /// </summary>
    /// <remarks>
    /// Assigning <c>null</c> sends an explicit <c>null</c>, which asks Apple to clear the stored
    /// value. Leave the property unassigned to keep it.
    /// </remarks>
    [JsonPropertyName("header")]
    public string? Header { get => Get<string?>(); set => Set(value); }

    /// <summary>
    /// The body text of the message, up to 144 characters.
    /// </summary>
    /// <remarks>
    /// Assigning <c>null</c> sends an explicit <c>null</c>, which asks Apple to clear the stored
    /// value. Leave the property unassigned to keep it.
    /// </remarks>
    [JsonPropertyName("body")]
    public string? Body { get => Get<string?>(); set => Set(value); }
}
