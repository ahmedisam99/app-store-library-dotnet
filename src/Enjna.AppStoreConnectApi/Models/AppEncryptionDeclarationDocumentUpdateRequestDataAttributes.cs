using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes of the request body that commits an encryption document.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/appencryptiondeclarationdocumentupdaterequest/data-data.dictionary/attributes-data.dictionary"/>
public sealed class AppEncryptionDeclarationDocumentUpdateRequestDataAttributes : AttributeChangeSet
{
    /// <summary>
    /// The MD5 checksum of the file you uploaded, so App Store Connect can confirm it received the
    /// file intact. Get it with <see cref="AppStoreConnectAPIClient.ComputeSourceFileChecksum"/>.
    /// This attribute is required.
    /// </summary>
    [JsonPropertyName("sourceFileChecksum")]
    public required string SourceFileChecksum { get => Get<string>()!; set => Set(value); }

    /// <summary>
    /// Set this to <c>true</c> once you send every upload operation, to tell App Store Connect the
    /// file is complete. This attribute is required.
    /// </summary>
    [JsonPropertyName("uploaded")]
    public required bool Uploaded { get => Get<bool>(); set => Set(value); }
}
