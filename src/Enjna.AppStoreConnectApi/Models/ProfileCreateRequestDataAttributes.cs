using System.Text.Json.Serialization;
using Enjna.AppStoreConnectApi.Models.Enums;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes of the request body that creates a provisioning profile.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/profilecreaterequest/data-data.dictionary/attributes-data.dictionary"/>
public sealed class ProfileCreateRequestDataAttributes
{
    /// <summary>
    /// The name of the profile in your developer account. This attribute is required.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name { get; set; }

    /// <summary>
    /// What the profile is for. This attribute is required.
    /// </summary>
    [JsonPropertyName("profileType")]
    public required ProfileType ProfileType { get; set; }
}
