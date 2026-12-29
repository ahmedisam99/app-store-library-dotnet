using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes of a request that updates a Builds resource.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/buildupdaterequest/data-data.dictionary/attributes-data.dictionary"/>
public sealed class BuildUpdateRequestDataAttributes : AttributeChangeSet
{
    /// <summary>
    /// Set this to <c>true</c> to expire the build early, which stops testers from installing it.
    /// </summary>
    [JsonPropertyName("expired")]
    public bool? Expired { get => Get<bool?>(); set => Set(value); }

    /// <summary>
    /// A Boolean value that declares whether the build uses encryption that export compliance
    /// doesn't exempt. If it does, attach an approved declaration as well, with
    /// <see cref="BuildUpdateRequestDataRelationships.AppEncryptionDeclaration"/>. Encryption that
    /// needs no documents is exempt.
    /// </summary>
    /// <remarks>
    /// Send this only for a build without an answer, which <see cref="BuildAttributes"/> shows.
    /// Apple doesn't document it, but has been seen refusing to set it again, even to the same value.
    /// </remarks>
    [JsonPropertyName("usesNonExemptEncryption")]
    public bool? UsesNonExemptEncryption { get => Get<bool?>(); set => Set(value); }
}
