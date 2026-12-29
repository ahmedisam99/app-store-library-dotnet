using System.Text.Json.Serialization;

namespace Enjna.AppStoreConnectApi.Models;

/// <summary>
/// The attributes that describe an Alternative Distribution Packages resource.
/// </summary>
/// <seealso href="https://developer.apple.com/documentation/appstoreconnectapi/alternativedistributionpackage/attributes-data.dictionary"/>
public sealed class AlternativeDistributionPackageAttributes
{
    /// <summary>
    /// The checksums of the build that the developer sent to Apple. A marketplace can compare them
    /// with what the developer has. The files in the package are other ones, so they don't match
    /// these.
    /// </summary>
    [JsonPropertyName("sourceFileChecksum")]
    public Checksums? SourceFileChecksum { get; set; }
}
