using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes of the request body that declares the encryption in an app.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appencryptiondeclarationcreaterequest/data-data.dictionary/attributes-data.dictionary"/>
public sealed class AppEncryptionDeclarationCreateRequestDataAttributes
{
    /// <summary>
    /// A description of the app. This attribute is required.
    /// </summary>
    [JsonPropertyName("appDescription")]
    public required string AppDescription { get; set; }

    /// <summary>
    /// Whether the app has encryption algorithms that international standard bodies, such as IEEE,
    /// IETF and ITU, don't accept. This attribute is required.
    /// </summary>
    [JsonPropertyName("containsProprietaryCryptography")]
    public required bool ContainsProprietaryCryptography { get; set; }

    /// <summary>
    /// Whether the app has standard encryption algorithms of its own, instead of or besides the
    /// encryption in Apple's operating systems. This attribute is required.
    /// </summary>
    [JsonPropertyName("containsThirdPartyCryptography")]
    public required bool ContainsThirdPartyCryptography { get; set; }

    /// <summary>
    /// Whether you mean to distribute the app on the App Store in France, which has rules of its
    /// own. This attribute is required.
    /// </summary>
    [JsonPropertyName("availableOnFrenchStore")]
    public required bool AvailableOnFrenchStore { get; set; }
}
