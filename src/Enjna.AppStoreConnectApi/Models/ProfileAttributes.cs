using System;
using System.Text.Json.Serialization;
using Enjna.AppStoreConnectApi.Models.Enums;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes that describe a Profiles resource.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/profile/attributes-data.dictionary"/>
public sealed class ProfileAttributes
{
    /// <summary>
    /// The name of the profile in your developer account.
    /// </summary>
    [JsonPropertyName("name")]
    public string? Name { get; set; }

    /// <summary>
    /// The platform the profile is for.
    /// </summary>
    [JsonPropertyName("platform")]
    public BundleIdPlatform? Platform { get; set; }

    /// <summary>
    /// What the profile is for.
    /// </summary>
    [JsonPropertyName("profileType")]
    public ProfileType? ProfileType { get; set; }

    /// <summary>
    /// Whether you can sign with the profile. Apple has been seen sending <c>EXPIRED</c> too, which
    /// its reference doesn't have, and which reads as <see cref="ProfileState._Unmapped"/>. So sign
    /// only with one that is <see cref="ProfileState.Active"/>.
    /// </summary>
    [JsonPropertyName("profileState")]
    public ProfileState? ProfileState { get; set; }

    /// <summary>
    /// The profile itself, as Base64. Write the bytes as they are to a <c>.mobileprovision</c>
    /// file, or to a <c>.provisionprofile</c> file for a Mac app.
    /// </summary>
    [JsonPropertyName("profileContent")]
    public string? ProfileContent { get; set; }

    /// <summary>
    /// The identifier inside the profile file, which build tools can select it by.
    /// </summary>
    [JsonPropertyName("uuid")]
    public string? Uuid { get; set; }

    /// <summary>
    /// When the profile was created.
    /// </summary>
    [JsonPropertyName("createdDate")]
    public DateTimeOffset? CreatedDate { get; set; }

    /// <summary>
    /// When the profile expires.
    /// </summary>
    [JsonPropertyName("expirationDate")]
    public DateTimeOffset? ExpirationDate { get; set; }
}
