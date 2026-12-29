using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes of the request body that commits a file of a build upload.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/builduploadfileupdaterequest/data-data.dictionary/attributes-data.dictionary"/>
public sealed class BuildUploadFileUpdateRequestDataAttributes : AttributeChangeSet
{
    /// <summary>
    /// Set this to <c>true</c> once every part is sent, to tell App Store Connect the file is
    /// complete. This attribute is required.
    /// </summary>
    [JsonPropertyName("uploaded")]
    public required bool Uploaded { get => Get<bool>(); set => Set(value); }

    /// <summary>
    /// The checksums of the file, so App Store Connect can confirm it received the file intact.
    /// Apple's own walkthrough commits a build without them.
    /// </summary>
    [JsonPropertyName("sourceFileChecksums")]
    public Checksums? SourceFileChecksums { get => Get<Checksums?>(); set => Set(value); }
}
