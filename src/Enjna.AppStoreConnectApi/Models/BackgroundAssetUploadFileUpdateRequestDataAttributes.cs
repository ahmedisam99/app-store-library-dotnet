using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes of the request body that commits a file of an asset pack version.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/backgroundassetuploadfileupdaterequest/data-data.dictionary/attributes-data.dictionary"/>
public sealed class BackgroundAssetUploadFileUpdateRequestDataAttributes : AttributeChangeSet
{
    /// <summary>
    /// Set this to <c>true</c> once every part is sent, to tell App Store Connect the file is
    /// complete. This attribute is required.
    /// </summary>
    [JsonPropertyName("uploaded")]
    public required bool Uploaded { get => Get<bool>(); set => Set(value); }

    /// <summary>
    /// The checksums of the file, so App Store Connect can confirm it received the file intact.
    /// Apple doesn't require them.
    /// </summary>
    [JsonPropertyName("sourceFileChecksums")]
    public Checksums? SourceFileChecksums { get => Get<Checksums?>(); set => Set(value); }
}
