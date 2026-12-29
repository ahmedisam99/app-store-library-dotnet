using System;
using System.Text.Json.Serialization;
using Enjna.AppStoreConnectApi.Models.Enums;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes that describe an App Encryption Declarations resource.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appencryptiondeclaration/attributes-data.dictionary"/>
public sealed class AppEncryptionDeclarationAttributes
{
    /// <summary>
    /// The description of the app that you gave with the declaration.
    /// </summary>
    [JsonPropertyName("appDescription")]
    public string? AppDescription { get; set; }

    /// <summary>
    /// The date and time you created the declaration.
    /// </summary>
    [JsonPropertyName("createdDate")]
    public DateTimeOffset? CreatedDate { get; set; }

    /// <summary>
    /// Whether the app is exempt, given how it uses encryption and where it is available.
    /// </summary>
    [JsonPropertyName("exempt")]
    public bool? Exempt { get; set; }

    /// <summary>
    /// Whether the app has encryption algorithms that international standard bodies, such as IEEE,
    /// IETF and ITU, don't accept.
    /// </summary>
    [JsonPropertyName("containsProprietaryCryptography")]
    public bool? ContainsProprietaryCryptography { get; set; }

    /// <summary>
    /// Whether the app has standard encryption algorithms of its own, instead of or besides the
    /// encryption in Apple's operating systems.
    /// </summary>
    [JsonPropertyName("containsThirdPartyCryptography")]
    public bool? ContainsThirdPartyCryptography { get; set; }

    /// <summary>
    /// Whether you mean to distribute the app on the App Store in France, which has rules of its
    /// own.
    /// </summary>
    [JsonPropertyName("availableOnFrenchStore")]
    public bool? AvailableOnFrenchStore { get; set; }

    /// <summary>
    /// Where the declaration sits in Apple's review.
    /// </summary>
    [JsonPropertyName("appEncryptionDeclarationState")]
    public AppEncryptionDeclarationState? AppEncryptionDeclarationState { get; set; }

    /// <summary>
    /// The code that ties a build to this declaration. Put it in the app's <c>Info.plist</c> file,
    /// under <c>ITSEncryptionExportComplianceCode</c>, with <c>ITSAppUsesNonExemptEncryption</c> set
    /// to <c>YES</c>, and later builds need no other answer.
    /// </summary>
    [JsonPropertyName("codeValue")]
    public string? CodeValue { get; set; }
}
