using System.Text.Json.Serialization;
using Enjna.AppStoreConnectApi.Models.Enums;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes that describe an Actors resource. Those of a person are personal data.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/actor/attributes-data.dictionary"/>
public sealed class ActorAttributes
{
    /// <summary>
    /// What it is.
    /// </summary>
    [JsonPropertyName("actorType")]
    public ActorType? ActorType { get; set; }

    /// <summary>
    /// The person's first name.
    /// </summary>
    [JsonPropertyName("userFirstName")]
    public string? UserFirstName { get; set; }

    /// <summary>
    /// The person's last name.
    /// </summary>
    [JsonPropertyName("userLastName")]
    public string? UserLastName { get; set; }

    /// <summary>
    /// The person's email address.
    /// </summary>
    [JsonPropertyName("userEmail")]
    public string? UserEmail { get; set; }

    /// <summary>
    /// The ID of the API key.
    /// </summary>
    [JsonPropertyName("apiKeyId")]
    public string? ApiKeyId { get; set; }
}
